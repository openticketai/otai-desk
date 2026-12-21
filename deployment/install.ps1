#Requires -Version 5.1
$ErrorActionPreference = "Stop"

Set-Location (Split-Path -Parent $PSScriptRoot)
Write-Host "==> Build and start OTAI Desk"
docker compose up -d --build
docker compose ps

Write-Host ""
Write-Host "Open http://localhost"
Write-Host "Sign in as admin, agent, or employee. Password: demo-password"
