#!/bin/bash
# Render the realm import. Compose runs this before Keycloak starts.
set -eu

secret="${AI_STUDIO_DESK_OIDC_CLIENT_SECRET:?Set AI_STUDIO_DESK_OIDC_CLIENT_SECRET}"
ssl="${AI_STUDIO_DESK_KEYCLOAK_SSL:?Set AI_STUDIO_DESK_KEYCLOAK_SSL}"
: "${LDAP_ADMIN_PASSWORD:?Set LDAP_ADMIN_PASSWORD}"
: "${AI_STUDIO_DESK_PUBLIC_URL:?Set AI_STUDIO_DESK_PUBLIC_URL}"

case "$ssl" in
  none | external | all) ;;
  *)
    echo "AI_STUDIO_DESK_KEYCLOAK_SSL must be none, external, or all" >&2
    exit 1
    ;;
esac
case "$secret" in
  *['|\&']*)
    echo "AI_STUDIO_DESK_OIDC_CLIENT_SECRET must not contain \\ | or &" >&2
    exit 1
    ;;
esac

mkdir -p /opt/keycloak/data/import
sed \
  -e "s/__LDAP_BIND_PASSWORD__/${LDAP_ADMIN_PASSWORD}/g" \
  -e "s#__PUBLIC_ORIGIN__#${AI_STUDIO_DESK_PUBLIC_URL}#g" \
  -e "s/otai-desk-keycloak-client-secret/${secret}/g" \
  -e "s/\"sslRequired\": \"none\"/\"sslRequired\": \"${ssl}\"/" \
  /realm/realm.json > /opt/keycloak/data/import/otai-realm.json
chmod 644 /opt/keycloak/data/import/otai-realm.json
