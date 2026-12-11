# AQTO.LocalAgent

A minimal Windows-side HTTP host scaffold for AQTO. It is deliberately limited to diagnostics until the AutoCAD MCP 1.6.0 package and current bridge are inspected.

## Requirements

- .NET 8 SDK/runtime.
- Windows workstation for eventual AutoCAD integration.

## Run

PowerShell:

```powershell
$env:AQTO_LOCAL_AGENT_TOKEN = [Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
dotnet run --project .\src\AQTO.LocalAgent\AQTO.LocalAgent.csproj
```

The service binds to `http://127.0.0.1:8765` by default. Override the port with `AQTO_LOCAL_AGENT_PORT`.

## Endpoints

- `GET /health` — process liveness only.
- `GET /api/v1/cad/status` — authenticated; currently reports connector unavailable.
- `GET /api/v1/cad/capabilities` — authenticated; currently advertises no capabilities.

Operational endpoints require `Authorization: Bearer <token>`.

## Important

This scaffold does **not** detect AutoCAD, read drawings, execute CAD commands, or connect to MCP yet. The explicit unavailable response is intentional; it prevents the UI from mistaking an unconfigured connector for a working integration.
