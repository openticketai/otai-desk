#!/bin/sh
# Restore the Postgres data directory to a UTC timestamp. Postgres must be stopped.
set -eu

pgdata=/var/lib/postgresql/data
base_backups=/var/lib/postgresql/base-backups
wal_archive=/var/lib/postgresql/wal-archive

start_epoch() {
  label="$1/backup_label"
  start="$(sed -n 's/^START TIME: \(.*\) UTC$/\1/p' "$label")"
  [ -n "$start" ] || return 1
  date -u -d "$start" +%s
}

list_backups() {
  found=0
  for dir in "$base_backups"/base-*; do
    [ -d "$dir" ] || continue
    [ -f "$dir/backup_label" ] || continue
    start="$(sed -n 's/^START TIME: \(.*\) UTC$/\1/p' "$dir/backup_label")"
    echo "$(basename "$dir")  start $start UTC"
    found=1
  done
  if [ "$found" -eq 0 ]; then
    echo "No base backup yet. Postgres takes one after it finishes starting."
  fi
  newest="$(ls -1 "$wal_archive" 2>/dev/null | grep -v '\.tmp$' | sort | tail -n 1 || true)"
  if [ -n "$newest" ]; then
    echo "Newest archived WAL segment: $newest"
  else
    echo "No archived WAL segment yet."
  fi
}

if [ "${1:-}" = "" ] || [ "${1:-}" = "list" ]; then
  list_backups
  echo "Restore with a UTC time: 2026-11-16T01:30:00Z"
  exit 0
fi

case "$1" in
  [0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z) ;;
  *)
    echo "Pass a UTC time like 2026-11-16T01:30:00Z" >&2
    exit 1
    ;;
esac

if [ -f "$pgdata/postmaster.pid" ]; then
  echo "Postgres is still using this data directory. Stop the postgres service and run this again." >&2
  exit 1
fi

target_sql="$(printf '%s' "$1" | sed 's/T/ /; s/Z/+00/')"
target_epoch="$(date -u -d "$(printf '%s' "$1" | sed 's/T/ /; s/Z//')" +%s)"

chosen=""
chosen_epoch=0
for dir in "$base_backups"/base-*; do
  [ -d "$dir" ] || continue
  [ -f "$dir/backup_label" ] || continue
  epoch="$(start_epoch "$dir")" || continue
  if [ "$epoch" -le "$target_epoch" ] && [ "$epoch" -ge "$chosen_epoch" ]; then
    chosen="$dir"
    chosen_epoch=$epoch
  fi
done

if [ -z "$chosen" ]; then
  echo "No base backup starts at or before $1." >&2
  list_backups >&2
  exit 1
fi

stamp="$(date -u +%Y%m%dT%H%M%SZ)"
safety="$base_backups/pre-restore-$stamp"
mkdir "$safety"
# The data directory is a mount point, so move its contents rather than the directory.
find "$pgdata" -mindepth 1 -maxdepth 1 -exec mv {} "$safety"/ \;
cp -a "$chosen"/. "$pgdata"/
chown -R postgres:postgres "$pgdata"

cat >>"$pgdata/postgresql.auto.conf" <<EOF
# otai-desk-pitr-begin
restore_command = 'if [ -f ${wal_archive}/%f ]; then cp ${wal_archive}/%f %p; else exit 1; fi'
recovery_target_time = '${target_sql}'
recovery_target_action = 'promote'
recovery_target_inclusive = true
# otai-desk-pitr-end
EOF
touch "$pgdata/recovery.signal"
chown postgres:postgres "$pgdata/postgresql.auto.conf" "$pgdata/recovery.signal"

echo "Restoring $1 from $(basename "$chosen")."
echo "Previous data directory contents are in $safety."
echo "Start Postgres. It replays the write-ahead log, promotes, and applies erasure-ledger.txt. Then start Desk."
