using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using SocialMediaManager.AI.Configuration;

namespace SocialMediaManager.AI.Plugins;

public class ContentGenerationPlugin(
    IChatCompletionService chatService,
    IOptions<GroqAISettings> options)
{
    private readonly GroqAISettings _settings = options.Value;

    [KernelFunction("GeneratePost")]
    [Description("Generates a platform-tailored marketing post draft for user review.")]
    public async Task<string> GeneratePostAsync(
        string campaignName,
        string campaignGoal,
        string topic,
        string platform,
        string tone,
        string language,
        CancellationToken cancellationToken = default)
    {
        var systemPrompt = """
            You are an expert Social Media Marketing Strategist.
            Generate a compelling post tailored to the requested platform's character limits and style (e.g., X max 280 chars, LinkedIn professional, Instagram engaging).
            Respond strictly in valid JSON with this exact schema:
            {
              "content": "post body text without hashtags",
              "callToAction": "clear call to action",
              "platform": "target platform"
            }
            Do not include markdown formatting or extra commentary outside the JSON object.
            """;

        var userPrompt = $"""
            Campaign Name: {campaignName}
            Campaign Goal: {campaignGoal}
            Topic: {topic}
            Platform: {platform}
            Tone: {tone}
            Language: {language}
            """;

        return await ExecutePromptAsync(systemPrompt, userPrompt, _settings.Temperature, cancellationToken);
    }

    internal async Task<string> ExecutePromptAsync(
        string systemPrompt,
        string userPrompt,
        double temperature,
        CancellationToken cancellationToken)
    {
        var history = new ChatHistory();
        history.AddSystemMessage(systemPrompt);
        history.AddUserMessage(userPrompt);

        var executionSettings = new OpenAIPromptExecutionSettings
        {
            Temperature = temperature,
            MaxTokens = _settings.MaxTokens,
            ResponseFormat = "json_object"
        };

        var response = await chatService.GetChatMessageContentAsync(
            history,
            executionSettings,
            cancellationToken: cancellationToken);

        return response.Content ?? "{}";
    }
}

public class HashtagPlugin(
    IChatCompletionService chatService,
    IOptions<GroqAISettings> options)
{
    private readonly ContentGenerationPlugin _helper = new(chatService, options);

    [KernelFunction("SuggestHashtags")]
    [Description("Suggests relevant hashtags for a social media post.")]
    public async Task<string> SuggestHashtagsAsync(
        string postContent,
        string platform,
        int maxCount,
        CancellationToken cancellationToken = default)
    {
        var systemPrompt = """
            You are a Social Media SEO & Hashtag Specialist.
            Generate high-relevance, non-spammy hashtags matching the post content and platform.
            Each hashtag must start with '#'.
            Respond strictly in valid JSON with this exact schema:
            {
              "hashtags": ["#Tag1", "#Tag2"],
              "reasoning": "brief explanation of why these hashtags fit"
            }
            """;

        var userPrompt = $"Platform: {platform}\nMax Hashtags: {maxCount}\nPost Content:\n{postContent}";
        return await _helper.ExecutePromptAsync(systemPrompt, userPrompt, 0.5, cancellationToken);
    }
}

public class SchedulingInsightPlugin(
    IChatCompletionService chatService,
    IOptions<GroqAISettings> options)
{
    private readonly ContentGenerationPlugin _helper = new(chatService, options);

    [KernelFunction("SuggestBestTimes")]
    [Description("Suggests optimal posting time slots based on platform and audience.")]
    public async Task<string> SuggestBestTimesAsync(
        string platform,
        string targetAudience,
        string industry,
        string timeZone,
        CancellationToken cancellationToken = default)
    {
        var systemPrompt = """
            You are a Social Media Scheduling Strategist.
            Suggest realistic best posting windows based on general platform engagement patterns and the specified audience.
            Clearly state that these are general industry guidelines unless historical account metrics are provided.
            Respond strictly in valid JSON with this exact schema:
            {
              "recommendedSlots": ["Tuesday 10:00 AM - 12:00 PM", "Thursday 07:00 PM - 09:00 PM"],
              "explanation": "reasoning tailored to the platform and audience"
            }
            """;

        var userPrompt = $"Platform: {platform}\nIndustry: {industry}\nTarget Audience: {targetAudience}\nTimeZone: {timeZone}";
        return await _helper.ExecutePromptAsync(systemPrompt, userPrompt, 0.4, cancellationToken);
    }
}

public class PerformanceAnalysisPlugin(
    IChatCompletionService chatService,
    IOptions<GroqAISettings> options)
{
    private readonly ContentGenerationPlugin _helper = new(chatService, options);

    [KernelFunction("AnalyzePerformance")]
    [Description("Analyzes actual provided campaign metrics without fabricating missing numbers.")]
    public async Task<string> AnalyzePerformanceAsync(
        string campaignName,
        string campaignGoal,
        string metricsJson,
        CancellationToken cancellationToken = default)
    {
        var systemPrompt = """
            You are a strict, data-honest Marketing Data Analyst.
            CRITICAL RULES:
            1. Analyze ONLY the actual metrics provided in the input.
            2. NEVER invent, estimate, or hallucinate Likes, Reach, Impressions, Clicks, or percentages that are null or missing.
            3. If metrics are empty or all numeric values are null, set "hasSufficientData" to false and explain what data is missing in "dataLimitationNote".
            Respond strictly in valid JSON with this exact schema:
            {
              "hasSufficientData": true,
              "summary": "concise factual summary based strictly on provided numbers",
              "insights": ["insight 1", "insight 2"],
              "recommendations": ["actionable recommendation 1"],
              "dataLimitationNote": null
            }
            """;

        var userPrompt = $"Campaign: {campaignName}\nGoal: {campaignGoal}\nActual Metrics JSON:\n{metricsJson}";
        return await _helper.ExecutePromptAsync(systemPrompt, userPrompt, 0.2, cancellationToken);
    }
}