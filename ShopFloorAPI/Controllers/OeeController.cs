using Microsoft.AspNetCore.Mvc;
using ShopFloorAPI.Models;

namespace ShopFloorAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OeeController : ControllerBase
{
    private static readonly List<OeeSummary> _oee = new()
    {
        new OeeSummary { Line = "Line 1", Availability = 0.85, Performance = 0.91, Quality = 0.98 },
        new OeeSummary { Line = "Line 2", Availability = 0.92, Performance = 0.89, Quality = 0.97 },
        new OeeSummary { Line = "Line 3", Availability = 0.88, Performance = 0.94, Quality = 0.99 },
    };

    // GET api/oee
    [HttpGet]
    public ActionResult<IEnumerable<OeeSummary>> GetAll() => Ok(_oee);

    // GET api/oee/{line}
    [HttpGet("{line}")]
    public ActionResult<OeeSummary> GetByLine(string line)
    {
        var result = _oee.FirstOrDefault(o => o.Line.Equals(line, StringComparison.OrdinalIgnoreCase));
        return result is null ? NotFound($"Line '{line}' not found.") : Ok(result);
    }

    // GET api/oee/plant-average
    [HttpGet("plant-average")]
    public ActionResult<object> GetPlantAverage()
    {
        return Ok(new
        {
            PlantOee = Math.Round(_oee.Average(o => o.Oee), 4),
            WorldClassThreshold = 0.85,
            Status = _oee.Average(o => o.Oee) >= 0.85 ? "World Class" : "Below Target"
        });
    }
}
