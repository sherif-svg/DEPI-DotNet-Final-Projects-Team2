using SocialMediaManager.Domain.BaseEntity;

namespace SocialMediaManager.Domain.Entities
{
    #region Post Metric Entity

    public class PostMetric : EntityBase
    {
        public int Likes { get; private set; }
        public int Comments { get; private set; }
        public int Shares { get; private set; }
        public int Reach { get; private set; }
        public DateTime RecordedAt { get; private set; }

        public Guid PostId { get; private set; }
        public Post? Post { get; private set; }

        private PostMetric() { }

        public PostMetric(Guid postId, int likes, int comments, int shares, int reach)
        {
            if (likes < 0 || comments < 0 || shares < 0 || reach < 0)
                throw new ArgumentException("Metrics values cannot be negative.");

            PostId = postId;
            Likes = likes;
            Comments = comments;
            Shares = shares;
            Reach = reach;
            RecordedAt = DateTime.UtcNow;
        }

        public void UpdateMetrics(int likes, int comments, int shares, int reach)
        {
            if (likes < 0 || comments < 0 || shares < 0 || reach < 0)
                throw new ArgumentException("Metrics values cannot be negative.");

            Likes = likes;
            Comments = comments;
            Shares = shares;
            Reach = reach;
            RecordedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    #endregion
}
