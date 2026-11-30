using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SocialMediaManager.Application.DTOs.AI;
using SocialMediaManager.Application.Interfaces;

namespace SocialMediaManager.AI.Services;

public class MockAIService : IAIService
{
    public Task<GeneratedPostDto> GenerateMarketingPostAsync(
        GeneratePostRequestDto request,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new GeneratedPostDto
        {
            Content = $"[Mock Draft for {request.Platform}] Discover how {request.Topic} powers '{request.CampaignName}'.",
            CallToAction = "Learn more today!",
            Platform = request.Platform,
            RequiresUserApproval = true
        });
    }

    public Task<HashtagSuggestionDto> SuggestHashtagsAsync(
        HashtagRequestDto request,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new HashtagSuggestionDto
        {
            Hashtags = new List<string> { "#DigitalMarketing", "#SocialMediaStrategy", "#Growth" },
            Reasoning = "Mock hashtags returned for parallel development."
        });
    }

    public Task<BestTimeSuggestionDto> SuggestBestPostingTimesAsync(
        BestTimeRequestDto request,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new BestTimeSuggestionDto
        {
            RecommendedSlots = new List<string> { "Tuesday 10:00 AM", "Thursday 08:00 PM" },
            Explanation = $"Mock schedule recommendation for {request.Platform} ({request.TimeZone})."
        });
    }

    public Task<CampaignPerformanceAnalysisDto> AnalyzeCampaignPerformanceAsync(
        PerformanceAnalysisRequestDto request,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new CampaignPerformanceAnalysisDto
        {
            HasSufficientData = request.Metrics.Count > 0,
            Summary = "Mock performance summary based on provided sample metrics.",
            Insights = new List<string> { "Engagement is higher on concise posts." },
            Recommendations = new List<string> { "Schedule follow-up posts during peak evening hours." }
        });
    }
}