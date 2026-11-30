using System.Collections.Generic;

namespace SocialMediaManager.Application.DTOs.AI;

// 1. Content Generation DTOs
public class GeneratePostRequestDto
{
    public string CampaignName { get; set; } = string.Empty;
    public string CampaignGoal { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string Platform { get; set; } = "LinkedIn"; // Meta, Instagram, LinkedIn, X
    public string Tone { get; set; } = "Professional"; // Professional, Friendly, Urgent, Educational
    public string Language { get; set; } = "Arabic";
}

public class GeneratedPostDto
{
    public string Content { get; set; } = string.Empty;
    public string CallToAction { get; set; } = string.Empty;
    public string Platform { get; set; } = string.Empty;
    public bool RequiresUserApproval { get; set; } = true; // Never auto-publish
}

// 2. Hashtag Suggestion DTOs
public class HashtagRequestDto
{
    public string PostContent { get; set; } = string.Empty;
    public string Platform { get; set; } = "Instagram";
    public int MaxCount { get; set; } = 8;
}

public class HashtagSuggestionDto
{
    public List<string> Hashtags { get; set; } = new();
    public string Reasoning { get; set; } = string.Empty;
}

// 3. Best Posting Time DTOs
public class BestTimeRequestDto
{
    public string Platform { get; set; } = "LinkedIn";
    public string TargetAudience { get; set; } = string.Empty;
    public string Industry { get; set; } = string.Empty;
    public string TimeZone { get; set; } = "Africa/Cairo";
}

public class BestTimeSuggestionDto
{
    public List<string> RecommendedSlots { get; set; } = new();
    public string Explanation { get; set; } = string.Empty;
}

// 4. Performance Analysis DTOs
public class PostMetricInputDto
{
    public string PostTitle { get; set; } = string.Empty;
    public string Platform { get; set; } = string.Empty;
    public int? Likes { get; set; }
    public int? Comments { get; set; }
    public int? Shares { get; set; }
    public int? Reach { get; set; }
    public int? Impressions { get; set; }
}

public class PerformanceAnalysisRequestDto
{
    public string CampaignName { get; set; } = string.Empty;
    public string CampaignGoal { get; set; } = string.Empty;
    public List<PostMetricInputDto> Metrics { get; set; } = new();
}

public class CampaignPerformanceAnalysisDto
{
    public bool HasSufficientData { get; set; }
    public string Summary { get; set; } = string.Empty;
    public List<string> Insights { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();
    public string? DataLimitationNote { get; set; }
}