#!/bin/bash
# Start Keycloak. The init container has already rendered the realm file.
set -eu

realm=/opt/keycloak/data/import/otai-realm.json
if [ ! -f "$realm" ]; then
  echo "Keycloak realm file is missing. Start the stack with docker compose up so the init container can write it." >&2
  exit 1
fi

mode="${AI_STUDIO_DESK_KEYCLOAK_COMMAND:-start-dev}"
case "$mode" in
  start | start-dev) ;;
  *)
    echo "AI_STUDIO_DESK_KEYCLOAK_COMMAND must be start or start-dev" >&2
    exit 1
    ;;
esac

apply_login_theme() {
  admin_user="${KC_BOOTSTRAP_ADMIN_USERNAME:?Set KC_BOOTSTRAP_ADMIN_USERNAME}"
  admin_password="${KC_BOOTSTRAP_ADMIN_PASSWORD:?Set KC_BOOTSTRAP_ADMIN_PASSWORD}"
  tries=0
  until /opt/keycloak/bin/kcadm.sh config credentials \
    --server http://127.0.0.1:8080/auth \
    --realm master \
    --user "$admin_user" \
    --password "$admin_password" >/dev/null 2>&1; do
    tries=$((tries + 1))
    if [ "$tries" -ge 60 ]; then
      echo "Keycloak admin login failed. The Desk login theme was not applied." >&2
      return 1
    fi
    sleep 2
  done
  /opt/keycloak/bin/kcadm.sh update realms/otai \
    -s loginTheme=otai-desk \
    -s displayName="OTAI Desk"
}

# Apply the theme after Keycloak is up. exec keeps kc.sh as PID 1.
apply_login_theme &
exec /opt/keycloak/bin/kc.sh "$mode" --import-realm
