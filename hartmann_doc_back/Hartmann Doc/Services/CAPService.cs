using Hartmann_Doc.Interfaces;
using Hartmann_Doc.Model;
using Hartmann_Doc.Model.DTO;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

namespace Hartmann_Doc.Services;

/// <summary>
/// CAPService is responsible for:
/// 1. Retrieving the device phone number (Nokia API)
/// 2. Resolving device geolocation (Nokia API)
/// 3. Querying Gemini to discover nearby medical centers
/// 4. Filtering and returning the 3 closest valid centers within 20km
/// </summary>
public class CAPService : ICAPService
{
    private const int MaxDistanceMeters = 20_000;
    private const int MaxResults = 3;

    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public CAPService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    /// <summary>
    /// Main public entry point.
    /// Executes the full CAP discovery pipeline.
    /// </summary>
    public async Task<CAPInformationResponseDTO> GetCAPInformation()
    {
        var phoneNumber = GetPhoneNumberFromConfig();

        var (lat, lng) = await ResolveDeviceLocationAsync(phoneNumber);

        var geminiCenters = await FindMedicalCentersWithGeminiAsync(lat, lng, MaxDistanceMeters);

        var bestCenters = SelectClosestCenters(geminiCenters, lat, lng);

        if (!bestCenters.Any())
            throw new KeyNotFoundException("No medical centers found within 20 km.");

        return MapToDto(bestCenters);
    }

    #region Nokia Integration

    /// <summary>
    /// Retrieves test phone number from configuration.
    /// </summary>
    private string GetPhoneNumberFromConfig()
    {
        var phone = _configuration["Nokia:TestPhoneNumberE164"];

        if (string.IsNullOrWhiteSpace(phone))
            throw new InvalidOperationException("Phone number is not configured.");

        return phone;
    }

    /// <summary>
    /// Resolves device location using Nokia API.
    /// Falls back to configured coordinates if API fails.
    /// </summary>
    private async Task<(float Latitude, float Longitude)> ResolveDeviceLocationAsync(string phone)
    {
        try
        {
            return await RetrieveLocationFromNokiaAsync(phone);
        }
        catch
        {
            var lat = _configuration.GetValue<float>("Nokia:FallbackLatitude");
            var lng = _configuration.GetValue<float>("Nokia:FallbackLongitude");

            if (lat == 0 && lng == 0)
                throw;

            return (lat, lng);
        }
    }

