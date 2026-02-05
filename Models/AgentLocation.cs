using System;

namespace AgentTrackingAPI.Models
{
    public class AgentLocation
    {
        public int Id { get; set; }
        public string? Phone { get; set; }
        public double latitude { get; set; }
        public double longitude { get; set; }
    }
}

