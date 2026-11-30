using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace SocialMediaManager.Domain.BaseEntity
{
    public abstract class EntityBase:IdentityUser<Guid>
    {
            public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
            public DateTime? UpdatedAt { get; protected set; }
    }
}
