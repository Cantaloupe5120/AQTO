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


## Local construction-reference index (first implementation)

From the repository root, run the Windows launcher (or pass a different folder):

```powershell
.\\scripts\\start-knowledge-agent.ps1
# Optional:
.\\scripts\\start-knowledge-agent.ps1 -KnowledgeRoot 'F:\\Your\\Reference\\Folder'
```

The launcher validates the folder, creates a per-session token if one is not already set, and starts the Local Agent. The token is printed to the terminal and should not be shared or committed.

Authenticated endpoints:

- `GET /api/v1/knowledge/status` — reports whether the root is configured and how many files are indexed; does not reveal the absolute path.
- `POST /api/v1/knowledge/scan` — recursively discovers supported PDF/Office/text files, calculates SHA-256, detects duplicate content, and writes a local metadata index under `%LOCALAPPDATA%\\AQTO\\knowledge`. Source files are read-only.
- `GET /api/v1/knowledge/search?q=...` — initial filename/path search (not full-text document search).

Example request:

```powershell
$headers = @{ Authorization = "Bearer $env:AQTO_LOCAL_AGENT_TOKEN" }
Invoke-RestMethod -Headers $headers http://127.0.0.1:8765/api/v1/knowledge/status
Invoke-RestMethod -Method Post -Headers $headers http://127.0.0.1:8765/api/v1/knowledge/scan
Invoke-RestMethod -Headers $headers 'http://127.0.0.1:8765/api/v1/knowledge/search?q=12%2F2021'
```

The first implementation is intentionally a metadata scanner, not yet a document reader: it does not extract PDF text, OCR scans, parse DOCX/XLSX tables, verify legal effectiveness, or provide semantic retrieval. Those must be implemented and tested before describing the folder as learned or production-ready.
