using System.Text.Json.Serialization;

namespace Hartmann_Doc.Model
{
    // -------------------------
    // Gemini DTOs (minimal)
    // -------------------------

    public class GeminiGenerateContentRequest
    {
        [JsonPropertyName("contents")]
        public List<GeminiContent> Contents { get; set; } = new();

        [JsonPropertyName("generationConfig")]
        public GeminiGenerationConfig? GenerationConfig { get; set; }
    }

    public class GeminiGenerationConfig
    {
        [JsonPropertyName("temperature")]
        public double Temperature { get; set; } = 0.2;

        [JsonPropertyName("maxOutputTokens")]
        public int MaxOutputTokens { get; set; } = 1024;
    }

    public class GeminiContent
    {
        [JsonPropertyName("role")]
        public string? Role { get; set; }

        [JsonPropertyName("parts")]
        public List<GeminiPart> Parts { get; set; } = new();
    }

    public class GeminiPart
    {
        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }

    public class GeminiGenerateContentResponse
    {
        [JsonPropertyName("candidates")]
        public List<GeminiCandidate>? Candidates { get; set; }
    }

    public class GeminiCandidate
    {
        [JsonPropertyName("content")]
        public GeminiContentResponse? Content { get; set; }
    }

    public class GeminiContentResponse
    {
        [JsonPropertyName("parts")]
        public List<GeminiPart>? Parts { get; set; }
    }

    public class GeminiCentersEnvelope
    {
        [JsonPropertyName("centers")]
        public List<GeminiMedicalCenter> Centers { get; set; } = new();
    }

    public class GeminiMedicalCenter
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }
    }

    public class GeminiTriageResponse
    {
        [JsonPropertyName("summary")]
        public string Summary { get; set; } = "";

        [JsonPropertyName("possibleDiagnosis")]
        public string PossibleDiagnosis { get; set; } = "";

        [JsonPropertyName("riskLevel")]
        public string RiskLevel { get; set; } = "";

        [JsonPropertyName("scoreNumber")]
        public int ScoreNumber { get; set; }

        [JsonPropertyName("mayBeContagious")]
        public bool MayBeContagious { get; set; }

        [JsonPropertyName("isViral")]
        public bool IsViral { get; set; }

        [JsonPropertyName("recommendation")]
        public string Recommendation { get; set; } = "";
    }
}
