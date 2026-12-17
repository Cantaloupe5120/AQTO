# Connect the existing AutoCAD MCP server to ChatGPT

This guide reuses the workstation's existing AutoCAD MCP server (the same server currently used by Claude Desktop) and exposes it to ChatGPT through OpenAI Secure MCP Tunnel. It does not replace Claude Desktop, change AutoCAD, or expose the local MCP server to the public internet.

## Current repository status

- `autocad-mcp-1.6.0.mcpb` is stored on the repository's `main` branch.
- `src/AQTO.LocalAgent` is currently a diagnostic scaffold. Its CAD status endpoint intentionally reports `CONNECTOR_NOT_CONFIGURED`; it is **not** the AutoCAD MCP implementation and must not be used as the tunnel target.
- The MCPB bundle is a Claude Desktop package. The tunnel client needs the underlying MCP server's actual stdio command (or a Streamable HTTP endpoint), not the `.mcpb` filename itself.
- Do not copy credentials, private drawing files, or Claude secrets into GitHub.

## Confirmed AutoCAD MCP launch command

The user supplied this exact command and argument list from the working Claude Desktop configuration:

- Executable: `F:\KTXD\00. SETUP\Claude - AI\AUTOCAD\autocad-mcp\.venv\Scripts\python.exe`
- Arguments: `-m autocad_mcp`

The equivalent command line, with the executable path quoted because it contains spaces, is:

```powershell
"F:\KTXD\00. SETUP\Claude - AI\AUTOCAD\autocad-mcp\.venv\Scripts\python.exe" -m autocad_mcp
```

The setup script below uses this confirmed command by default. It does not ask the user to retype it. The tunnel process launches a separate MCP server process; it does not attach to Claude Desktop's already-running child process.

## Architecture

```text
ChatGPT custom MCP connector (Connection: Tunnel)
             |
      OpenAI MCP tunnel
             |
  tunnel-client on the Windows workstation
             |
  existing AutoCAD MCP server (stdio)
             |
  AutoCAD MCP Bridge 1.6.0 / local bridge
             |
          AutoCAD 2024
```

The tunnel client makes outbound HTTPS connections. The local MCP server remains private. Keep Claude Desktop's existing configuration unchanged.

## Prerequisites

1. AutoCAD 2024 and AutoCAD MCP Bridge 1.6.0 are working locally.
2. The confirmed command above is still the command used by Claude Desktop. If the virtual environment has moved, update the local script copy to the new path; do not commit workstation-specific secrets.
3. You have access to OpenAI Platform Tunnels and permission to create/use a tunnel, plus permission in the target ChatGPT workspace to add a custom MCP server.
4. Install the latest supported `tunnel-client` from the OpenAI Tunnels settings page or the official [openai/tunnel-client releases](https://github.com/openai/tunnel-client/releases).

## Create the tunnel and runtime key

1. Open [OpenAI Platform Tunnels](https://platform.openai.com/settings/organization/tunnels).
2. Create a tunnel and associate it with the ChatGPT workspace that will use it. Copy its `tunnel_id`.
3. Create a dedicated **runtime API key** with Tunnels Read + Use. Do not use an admin key as the long-running runtime key.
4. Keep the tunnel ID and key out of the repository. The runtime key is entered locally when the setup script asks for it.

Tunnel creation and workspace association are account-side actions and are not performed by GitHub Actions.

## Configure the workstation

Open PowerShell in the AQTO repository and run:

```powershell
.\scripts\Start-AQTOChatGPTTunnel.ps1
```

The script:
- uses the confirmed Python executable and `-m autocad_mcp` argument above;
- asks for the OpenAI tunnel ID;
- asks for the runtime API key using a secure prompt.

It creates a local `aqto-autocad` tunnel-client profile, runs `tunnel-client doctor`, then starts the tunnel client in the foreground. Keep that PowerShell window running. The script does not modify Claude's configuration or AutoCAD drawings.

If the MCP server requires environment variables not present in the supplied configuration, configure those locally in the process environment before running the script. Never put their values in the script, profile committed to Git, or chat.

## Add the tunnel in ChatGPT

1. In ChatGPT, open **Settings → Apps/Connectors** (the label may vary by workspace).
2. Choose **Add custom MCP server**.
3. Set **Connection** to **Tunnel**.
4. Select the tunnel created above, or enter its exact tunnel ID if it is not listed.
5. Review the tool permissions and risk warning, then create the connector.
6. Keep the local tunnel client running while discovering and calling tools.

Do not enter `127.0.0.1`, port `9877`, or the private MCP server URL into ChatGPT. ChatGPT connects to the OpenAI tunnel; the local tunnel client reaches the MCP server.

## Verification sequence

Do not claim the integration is ready until each checkpoint has evidence:

1. `tunnel-client doctor --profile aqto-autocad --explain` passes.
2. The tunnel-client health/readiness surfaces report healthy and ready.
3. ChatGPT discovers the expected AutoCAD MCP tools.
4. A read-only call returns the active drawing and basic drawing metadata.
5. A controlled test drawing is used for a small closed square (1,000 mm side). Read the resulting polyline back from AutoCAD and compare:
   - Area = 1,000,000 mm² (1 m²)
   - Perimeter = 4,000 mm (4 m)
6. Only after the read-only test passes, test command/LISP execution on a disposable drawing. Keep undo/rollback available.

Never run the square test against the user's production drawing without explicit confirmation. Do not test destructive commands or arbitrary LISP from untrusted input.

## Troubleshooting

- **Tunnel not listed in ChatGPT:** confirm the tunnel is associated with the target ChatGPT workspace, and that the connector operator has Tunnels Read + Use.
- **No tools discovered:** confirm the tunnel client is still running and healthy; rerun `tunnel-client doctor --profile aqto-autocad --explain`.
- **MCP process exits:** verify the Python executable exists at the confirmed path, the `autocad_mcp` module imports in that virtual environment, and any required local environment variables are set.
- **Bridge is connected in Claude but not in the tunnel process:** Claude's running MCP child process is not automatically shared. The tunnel client launches its own MCP server process. Confirm the MCP server and Bridge support two concurrent instances/connections before running both simultaneously; if not, coordinate a single shared server process instead.
- **Authentication errors:** create/use a runtime key, not an admin key. Never paste the key into logs or issue reports.

## Scope and limitations

This integration makes the existing MCP tool surface available to ChatGPT; it does not by itself implement AQTO's planned Local Agent, CAD quantity-takeoff logic, F1 integration, or multi-agent governance. Those remain separate engineering milestones. The command has been captured from the user's configuration, but end-to-end operation still requires local tunnel setup and a live CAD verification.
