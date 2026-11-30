namespace SocialMediaManager.AI.Configuration;

public class GroqAISettings
{
    public const string SectionName = "AI";

    public string Provider { get; set; } = "Groq";
    public string Endpoint { get; set; } = "https://api.groq.com/openai/v1";
    public string ApiKey { get; set; } = string.Empty;
    public string ModelId { get; set; } = "openai/gpt-oss-120b";
    public int MaxTokens { get; set; } = 1024;
    public double Temperature { get; set; } = 0.7;
    public int MaxRetries { get; set; } = 3;
    public bool UseMock { get; set; } = false;
}
