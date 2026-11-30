using System.Threading;
using System.Threading.Tasks;
using SocialMediaManager.Application.DTOs.AI;

namespace SocialMediaManager.Application.Interfaces;

public interface IAIService
{
    Task<GeneratedPostDto> GenerateMarketingPostAsync(
        GeneratePostRequestDto request,
        CancellationToken cancellationToken = default);

    Task<HashtagSuggestionDto> SuggestHashtagsAsync(
        HashtagRequestDto request,
        CancellationToken cancellationToken = default);

    Task<BestTimeSuggestionDto> SuggestBestPostingTimesAsync(
        BestTimeRequestDto request,
        CancellationToken cancellationToken = default);

    Task<CampaignPerformanceAnalysisDto> AnalyzeCampaignPerformanceAsync(
        PerformanceAnalysisRequestDto request,
        CancellationToken cancellationToken = default);
}
