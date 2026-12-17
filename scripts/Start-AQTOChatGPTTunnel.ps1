[CmdletBinding()]
param(
    [string]$Profile = "aqto-autocad"
)

$ErrorActionPreference = "Stop"

function Read-RequiredValue([string]$Prompt) {
    while ($true) {
        $value = Read-Host $Prompt
        if (-not [string]::IsNullOrWhiteSpace($value)) { return $value.Trim() }
        Write-Host "Value is required." -ForegroundColor Yellow
    }
}

$TunnelClient = Get-Command "tunnel-client" -ErrorAction SilentlyContinue
if (-not $TunnelClient) {
    throw "tunnel-client was not found. Install the latest official OpenAI tunnel-client and reopen PowerShell."
}

Write-Host "AQTO / ChatGPT AutoCAD MCP tunnel setup" -ForegroundColor Cyan
Write-Host "This creates a local profile only. It does not change Claude Desktop or AutoCAD."

$TunnelId = Read-RequiredValue "OpenAI tunnel_id"

# Confirmed from the user's working Claude Desktop configuration.
# Keep the executable path quoted because it contains spaces.
$McpCommand = '"F:\KTXD\00. SETUP\Claude - AI\AUTOCAD\autocad-mcp\.venv\Scripts\python.exe" -m autocad_mcp'

$SecureKey = Read-Host "OpenAI runtime API key (hidden input)" -AsSecureString
$Bstr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($SecureKey)
try {
    $RuntimeKey = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($Bstr)
    if ([string]::IsNullOrWhiteSpace($RuntimeKey)) { throw "Runtime API key is required." }
    $env:CONTROL_PLANE_API_KEY = $RuntimeKey

    & $TunnelClient.Source init --sample sample_mcp_stdio_local --profile $Profile --tunnel-id $TunnelId --mcp-command $McpCommand
    if ($LASTEXITCODE -ne 0) { throw "tunnel-client init failed with exit code $LASTEXITCODE." }

    & $TunnelClient.Source doctor --profile $Profile --explain
    if ($LASTEXITCODE -ne 0) { throw "tunnel-client doctor failed with exit code $LASTEXITCODE. Resolve the reported issue before continuing." }

    Write-Host "Starting tunnel client. Keep this window open while using ChatGPT." -ForegroundColor Green
    & $TunnelClient.Source run --profile $Profile
    if ($LASTEXITCODE -ne 0) { throw "tunnel-client exited with code $LASTEXITCODE." }
}
finally {
    Remove-Item Env:\CONTROL_PLANE_API_KEY -ErrorAction SilentlyContinue
    $RuntimeKey = $null
    if ($Bstr -ne [IntPtr]::Zero) {
        [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($Bstr)
    }
}
