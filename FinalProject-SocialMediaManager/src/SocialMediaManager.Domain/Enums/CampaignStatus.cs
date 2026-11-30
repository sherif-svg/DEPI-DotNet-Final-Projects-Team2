using System;
using System.Collections.Generic;
using System.Text;

namespace SocialMediaManager.Domain.Enums
{
    public enum CampaignStatus
    {
        Draft = 0,
        Scheduled = 1,
        Active = 2,
        Paused = 3,
        Completed = 4,
        Cancelled = 5
    }
}
