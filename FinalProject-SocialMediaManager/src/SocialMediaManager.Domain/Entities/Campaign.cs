using SocialMediaManager.Domain.Entities;
using SocialMediaManager.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SocialMediaManager.Domain.BaseEntity
{
    public class Campaign : EntityBase
    {
        public string Name { get; private set; } = null!;
        public string? Description { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public decimal Budget { get; private set; }
        public CampaignStatus Status { get; private set; }

        private readonly List<Post> _posts = new();
        public IReadOnlyCollection<Post> Posts => _posts.AsReadOnly();

        private Campaign() { }

        public Campaign(string name, DateTime startDate, DateTime endDate, decimal budget, string? description = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Campaign name is required.", nameof(name));

            if (endDate <= startDate)
                throw new ArgumentException("End date must be after start date.");

            if (budget < 0)
                throw new ArgumentException("Budget cannot be negative.", nameof(budget));

            Name = name.Trim();
            Description = description?.Trim();
            StartDate = startDate;
            EndDate = endDate;
            Budget = budget;
            Status = CampaignStatus.Draft;
        }

        public void Activate()
        {
            if (Status == CampaignStatus.Cancelled || Status == CampaignStatus.Completed)
                throw new InvalidOperationException("Cannot activate a cancelled or completed campaign.");

            Status = CampaignStatus.Active;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Pause()
        {
            if (Status != CampaignStatus.Active)
                throw new InvalidOperationException("Only active campaigns can be paused.");

            Status = CampaignStatus.Paused;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Complete()
        {
            Status = CampaignStatus.Completed;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Cancel()
        {
            if (Status == CampaignStatus.Completed)
                throw new InvalidOperationException("Cannot cancel a completed campaign.");

            Status = CampaignStatus.Cancelled;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}