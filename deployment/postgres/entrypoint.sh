#!/bin/sh
# Start Postgres with WAL archiving, and take base backups in the background.
set -eu

wal_archive=/var/lib/postgresql/wal-archive
base_backups=/var/lib/postgresql/base-backups
pgdata=/var/lib/postgresql/data
: "${AI_STUDIO_DESK_BASE_BACKUP_INTERVAL_SECONDS:?Set AI_STUDIO_DESK_BASE_BACKUP_INTERVAL_SECONDS}"
: "${AI_STUDIO_DESK_BACKUP_RETENTION_DAYS:?Set AI_STUDIO_DESK_BACKUP_RETENTION_DAYS}"

/bin/sh /opt/otai-desk-postgres/prepare-volumes.sh

# A leftover recovery target would stop a later crash recovery early.
if [ ! -f "$pgdata/recovery.signal" ] && [ -f "$pgdata/postgresql.auto.conf" ]; then
  sed -i '/^# otai-desk-pitr-begin$/,/^# otai-desk-pitr-end$/d' "$pgdata/postgresql.auto.conf"
fi

(
  set +e
  until pg_isready -q -U otai -d otai_desk; do
    sleep 2
  done
  until [ "$(psql -U otai -d otai_desk -Atqc "SELECT pg_is_in_recovery()")" = "f" ]; do
    sleep 2
  done
  /bin/sh /opt/otai-desk-postgres/apply-erasure.sh || echo "otai-desk erasure ledger was not applied" >&2
  while true; do
    if /bin/sh /opt/otai-desk-postgres/base-backup.sh; then
      sleep "$(/bin/sh /opt/otai-desk-postgres/read-settings.sh interval)"
    else
      echo "otai-desk base backup failed; retrying in 15s" >&2
      sleep 15
    fi
  done
) &

# When Docker set a memory cap, size the cache to that cap. An uncapped demo
# container keeps Postgres defaults instead of taking the whole host.
limit_mb() {
  raw=""
  if [ -r /sys/fs/cgroup/memory.max ]; then
    raw=$(cat /sys/fs/cgroup/memory.max)
  elif [ -r /sys/fs/cgroup/memory/memory.limit_in_bytes ]; then
    raw=$(cat /sys/fs/cgroup/memory/memory.limit_in_bytes)
  fi
  case "$raw" in
    "" | max) return 1 ;;
  esac
  if [ "${#raw}" -gt 13 ]; then
    return 1
  fi
  echo $((raw / 1024 / 1024))
}

tune=""
if mem_mb=$(limit_mb); then
  shared_mb=$((mem_mb / 4))
  if [ "$shared_mb" -lt 64 ]; then
    shared_mb=64
  fi
  cache_mb=$((mem_mb * 3 / 4))
  maint_mb=$((mem_mb / 10))
  if [ "$maint_mb" -gt 2048 ]; then
    maint_mb=2048
  fi
  if [ "$maint_mb" -lt 64 ]; then
    maint_mb=64
  fi
  work_kb=$(((mem_mb - shared_mb) * 1024 / 400))
  if [ "$work_kb" -lt 4096 ]; then
    work_kb=4096
  fi
  if [ "$work_kb" -gt 65536 ]; then
    work_kb=65536
  fi
  echo "otai-desk postgres memory cap ${mem_mb} MB, shared_buffers ${shared_mb} MB" >&2
  tune="-c shared_buffers=${shared_mb}MB -c effective_cache_size=${cache_mb}MB -c maintenance_work_mem=${maint_mb}MB -c work_mem=${work_kb}kB"
fi

# include_if_exists is a file directive, not a server parameter, so -c rejects it.
if [ -f /etc/otai-desk/postgres.conf ] && [ -f "$pgdata/postgresql.conf" ]; then
  if ! grep -q '/etc/otai-desk/postgres.conf' "$pgdata/postgresql.conf"; then
    printf "\ninclude '/etc/otai-desk/postgres.conf'\n" >> "$pgdata/postgresql.conf"
  fi
fi

# shellcheck disable=SC2086
exec docker-entrypoint.sh postgres \
  -c wal_level=replica \
  -c archive_mode=on \
  -c archive_timeout=60 \
  -c "archive_command=cp %p ${wal_archive}/%f.tmp && mv ${wal_archive}/%f.tmp ${wal_archive}/%f" \
  $tune \
  "$@"
