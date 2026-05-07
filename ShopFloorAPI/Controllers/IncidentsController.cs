using Microsoft.AspNetCore.Mvc;
using ShopFloorAPI.Models;

namespace ShopFloorAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IncidentsController : ControllerBase
{
    private static readonly List<Incident> _incidents = new()
    {
        new Incident { Id = 1, StationName = "Station A3", Severity = "Critical", Status = "Open",        Description = "Conveyor motor fault – line stopped",        ReportedAt = DateTime.UtcNow.AddHours(-2) },
        new Incident { Id = 2, StationName = "Station A2", Severity = "High",     Status = "In Progress", Description = "Sensor calibration drift detected",          ReportedAt = DateTime.UtcNow.AddHours(-5) },
        new Incident { Id = 3, StationName = "Station B3", Severity = "Medium",   Status = "Open",        Description = "Output below target – performance check",   ReportedAt = DateTime.UtcNow.AddHours(-1) },
        new Incident { Id = 4, StationName = "Station C2", Severity = "Low",      Status = "Resolved",    Description = "Scheduled maintenance completed",            ReportedAt = DateTime.UtcNow.AddDays(-1) },
        new Incident { Id = 5, StationName = "Station B1", Severity = "High",     Status = "Resolved",    Description = "PLC firmware updated – resolved timeout",   ReportedAt = DateTime.UtcNow.AddDays(-2) },
    };

    // GET api/incidents
    [HttpGet]
    public ActionResult<IEnumerable<Incident>> GetAll() => Ok(_incidents);

    // GET api/incidents/open
    [HttpGet("open")]
    public ActionResult<IEnumerable<Incident>> GetOpen() =>
        Ok(_incidents.Where(i => i.Status != "Resolved"));

    // GET api/incidents/critical
    [HttpGet("critical")]
    public ActionResult<IEnumerable<Incident>> GetCritical() =>
        Ok(_incidents.Where(i => i.Severity == "Critical"));

    // POST api/incidents
    [HttpPost]
    public ActionResult<Incident> Create([FromBody] Incident incident)
    {
        incident.Id = _incidents.Max(i => i.Id) + 1;
        incident.ReportedAt = DateTime.UtcNow;
        _incidents.Add(incident);
        return CreatedAtAction(nameof(GetAll), new { id = incident.Id }, incident);
    }

    // PATCH api/incidents/{id}/resolve
    [HttpPatch("{id}/resolve")]
    public ActionResult Resolve(int id)
    {
        var incident = _incidents.FirstOrDefault(i => i.Id == id);
        if (incident is null) return NotFound();
        incident.Status = "Resolved";
        return NoContent();
    }
}
