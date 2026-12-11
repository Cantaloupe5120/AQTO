# Initial Local Agent API Contract

This document defines a provisional contract for the AQTO Local Agent scaffold. It is not evidence that AutoCAD integration is already implemented.

## Base URL

`http://127.0.0.1:<configured-port>/api/v1`

The agent must bind to loopback only by default.

## Authentication

Operational endpoints require:

`Authorization: Bearer <local-agent-token>`

The token is generated/stored on the workstation and must not be committed. Health checks may expose only minimal process liveness and must not reveal project data.

## Endpoints

### GET /health

Returns process liveness and application version only. No drawing information.

### GET /cad/status

Returns connector state, AutoCAD process detection state, and a reason code. It must not claim a drawing is connected unless the connector confirms it.

### GET /cad/capabilities

Returns verified capabilities and their permission tier. Unverified or unavailable capabilities must be omitted or marked unavailable.

### GET /cad/drawing/summary

Future read-only endpoint. Returns active drawing identity, units, layer summary, and bounded entity counts only after a verified connector is implemented.

### POST /cad/commands

Future approved-command endpoint. Must accept typed allowlisted commands only, require an approval token bound to the exact payload, and return an operation ID. Arbitrary command strings are prohibited.

## Error shape

```json
{
  "error": {
    "code": "CONNECTOR_UNAVAILABLE",
    "message": "The AutoCAD connector is not available.",
    "correlationId": "..."
  }
}
```

Do not include stack traces, tokens, private file paths, or drawing contents in client-facing errors.

## Compatibility

Version the API under `/api/v1`. Breaking changes require a new version or explicit compatibility plan.
