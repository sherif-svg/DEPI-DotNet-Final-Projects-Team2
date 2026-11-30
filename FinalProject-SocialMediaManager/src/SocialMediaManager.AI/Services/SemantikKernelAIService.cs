using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using SocialMediaManager.AI.Configuration;
using SocialMediaManager.Application.DTOs.AI;
using SocialMediaManager.Application.Interfaces;

namespace SocialMediaManager.AI.Services;

public class SemanticKernelAIService(
    Kernel kernel,
    IOptions<GroqAISettings> options,
    ILogger<SemanticKernelAIService> logger) : IAIService
{
    private readonly GroqAISettings _settings = options.Value;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<GeneratedPostDto> GenerateMarketingPostAsync(
        GeneratePostRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var args = new KernelArguments
        {
            ["campaignName"] = request.CampaignName,
            ["campaignGoal"] = request.CampaignGoal,
            ["topic"] = request.Topic,
            ["platform"] = request.Platform,
            ["tone"] = request.Tone,
            ["language"] = request.Language
        };

        var rawJson = await InvokeWithRetryAsync("ContentGeneration", "GeneratePost", args, cancellationToken);
        var result = DeserializeSafe<GeneratedPostDto>(rawJson);

        if (string.IsNullOrWhiteSpace(result.Content))
            throw new InvalidOperationException("AI returned an empty post content.");

        // Enforce X (Twitter) character limit safeguard
        if (request.Platform.Equals("X", StringComparison.OrdinalIgnoreCase) && result.Content.Length > 280)
        {
            result.Content = result.Content[..277] + "...";
        }

        result.Platform = request.Platform;
        result.RequiresUserApproval = true;
        return result;
    }

    public async Task<HashtagSuggestionDto> SuggestHashtagsAsync(
        HashtagRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var args = new KernelArguments
        {
            ["postContent"] = request.PostContent,
            ["platform"] = request.Platform,
            ["maxCount"] = Math.Clamp(request.MaxCount, 1, 20)
        };

        var rawJson = await InvokeWithRetryAsync("HashtagSuggestion", "SuggestHashtags", args, cancellationToken);
        var result = DeserializeSafe<HashtagSuggestionDto>(rawJson);

        result.Hashtags = result.Hashtags
            .Where(h => !string.IsNullOrWhiteSpace(h))
            .Select(h => h.StartsWith('#') ? h.Trim() : $"#{h.Trim()}")
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(request.MaxCount)
            .ToList();

        return result;
    }

    public async Task<BestTimeSuggestionDto> SuggestBestPostingTimesAsync(
        BestTimeRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var args = new KernelArguments
        {
            ["platform"] = request.Platform,
            ["targetAudience"] = request.TargetAudience,
            ["industry"] = request.Industry,
            ["timeZone"] = request.TimeZone
        };

        var rawJson = await InvokeWithRetryAsync("SchedulingInsight", "SuggestBestTimes", args, cancellationToken);
        return DeserializeSafe<BestTimeSuggestionDto>(rawJson);
    }

    public async Task<CampaignPerformanceAnalysisDto> AnalyzeCampaignPerformanceAsync(
        PerformanceAnalysisRequestDto request,
        CancellationToken cancellationToken = default)
    {
        // Guardrail: If no metrics exist at all, return immediately without calling the LLM
        bool hasAnyMetricValue = request.Metrics.Any(m =>
            m.Likes.HasValue || m.Comments.HasValue || m.Shares.HasValue ||
            m.Reach.HasValue || m.Impressions.HasValue);

        if (!hasAnyMetricValue)
        {
            return new CampaignPerformanceAnalysisDto
            {
                HasSufficientData = false,
                Summary = "Insufficient performance data available to evaluate this campaign.",
                DataLimitationNote = "No actual engagement or reach metrics (Likes, Comments, Shares, Reach, Impressions) were provided by the connected platform.",
                Recommendations = new List<string>
                {
                    "Wait until scheduled posts are published and platform insights sync before running AI performance analysis."
                }
            };
        }

        var metricsJson = JsonSerializer.Serialize(request.Metrics);
        var args = new KernelArguments
        {
            ["campaignName"] = request.CampaignName,
            ["campaignGoal"] = request.CampaignGoal,
            ["metricsJson"] = metricsJson
        };

        var rawJson = await InvokeWithRetryAsync("PerformanceAnalysis", "AnalyzePerformance", args, cancellationToken);
        return DeserializeSafe<CampaignPerformanceAnalysisDto>(rawJson);
    }

    private async Task<string> InvokeWithRetryAsync(
        string pluginName,
        string functionName,
        KernelArguments args,
        CancellationToken cancellationToken)
    {
        int attempt = 0;
        while (true)
        {
            try
            {
                attempt++;
                var result = await kernel.InvokeAsync(pluginName, functionName, args, cancellationToken);
                return CleanJsonFence(result.GetValue<string>() ?? "{}");
            }
            catch (HttpOperationException ex) when (attempt < _settings.MaxRetries &&
                ((int?)ex.StatusCode is 429 or 500 or 502 or 503))
            {
                logger.LogWarning(ex, "Transient Groq API error on attempt {Attempt}. Retrying...", attempt);
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)), cancellationToken);
            }
        }
    }

    private static string CleanJsonFence(string raw)
    {
        var trimmed = raw.Trim();
        if (trimmed.StartsWith("```"))
        {
            var firstNewLine = trimmed.IndexOf('\n');
            if (firstNewLine > 0) trimmed = trimmed[(firstNewLine + 1)..];
            if (trimmed.EndsWith("```")) trimmed = trimmed[..^3];
        }
        return trimmed.Trim();
    }

    private static T DeserializeSafe<T>(string json) where T : new()
    {
        return JsonSerializer.Deserialize<T>(json, JsonOptions) ?? new T();
    }
}