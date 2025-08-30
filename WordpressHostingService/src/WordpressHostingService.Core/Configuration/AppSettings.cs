using System;

namespace WordpressHostingService.Core.Configuration
{
    public class AppSettings
    {
        public string ConnectionString { get; set; }
        public string WordpressApiUrl { get; set; }
        public string DockerHost { get; set; }
        public string DefaultHostingPlan { get; set; }
    }
}