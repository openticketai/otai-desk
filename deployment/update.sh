#!/usr/bin/env bash
# Build a second Desk, check /health, then send people to the new image.
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
cd "$root"
upstream="${AI_STUDIO_DESK_UPSTREAM_FILE:-$root/deployment/demo/caddy/desk-upstream.caddy}"

point_caddy() {
  printf 'reverse_proxy %s:8080\n' "$1" >"$upstream"
  docker compose exec -T caddy caddy reload --config /etc/caddy/Caddyfile
}

remove_next() {
  docker compose --profile next rm -sf desk-next >/dev/null 2>&1 || true
}

state="$(docker compose ps caddy --format '{{.State}}' 2>/dev/null || true)"
if [ "$state" != "running" ]; then
  echo "Start Desk first: ./deployment/install.sh or docker compose up -d." >&2
  exit 1
fi

if ! docker compose exec -T caddy ls /etc/caddy/desk-upstream.caddy >/dev/null 2>&1; then
  echo "==> Reload Caddy so it can switch Desk without a restart later"
  docker compose up -d --no-deps --force-recreate caddy
fi

if docker image inspect otai-desk-app:local >/dev/null 2>&1; then
  docker tag otai-desk-app:local otai-desk-app:previous
fi

echo "==> Build the new Desk while the current one keeps serving"
if ! docker compose --profile next up -d --no-deps --build --wait --wait-timeout 180 desk-next; then
  echo "The new Desk did not become healthy. People stay on the current one." >&2
  docker compose --profile next logs --tail 80 desk-next >&2 || true
  remove_next
  exit 1
fi

echo "==> Send people to the new Desk"
if ! point_caddy desk-next; then
  echo "Caddy did not switch. People stay on the current Desk." >&2
  point_caddy desk || true
  remove_next
  exit 1
fi

echo "==> Put that image on the normal desk service"
if ! docker compose up -d --no-deps --force-recreate --wait --wait-timeout 180 desk; then
  echo "The normal desk service did not become healthy. People stay on desk-next." >&2
  docker compose logs --tail 80 desk >&2 || true
  exit 1
fi

echo "==> Point Caddy at the normal desk service again"
point_caddy desk
remove_next
echo "Update finished. An open screen reconnects. The image you replaced is tagged otai-desk-app:previous."
