#!/bin/sh
# Create the Keycloak database on first Postgres init. Demo does not mount this script.
set -eu

: "${KEYCLOAK_DB_PASSWORD:?Set KEYCLOAK_DB_PASSWORD}"

psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname postgres \
  -v kcpass="$KEYCLOAK_DB_PASSWORD" <<'EOF'
SELECT format('CREATE ROLE keycloak LOGIN PASSWORD %L', :'kcpass')
WHERE NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'keycloak')\gexec
SELECT 'CREATE DATABASE keycloak OWNER keycloak'
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'keycloak')\gexec
EOF

psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname keycloak <<'EOF'
ALTER SCHEMA public OWNER TO keycloak;
GRANT ALL ON SCHEMA public TO keycloak;
EOF
