#!/bin/sh
# One plain pg_basebackup of the whole cluster. Safe to run while Desk is up.
set -eu

base_backups=/var/lib/postgresql/base-backups
retention_days="$(/bin/sh /opt/otai-desk-postgres/read-settings.sh retention)"
stamp="$(date -u +%Y%m%dT%H%M%SZ)"
lock="$base_backups/.lock"
tmp="$base_backups/.partial-$stamp"
dest="$base_backups/base-$stamp"

mkdir -p "$base_backups"
# flock releases when this process exits, including a crash.
exec 9>"$lock"
if ! flock -n 9; then
  echo "otai-desk base backup already running" >&2
  exit 0
fi
trap 'rm -rf "$tmp"' EXIT INT TERM

rm -rf "$tmp"
pg_basebackup -D "$tmp" -Fp -Xs -U otai -l "otai-desk-$stamp"
mv "$tmp" "$dest"
trap - EXIT INT TERM
echo "otai-desk base backup $dest"

/bin/sh /opt/otai-desk-postgres/prune-backups.sh "$retention_days"
