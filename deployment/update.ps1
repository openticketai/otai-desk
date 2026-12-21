#Requires -Version 5.1
# Build a second Desk, check /health, then send people to the new image.
$ErrorActionPreference = "Stop"
if (Get-Variable PSNativeCommandUseErrorActionPreference -ErrorAction SilentlyContinue) {
    $PSNativeCommandUseErrorActionPreference = $false
}
Set-Location $PSScriptRoot
$upstream = if ($env:AI_STUDIO_DESK_UPSTREAM_FILE) { $env:AI_STUDIO_DESK_UPSTREAM_FILE } else { Join-Path $PSScriptRoot "deployment\demo\caddy\desk-upstream.caddy" }

function Point-Caddy([string]$Service) {
    [System.IO.File]::WriteAllText($upstream, "reverse_proxy ${Service}:8080`n")
    docker compose exec -T caddy caddy reload --config /etc/caddy/Caddyfile
    if ($LASTEXITCODE -ne 0) { throw "caddy reload failed" }
}

function Remove-Next {
    docker compose --profile next rm -sf desk-next desk-next-health | Out-Null
}

function Wait-Healthy([string]$Service, [string]$ComposeProfile) {
    $deadline = (Get-Date).AddMinutes(3)
    do {
        if ($ComposeProfile) {
            $status = docker compose --profile $ComposeProfile ps $Service --format "{{.Status}}"
        }
        else {
            $status = docker compose ps $Service --format "{{.Status}}"
        }
        if ($status -like "*(healthy)*") { return }
        Start-Sleep -Seconds 3
    } while ((Get-Date) -lt $deadline)
    throw "$Service did not become healthy"
}

$state = docker compose ps caddy --format "{{.State}}"
if ($state -ne "running") {
    throw "Start Desk first: .\install.ps1 or docker compose up -d."
    throw "Start Desk first: .\deployment\install.ps1 or docker compose up -d."

    docker compose exec -T caddy ls /etc/caddy/desk-upstream.caddy | Out-Null
    if ($LASTEXITCODE -ne 0) {
        Write-Host "==> Reload Caddy so it can switch Desk without a restart later"
        docker compose up -d --no-deps --force-recreate caddy
        if ($LASTEXITCODE -ne 0) { throw "caddy recreate failed" }
    }

    docker image inspect otai-desk-app:local | Out-Null
    if ($LASTEXITCODE -eq 0) {
        docker tag otai-desk-app:local otai-desk-app:previous
        if ($LASTEXITCODE -ne 0) { throw "could not tag the current image" }
    }

    Write-Host "==> Build the new Desk while the current one keeps serving"
    docker compose --profile next up -d --no-deps --build desk-next desk-next-health
    if ($LASTEXITCODE -ne 0) { throw "the new Desk did not start" }

    Write-Host "==> Check /health on the new Desk"
    try {
        Wait-Healthy "desk-next-health" "next"
    }
    catch {
        Write-Host "The new Desk did not become healthy. People stay on the current one."
        docker compose --profile next logs --tail 80 desk-next
        Remove-Next
        throw
    }

    Write-Host "==> Send people to the new Desk"
    try {
        Point-Caddy "desk-next"
    }
    catch {
        Write-Host "Caddy did not switch. People stay on the current Desk."
        [System.IO.File]::WriteAllText($upstream, "reverse_proxy desk:8080`n")
        docker compose exec -T caddy caddy reload --config /etc/caddy/Caddyfile | Out-Null
        Remove-Next
        throw
    }

    Write-Host "==> Put that image on the normal desk service"
    docker compose up -d --no-deps --force-recreate desk
    if ($LASTEXITCODE -ne 0) {
        throw "The normal desk service did not restart. People are on desk-next. Leave it running."
    }
    docker compose up -d --no-deps --force-recreate desk-health
    if ($LASTEXITCODE -ne 0) { throw "desk health sidecar did not restart" }

    try {
        Wait-Healthy "desk-health" ""
    }
    catch {
        Write-Host "The normal desk service did not become healthy. People stay on desk-next."
        docker compose logs --tail 80 desk
        throw
    }

    Write-Host "==> Point Caddy at the normal desk service again"
    Point-Caddy "desk"
    Remove-Next
    Write-Host "Update finished. An open screen reconnects. The image you replaced is tagged otai-desk-app:previous."
