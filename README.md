# ShopFloor360 API

A RESTful Web API built with **ASP.NET Core 10** for querying and updating manufacturing floor data held in an in-memory store (seed data; state resets on restart — no database) — production stations, OEE metrics and incident management.

A standalone REST API covering the same problem domain as the [ShopFloor360 React dashboard](https://talalrahahleh.github.io/shopfloor360/). The two are independent — the dashboard does not currently consume this API.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 10 (C#) |
| API Style | REST / JSON |
| Automation | PowerShell 7 |
| Documentation | Swagger / OpenAPI |

---

## Endpoints

### Stations
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/stations` | All production stations |
| GET | `/api/stations/{id}` | Station by ID |
| GET | `/api/stations/filter?line=Line 1&status=Running` | Filter by line or status |
| GET | `/api/stations/summary` | Count by status + average OEE |

### OEE
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/oee` | OEE breakdown for all lines |
| GET | `/api/oee/{line}` | OEE for a specific line |
| GET | `/api/oee/plant-average` | Plant-wide OEE + world-class threshold check |

### Incidents
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/incidents` | All incidents |
| GET | `/api/incidents/open` | Open and in-progress incidents |
| GET | `/api/incidents/critical` | Critical severity only |
| POST | `/api/incidents` | Log a new incident |
| PATCH | `/api/incidents/{id}/resolve` | Mark incident as resolved |

---

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- PowerShell 7+ (for the automation script)

### Run the API
```bash
cd ShopFloorAPI
dotnet run
```
API runs at `http://localhost:5000`. Swagger UI available at `http://localhost:5000/swagger/index.html`.

### Run the PowerShell report
```powershell
# Full report
.\Get-ShopFloorReport.ps1

# Critical incidents only
.\Get-ShopFloorReport.ps1 -ShowCriticalOnly

# Custom API URL
.\Get-ShopFloorReport.ps1 -BaseUrl "http://localhost:5000"
```

---

## Project Structure

```
shopfloor-api/
├── ShopFloorAPI/
│   ├── Controllers/
│   │   ├── StationsController.cs
│   │   ├── IncidentsController.cs
│   │   └── OeeController.cs
│   ├── Models/
│   │   └── ShopFloorModels.cs
│   ├── Program.cs
│   └── ShopFloorAPI.csproj
├── Get-ShopFloorReport.ps1
└── README.md
```

---

## Author

**Talal Rahahleh**  
B.Sc. Computer Engineering — German Jordanian University (GJU)  
[linkedin.com/in/talal-rahahleh](https://www.linkedin.com/in/talal-rahahleh)
