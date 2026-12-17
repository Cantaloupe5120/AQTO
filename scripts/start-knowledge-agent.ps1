param(
    [string]$KnowledgeRoot = 'F:\\KTXD\\0. TAI LIEU THAM KHAO\\Thông tư định mức - AI'
)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$project = Join-Path $repoRoot 'src\\AQTO.LocalAgent\\AQTO.LocalAgent.csproj'

if (-not (Test-Path -LiteralPath $KnowledgeRoot -PathType Container)) {
    throw "Không tìm thấy thư mục dữ liệu: $KnowledgeRoot"
}
if (-not (Test-Path -LiteralPath $project -PathType Leaf)) {
    throw "Không tìm thấy AQTO Local Agent project: $project"
}

$env:AQTO_KNOWLEDGE_ROOT = (Resolve-Path -LiteralPath $KnowledgeRoot).Path
if ([string]::IsNullOrWhiteSpace($env:AQTO_LOCAL_AGENT_TOKEN)) {
    $bytes = [Security.Cryptography.RandomNumberGenerator]::GetBytes(32)
    $env:AQTO_LOCAL_AGENT_TOKEN = [Convert]::ToHexString($bytes)
}

Write-Host 'AQTO Knowledge Agent configuration' -ForegroundColor Cyan
Write-Host "Nguồn dữ liệu: $env:AQTO_KNOWLEDGE_ROOT"
Write-Host 'Chế độ quét: chỉ đọc; không sửa tài liệu gốc.'
Write-Host 'API: http://127.0.0.1:8765'
Write-Host 'Bearer token (chỉ dùng trong phiên PowerShell này):' -ForegroundColor Yellow
Write-Host $env:AQTO_LOCAL_AGENT_TOKEN
Write-Host ''
Write-Host 'Khởi động Local Agent...' -ForegroundColor Green

dotnet run --project $project
