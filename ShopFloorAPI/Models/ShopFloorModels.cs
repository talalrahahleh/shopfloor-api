namespace ShopFloorAPI.Models;

public class Station
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Line { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;   // Running | Idle | Fault
    public double Oee { get; set; }
    public double UptimePercent { get; set; }
    public int OutputCount { get; set; }
    public int TargetCount { get; set; }
}

public class Incident
{
    public int Id { get; set; }
    public string StationName { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;  // Critical | High | Medium | Low
    public string Status { get; set; } = string.Empty;    // Open | In Progress | Resolved
    public string Description { get; set; } = string.Empty;
    public DateTime ReportedAt { get; set; }
}

public class OeeSummary
{
    public string Line { get; set; } = string.Empty;
    public double Availability { get; set; }
    public double Performance { get; set; }
    public double Quality { get; set; }
    public double Oee => Math.Round(Availability * Performance * Quality, 4);
}
