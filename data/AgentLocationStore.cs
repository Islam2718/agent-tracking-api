using System.Collections.Concurrent;
using AgentTrackingAPI.Models;

public static class AgentLocationStore
{
    public static List<AgentLocation> Agents { get; } = new List<AgentLocation>
    {
        new AgentLocation { Id = 1,Phone = "01710001337", latitude = 22.451409 , longitude= 91.491010 },
        new AgentLocation { Id = 1,Phone = "01558824994", latitude = 22.836998, longitude= 91.028750 },
    };
}
