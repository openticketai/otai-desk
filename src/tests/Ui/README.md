---
title: "OTAI Desk Playwright UI walk"
description: "How to run one Playwright profile against a Desk that is already up."
---

# Desk UI walk

Playwright signs in, switches the UI to English, opens each page in the Desk shell, fills the new-ticket form, and submits Create. Screenshots and video are written under `artifacts/`. That folder is gitignored.

The test does nothing unless `AI_STUDIO_DESK_URL` is set. `dotnet test otai-desk/OtaiDesk.slnx` does not start a browser and does not start Docker Compose.

## One-time browser install

```powershell
dotnet build otai-desk/code/src/tests/Ui/OtaiDesk.UiTests.csproj
pwsh otai-desk/code/src/tests/Ui/bin/Debug/net11.0/playwright.ps1 install chromium
```

Chromium is stored in the user Playwright cache, not in this repo.

## Run one profile

Desk must already be running. The demo LDAP users are `admin`, `agent`, and `employee`. Their password is `demo-password` (`otai-desk/code/deployment/ldap/bootstrap.ldif`). Use `admin` so the admin pages are on screen. Sign-in is the Keycloak page at `/login`.

```powershell
$env:AI_STUDIO_DESK_URL = "http://localhost:8080"
$env:AI_STUDIO_DESK_UI_USER = "admin"
$env:AI_STUDIO_DESK_UI_PASSWORD = "demo-password"
$env:AI_STUDIO_DESK_UI_PROFILE = "normal"
dotnet test otai-desk/code/src/tests/Ui/OtaiDesk.UiTests.csproj --nologo
```

Change `AI_STUDIO_DESK_UI_PROFILE` to run a different profile. If it is unset, the profile is `normal`. Set `AI_STUDIO_DESK_UI_HEADED=1` to show the browser.

| Profile | Viewport | Extra |
| --- | --- | --- |
| `normal` | 1280×720 (Playwright desktop default) | Assertions that each page and the create action finished |
| `large` | 1920×1080 | Video |
| `laptop` | 1440×900 | Video |
| `smartphone` | 390×844, touch | Video |
| `laptop-bigger-fonts` | 1440×900 | Video. Init script sets `html` font-size to 22px. Product CSS is unchanged |
| `laptop-bigger-fonts-slower` | 1440×900 | Same 22px font, 700ms slow motion, and a pause before each action |

Every profile, including `normal`, records `artifacts/<profile>/video/walk.webm` and writes full-page PNGs to `artifacts/<profile>/screenshots/`.

The shot list for the recording is `video-transcript.md`.
