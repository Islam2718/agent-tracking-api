using Microsoft.AspNetCore.Mvc;
using AgentTrackingAPI.Models;

[ApiController]
[Route("api/agent-location")]
public class AgentLocationController : ControllerBase
{
    // 📍 Get all agents location
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(AgentLocationStore.Agents);
    }

    // 📍 Get agent location by phone number
    [HttpGet("{phone}")]
    public IActionResult GetByPhone(string phone)
    {
        var agent = AgentLocationStore.Agents
            .FirstOrDefault(a => a.Phone == phone);

        if (agent == null)
            return NotFound("Agent location not found");

        return Ok(agent);
    }

    // 📡 Mobile app → update location
    [HttpPost("update")]
    public IActionResult UpdateLocation([FromBody] AgentLocation request)
    {
        if (string.IsNullOrWhiteSpace(request.Phone))
            return BadRequest("Phone number is required");

        var existingAgent = AgentLocationStore.Agents
            .FirstOrDefault(a => a.Phone == request.Phone);

        if (existingAgent == null)
        {
            // ➕ New agent
            request.Id = AgentLocationStore.Agents.Any()
                ? AgentLocationStore.Agents.Max(a => a.Id) + 1
                : 1;

            AgentLocationStore.Agents.Add(request);
        }
        else
        {
            // 🔄 Update existing agent location
            existingAgent.latitude = request.latitude;
            existingAgent.longitude = request.longitude;
        }

        return Ok(new
        {
            message = "Location updated successfully"
        });
    }
}
