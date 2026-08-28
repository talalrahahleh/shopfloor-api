using Microsoft.AspNetCore.Mvc;
using ShopFloorAPI.Models;

namespace ShopFloorAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StationsController : ControllerBase
{
    private static readonly List<Station> _stations = new()
    {
        new Station { Id = 1, Name = "Station A1", Line = "Line 1", Status = "Running", Oee = 0.87, UptimePercent = 94.2, OutputCount = 412, TargetCount = 450 },
        new Station { Id = 2, Name = "Station A2", Line = "Line 1", Status = "Idle",    Oee = 0.71, UptimePercent = 80.5, OutputCount = 300, TargetCount = 450 },
        new Station { Id = 3, Name = "Station A3", Line = "Line 1", Status = "Fault",   Oee = 0.00, UptimePercent = 0.0,  OutputCount = 0,   TargetCount = 450 },
        new Station { Id = 4, Name = "Station B1", Line = "Line 2", Status = "Running", Oee = 0.92, UptimePercent = 97.1, OutputCount = 438, TargetCount = 450 },
        new Station { Id = 5, Name = "Station B2", Line = "Line 2", Status = "Running", Oee = 0.85, UptimePercent = 91.0, OutputCount = 405, TargetCount = 450 },
        new Station { Id = 6, Name = "Station B3", Line = "Line 2", Status = "Idle",    Oee = 0.65, UptimePercent = 75.3, OutputCount = 270, TargetCount = 450 },
        new Station { Id = 7, Name = "Station C1", Line = "Line 3", Status = "Running", Oee = 0.89, UptimePercent = 95.5, OutputCount = 422, TargetCount = 450 },
        new Station { Id = 8, Name = "Station C2", Line = "Line 3", Status = "Running", Oee = 0.78, UptimePercent = 88.2, OutputCount = 370, TargetCount = 450 },
    };

    // GET api/stations
    [HttpGet]
    public ActionResult<IEnumerable<Station>> GetAll() => Ok(_stations);

    // GET api/stations/{id}
    [HttpGet("{id}")]
    public ActionResult<Station> GetById(int id)
    {
        var station = _stations.FirstOrDefault(s => s.Id == id);
        return station is null ? NotFound($"Station {id} not found.") : Ok(station);
    }

    // GET api/stations/filter?line=Line 1&status=Running
    [HttpGet("filter")]
    public ActionResult<IEnumerable<Station>> GetByLine([FromQuery] string? line, [FromQuery] string? status)
    {
        var result = _stations.AsQueryable();
        if (!string.IsNullOrEmpty(line))
            result = result.Where(s => s.Line.Equals(line, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrEmpty(status))
            result = result.Where(s => s.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        return Ok(result.ToList());
    }

    // GET api/stations/summary
    [HttpGet("summary")]
    public ActionResult<object> GetSummary()
    {
        return Ok(new
        {
            Total = _stations.Count,
            Running = _stations.Count(s => s.Status == "Running"),
            Idle = _stations.Count(s => s.Status == "Idle"),
            Fault = _stations.Count(s => s.Status == "Fault"),
            AverageOee = Math.Round(_stations.Where(s => s.Oee > 0).Average(s => s.Oee), 4)
        });
    }
}
