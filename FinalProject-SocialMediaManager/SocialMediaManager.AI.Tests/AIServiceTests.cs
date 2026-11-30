using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using SocialMediaManager.AI.Configuration;
using SocialMediaManager.AI.Services;
using SocialMediaManager.Application.DTOs.AI;
using Xunit;

namespace SocialMediaManager.AI.Tests;

public class AIServiceTests
{
    private static SemanticKernelAIService CreateService()
    {
        var kernel = new Kernel();
        var options = Options.Create(new GroqAISettings());
        return new SemanticKernelAIService(kernel, options, NullLogger<SemanticKernelAIService>.Instance);
    }

    [Fact]
    public async Task AnalyzeCampaignPerformance_WhenMetricsAreEmpty_ReturnsInsufficientData()
    {
        var service = CreateService();
        var request = new PerformanceAnalysisRequestDto
        {
            CampaignName = "Launch Campaign",
            CampaignGoal = "Brand Awareness",
            Metrics = new List<PostMetricInputDto>()
        };

        var result = await service.AnalyzeCampaignPerformanceAsync(request);

        Assert.False(result.HasSufficientData);
        Assert.False(string.IsNullOrWhiteSpace(result.DataLimitationNote));
    }

    [Fact]
    public async Task MockAIService_GenerateMarketingPost_RequiresUserApproval()
    {
        var mockService = new MockAIService();
        var request = new GeneratePostRequestDto
        {
            CampaignName = "Summer Sale",
            Topic = "20% Discount",
            Platform = "LinkedIn"
        };

        var result = await mockService.GenerateMarketingPostAsync(request);

        Assert.True(result.RequiresUserApproval);
    }
}