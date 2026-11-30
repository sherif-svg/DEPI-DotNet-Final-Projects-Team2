using SocialMediaManager.Domain.BaseEntity;
using SocialMediaManager.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SocialMediaManager.Domain.Entities
{
    public class SocialPlatform : EntityBase
    {
        public string Name { get; private set; } =null!;
        public PlatformType PlatformType { get; private set; }
        public string? AccountHandle { get; private set; }
        public bool IsConnected { get; private set; }

        private readonly List<Post> _posts = new();
        public IReadOnlyCollection<Post> Posts => _posts.AsReadOnly();

        private SocialPlatform() { }

        public SocialPlatform(string name, PlatformType platformType, string? accountHandle = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Platform name is required.", nameof(name));

            Name = name.Trim();
            PlatformType = platformType;
            AccountHandle = accountHandle?.Trim();
            IsConnected = true;
        }

        public void Connect() => IsConnected = true;

        public void Disconnect() => IsConnected = false;
    }
}
