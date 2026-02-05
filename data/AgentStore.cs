using AgentTrackingAPI.Models;

public static class AgentStore
{
    public static List<Agent> Agents { get; } = new List<Agent>
    {
        new Agent { Id = 1, Code = "AG001", Name = "Agent One", Phone = "01710001337", IsActive = true },
        new Agent { Id = 2, Code = "AG002", Name = "Agent Two", Phone = "01558824994", IsActive = true }
    };
}
