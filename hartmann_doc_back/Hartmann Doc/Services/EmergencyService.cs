using Hartmann_Doc.Interfaces;
using Hartmann_Doc.Model;
using Hartmann_Doc.Model.DTO;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

namespace Hartmann_Doc.Services;

/// <summary>
/// EmergencyService is responsible for:
/// 1. Building a structured medical triage prompt
/// 2. Calling Gemini Generative API
/// 3. Parsing structured JSON response
/// 4. Mapping the AI result into EmergencyResponseDTO
///
/// This service does not perform diagnosis.
/// It provides AI-assisted triage guidance only.
/// </summary>
public class EmergencyService : IEmergencyService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public EmergencyService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    /// <summary>
    /// Main entry point for medical triage analysis.
    /// Sends structured patient + symptom data to Gemini
    /// and returns a normalized EmergencyResponseDTO.
    /// </summary>
    public async Task<EmergencyResponseDTO> GetEmergencyInformation(EmergencyInputDTO data)
    {
        ValidateInput(data);

        var endpoint = BuildGeminiEndpoint();

        var prompt = BuildTriagePrompt(data);

        var requestBody = BuildGeminiRequest(prompt);

        var rawResponse = await ExecuteGeminiRequestAsync(endpoint, requestBody);

        var parsed = ParseGeminiTriageResponse(rawResponse);

        return MapToDto(parsed, data);
    }

    #region Validation

    /// <summary>
    /// Validates input DTO before processing.
    /// </summary>
    private static void ValidateInput(EmergencyInputDTO data)
    {
        if (data == null)
            throw new ArgumentNullException(nameof(data));

        if (string.IsNullOrWhiteSpace(data.SymptomsDescription))
            throw new ArgumentException("SymptomsDescription is required.", nameof(data));
    }

    #endregion

    #region Gemini Communication

    /// <summary>
    /// Builds the official Gemini REST endpoint.
    /// </summary>
    private string BuildGeminiEndpoint()
    {
        var apiKey = _configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException("Gemini API key is not configured.");

        var model = _configuration["Gemini:Model"] ?? "gemini-2.5-flash";

        return
            $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={Uri.EscapeDataString(apiKey)}";
    }

    /// <summary>
    /// Builds a structured triage prompt.
    /// Forces strict JSON-only response.
    /// </summary>
    private static string BuildTriagePrompt(EmergencyInputDTO data)
    {
        var patientInfo = data.Patient != null
            ? JsonSerializer.Serialize(data.Patient)
            : "No patient information provided";

        return string.Format("""
        You are a medical triage assistant.

        Patient information:
        {0}

        Symptoms description:
        {1}

        Respond ONLY with valid JSON.
        No markdown.
        No explanations outside JSON.

        Schema:
        {
          "summary": "short summary (max 2 sentences)",
          "possibleDiagnosis": "likely condition",
          "riskLevel": "Low | Medium | High | Critical",
          "scoreNumber": number between 1 and 100,
          "mayBeContagious": true or false,
          "isViral": true or false,
          "recommendation": "clear short recommendation"
        }
        """,
        patientInfo,
        data.SymptomsDescription);
    }

    /// <summary>
    /// Builds request body according to Gemini v1beta specification.
    /// </summary>
    private static object BuildGeminiRequest(string prompt) =>
        new
        {
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            },
            generationConfig = new
            {
                temperature = 0.2,
                maxOutputTokens = 800,
                responseMimeType = "application/json"
            }
        };

    /// <summary>
    /// Executes HTTP request to Gemini API.
    /// </summary>
    private async Task<string> ExecuteGeminiRequestAsync(string endpoint, object body)
    {
        using var response = await _httpClient.PostAsJsonAsync(endpoint, body);
        var raw = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Gemini failed ({(int)response.StatusCode}): {raw}");

        return raw;
    }

    #endregion

    #region Parsing

    /// <summary>
    /// Parses structured triage response from Gemini.
    /// Assumes responseMimeType = application/json.
    /// </summary>
    private static GeminiTriageResponse ParseGeminiTriageResponse(string raw)
    {
        var doc = JsonDocument.Parse(raw);

        var text = doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        if (string.IsNullOrWhiteSpace(text))
            throw new InvalidOperationException("Gemini returned empty response.");

        var parsed = JsonSerializer.Deserialize<GeminiTriageResponse>(text);

        if (parsed == null)
            throw new InvalidOperationException("Gemini JSON could not be parsed.");

        return parsed;
    }

    #endregion

    #region Mapping

    /// <summary>
    /// Maps Gemini triage result into EmergencyResponseDTO.
    /// </summary>
    private static EmergencyResponseDTO MapToDto(
        GeminiTriageResponse triage,
        EmergencyInputDTO input)
    {
        return new EmergencyResponseDTO
        {
            ScoreNumber = triage.ScoreNumber,
            SymptomsDescription = triage.Summary,
            AIRecomendation =
                $"{triage.PossibleDiagnosis}. Risk: {triage.RiskLevel}. {triage.Recommendation}",
            MayBeContagious = triage.MayBeContagious,
            Patient = input.Patient!
        };
    }

    #endregion
}