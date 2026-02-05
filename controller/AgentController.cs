using AgentTrackingAPI.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AgentController : ControllerBase
{
    // GET: api/agent
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(AgentStore.Agents);
    }

    // GET: api/agent/5
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var agent = AgentStore.Agents.FirstOrDefault(a => a.Id == id);
        if (agent == null)
            return NotFound("Agent not found");

        return Ok(agent);
    }

    // POST: api/agent
    [HttpPost]
    public IActionResult Create([FromBody] Agent agent)
    {
        agent.Id = AgentStore.Agents.Any()
            ? AgentStore.Agents.Max(a => a.Id) + 1
            : 1;

        AgentStore.Agents.Add(agent);
        return CreatedAtAction(nameof(GetById), new { id = agent.Id }, agent);
    }

    // PUT: api/agent/5
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Agent updatedAgent)
    {
        var agent = AgentStore.Agents.FirstOrDefault(a => a.Id == id);
        if (agent == null)
            return NotFound("Agent not found");

        agent.Code = updatedAgent.Code;
        agent.Name = updatedAgent.Name;
        agent.Phone = updatedAgent.Phone;
        agent.IsActive = updatedAgent.IsActive;

        return Ok(agent);
    }

    // DELETE: api/agent/5
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var agent = AgentStore.Agents.FirstOrDefault(a => a.Id == id);
        if (agent == null)
            return NotFound("Agent not found");

        AgentStore.Agents.Remove(agent);
        return NoContent();
    }
}