    /// <summary>
    /// Calls Nokia Location Retrieval API.
    /// </summary>
    private async Task<(float, float)> RetrieveLocationFromNokiaAsync(string phone)
    {
        var key = _configuration["Nokia:RapidApiKey"]
            ?? throw new InvalidOperationException("Nokia API key missing.");

        var url = _configuration["Nokia:RetrieveUrl"]
            ?? "https://network-as-code.p-eu.rapidapi.com/location-retrieval/v0/retrieve";

        var body = new
        {
            device = new { phoneNumber = phone },
            maxAge = 60
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Add("x-rapidapi-host", "network-as-code.nokia.rapidapi.com");
        request.Headers.Add("x-rapidapi-key", key);
        request.Content = JsonContent.Create(body);

        using var response = await _httpClient.SendAsync(request);
        var json = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Nokia failed: {json}");

        return ParseCoordinates(json);
    }

    /// <summary>
    /// Extracts coordinates from Nokia response.
    /// </summary>
    private static (float, float) ParseCoordinates(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        if (TryReadLatLng(root, new[] { "location" }, out var lat, out var lng))
            return ((float)lat, (float)lng);

        throw new InvalidOperationException("Invalid Nokia location format.");
    }

    #endregion

    #region Gemini Integration

    /// <summary>
    /// Queries Gemini for medical centers near provided coordinates.
    /// </summary>
    private async Task<List<GeminiMedicalCenter>> FindMedicalCentersWithGeminiAsync(
        float latitude,
        float longitude,
        int radiusMeters)
    {
        var apiKey = _configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException("Gemini API key missing.");

        var model = _configuration["Gemini:Model"] ?? "gemini-1.5-flash";

        var endpoint =
            $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

        var prompt = BuildGeminiPrompt(latitude, longitude, radiusMeters);

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[] { new { text = prompt } }
                }
            }
        };

        using var response = await _httpClient.PostAsJsonAsync(endpoint, requestBody);
        var raw = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Gemini failed: {raw}");

        return ParseGeminiResponse(raw);
    }

    /// <summary>
    /// Builds structured prompt for Gemini.
    /// </summary>
    private static string BuildGeminiPrompt(float lat, float lng, int radius) =>
        string.Format("""
            You are a location assistant.

            Return up to 10 medical care centers within {0} meters of:
            Latitude: {1}
            Longitude: {2}

            Respond ONLY with valid JSON:
            {
              "centers": [
                {
                  "name": "string",
                  "latitude": number,
                  "longitude": number
                }
              ]
            }
            """, radius, lat, lng);

    /// <summary>
    /// Extracts structured JSON from Gemini raw response.
    /// </summary>
    private static List<GeminiMedicalCenter> ParseGeminiResponse(string raw)
    {
        var doc = JsonDocument.Parse(raw);

        var text = doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        if (string.IsNullOrWhiteSpace(text))
            return new();

        var json = ExtractFirstJsonObject(text);

        var parsed = JsonSerializer.Deserialize<GeminiCentersEnvelope>(json!);

        return parsed?.Centers ?? new();
    }

    #endregion

    #region Filtering & Mapping

    /// <summary>
    /// Filters, deduplicates and selects closest centers.
    /// </summary>
    private static List<(string Name, int Distance)> SelectClosestCenters(
        List<GeminiMedicalCenter> centers,
        float originLat,
        float originLng)
    {
        return centers
            .Where(c => !string.IsNullOrWhiteSpace(c.Name))
            .Select(c => new
            {
                c.Name,
                Distance = (int)Math.Round(
                    CalculateDistanceMeters(originLat, originLng,
                    (float)c.Latitude, (float)c.Longitude))
            })
            .Where(x => x.Distance <= MaxDistanceMeters)
            .GroupBy(x => x.Name!.ToLowerInvariant())
            .Select(g => g.OrderBy(x => x.Distance).First())
            .OrderBy(x => x.Distance)
            .Take(MaxResults)
            .Select(x => (x.Name!, x.Distance))
            .ToList();
    }

    /// <summary>
    /// Maps result to DTO.
    /// </summary>
    private static CAPInformationResponseDTO MapToDto(
        List<(string Name, int Distance)> centers)
    {
        var dto = new CAPInformationResponseDTO();

        foreach (var c in centers)
        {
            dto.CAPs.Add(new CAPInformation
            {
                CAPName = c.Name,
                PopulationLevel = 0,
                Distance = c.Distance
            });
        }

        return dto;
    }

    #endregion

    #region Utilities

    private static bool TryReadLatLng(JsonElement root, string[] path, out double lat, out double lng)
    {
        lat = lng = 0;
        var node = root;

        foreach (var p in path)
            if (!node.TryGetProperty(p, out node))
                return false;

        if (!node.TryGetProperty("latitude", out var latEl) ||
            !node.TryGetProperty("longitude", out var lngEl))
            return false;

        lat = latEl.GetDouble();
        lng = lngEl.GetDouble();
        return true;
    }

    private static string? ExtractFirstJsonObject(string input)
    {
        var start = input.IndexOf('{');
        var end = input.LastIndexOf('}');
        return (start >= 0 && end > start)
            ? input[start..(end + 1)]
            : null;
    }

    private static double CalculateDistanceMeters(
        float lat1, float lon1, float lat2, float lon2)
    {
        const double R = 6371000;

        var dLat = DegreesToRadians(lat2 - lat1);
        var dLon = DegreesToRadians(lon2 - lon1);

        var a =
            Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
            Math.Cos(DegreesToRadians(lat1)) *
            Math.Cos(DegreesToRadians(lat2)) *
            Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    private static double DegreesToRadians(double deg) => deg * Math.PI / 180;

    #endregion
}