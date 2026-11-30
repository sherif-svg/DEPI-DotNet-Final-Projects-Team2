using SocialMediaManager.Domain.BaseEntity;
using SocialMediaManager.Domain.Enums;
using System.Net.Mime;

namespace SocialMediaManager.Domain.Entities
{
    #region Post Entity

    public class Post : EntityBase
    {
        public string Content { get; private set; } = null!;
        public ContentTones Tone { get; private set; }
        public DateTime? ScheduledAt { get; private set; }
        public bool IsPublished { get; private set; }

        public Guid CampaignId { get; private set; }
        public Campaign? Campaign { get; private set; }

        public Guid SocialPlatformId { get; private set; }
        public SocialPlatform? SocialPlatform { get; private set; }

        private readonly List<PostMetric> _metrics = new();
        public IReadOnlyCollection<PostMetric> Metrics => _metrics.AsReadOnly();

        private Post() { }

        public Post(string content, ContentTones tone, Guid campaignId, Guid socialPlatformId, DateTime? scheduledAt = null)
        {
            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("Post content cannot be empty.", nameof(content));

            Content = content.Trim();
            Tone = tone;
            CampaignId = campaignId;
            SocialPlatformId = socialPlatformId;
            ScheduledAt = scheduledAt;
            IsPublished = false;
        }

        public void Schedule(DateTime scheduledAt)
        {
            if (scheduledAt <= DateTime.UtcNow)
                throw new ArgumentException("Scheduled time must be in the future.");

            ScheduledAt = scheduledAt;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsPublished()
        {
            IsPublished = true;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    #endregion
}