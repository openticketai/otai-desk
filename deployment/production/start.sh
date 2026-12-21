#!/bin/sh
# Read this machine's RAM, write the service caps, then start production Desk.
set -eu
cd "$(dirname "$0")"
sh ../size-host.sh --write
exec docker compose up "$@"
