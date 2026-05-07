# ShopFloor360 - API Query Script
# Queries the ShopFloorAPI and outputs a formatted production report
# Usage: .\Get-ShopFloorReport.ps1 [-BaseUrl <url>] [-ShowCriticalOnly]

param(
    [string]$BaseUrl = "http://localhost:5000",
    [switch]$ShowCriticalOnly
)

function Write-Header {
    param([string]$Title)
    Write-Host "`n=== $Title ===" -ForegroundColor Cyan
    Write-Host ("-" * 50) -ForegroundColor DarkGray
}

function Get-ApiData {
    param([string]$Endpoint)
    try {
        $response = Invoke-RestMethod -Uri "$BaseUrl$Endpoint" -Method GET -ContentType "application/json"
        return $response
    }
    catch {
        Write-Host "ERROR: Could not reach $Endpoint - $($_.Exception.Message)" -ForegroundColor Red
        return $null
    }
}

# ── Station Summary ──────────────────────────────────────────
Write-Header "STATION SUMMARY"
$summary = Get-ApiData "/api/stations/summary"
if ($summary) {
    Write-Host "Total Stations : $($summary.total)"
    Write-Host "Running        : $($summary.running)" -ForegroundColor Green
    Write-Host "Idle           : $($summary.idle)"    -ForegroundColor Yellow
    Write-Host "Fault          : $($summary.fault)"   -ForegroundColor Red
    Write-Host ("Average OEE    : {0:P1}" -f $summary.averageOee)
}

# ── Station Status Grid ──────────────────────────────────────
Write-Header "STATION STATUS"
$stations = Get-ApiData "/api/stations"
if ($stations) {
    $stations | Format-Table -AutoSize @(
        @{Label="ID";   Expression={$_.id}},
        @{Label="Name"; Expression={$_.name}},
        @{Label="Line"; Expression={$_.line}},
        @{Label="Status"; Expression={
            $color = switch ($_.status) {
                "Running" { "Green" }
                "Idle"    { "Yellow" }
                "Fault"   { "Red" }
                default   { "White" }
            }
            $_.status
        }},
        @{Label="OEE";    Expression={"{0:P1}" -f $_.oee}},
        @{Label="Uptime"; Expression={"{0:F1}%" -f $_.uptimePercent}},
        @{Label="Output"; Expression={"$($_.outputCount) / $($_.targetCount)"}}
    )
}

# ── Faulty Stations ──────────────────────────────────────────
$faultStations = Get-ApiData "/api/stations/filter?status=Fault"
if ($faultStations -and $faultStations.Count -gt 0) {
    Write-Host "`nFAULT ALERT: $($faultStations.Count) station(s) currently offline:" -ForegroundColor Red
    $faultStations | ForEach-Object { Write-Host "  - $($_.name) ($($_.line))" -ForegroundColor Red }
}

# ── OEE by Line ──────────────────────────────────────────────
Write-Header "OEE BY LINE"
$oeeData = Get-ApiData "/api/oee"
if ($oeeData) {
    $oeeData | Format-Table -AutoSize @(
        @{Label="Line";         Expression={$_.line}},
        @{Label="Availability"; Expression={"{0:P1}" -f $_.availability}},
        @{Label="Performance";  Expression={"{0:P1}" -f $_.performance}},
        @{Label="Quality";      Expression={"{0:P1}" -f $_.quality}},
        @{Label="OEE";          Expression={"{0:P1}" -f $_.oee}}
    )
}

$plantAvg = Get-ApiData "/api/oee/plant-average"
if ($plantAvg) {
    $color = if ($plantAvg.status -eq "World Class") { "Green" } else { "Yellow" }
    Write-Host ("Plant OEE Average: {0:P1} [{1}]" -f $plantAvg.plantOee, $plantAvg.status) -ForegroundColor $color
}

# ── Open Incidents ───────────────────────────────────────────
Write-Header "OPEN INCIDENTS"
$endpoint = if ($ShowCriticalOnly) { "/api/incidents/critical" } else { "/api/incidents/open" }
$incidents = Get-ApiData $endpoint

if ($incidents -and $incidents.Count -gt 0) {
    $incidents | Format-Table -AutoSize @(
        @{Label="ID";          Expression={$_.id}},
        @{Label="Station";     Expression={$_.stationName}},
        @{Label="Severity";    Expression={$_.severity}},
        @{Label="Status";      Expression={$_.status}},
        @{Label="Description"; Expression={
            $desc = $_.description
            if ($desc.Length -gt 45) { $desc.Substring(0, 42) + "..." } else { $desc }
        }}
    )
} else {
    Write-Host "No open incidents." -ForegroundColor Green
}

Write-Host "`nReport generated: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')" -ForegroundColor DarkGray
