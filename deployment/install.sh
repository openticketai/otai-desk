#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"
export AI_STUDIO_DESK_STACK_DIR="$ROOT"

echo "==> Build and start OTAI Desk"
docker compose up -d --build
docker compose ps

echo
echo "Open http://localhost"
echo "Sign in as admin, agent, or employee. Password: demo-password"
