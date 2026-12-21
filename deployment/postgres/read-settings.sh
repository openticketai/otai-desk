#!/bin/sh
# Print the backup interval or retention. A saved admin row replaces the install values.
set -eu

kind="${1:?interval or retention}"
interval="${AI_STUDIO_DESK_BASE_BACKUP_INTERVAL_SECONDS:?Set AI_STUDIO_DESK_BASE_BACKUP_INTERVAL_SECONDS}"
retention="${AI_STUDIO_DESK_BACKUP_RETENTION_DAYS:?Set AI_STUDIO_DESK_BACKUP_RETENTION_DAYS}"
row="$(psql -U otai -d otai_desk -Atqc 'SELECT "BackupIntervalSeconds" || '"'"' '"'"' || "RetentionDays" FROM "OperationSettings" LIMIT 1' 2>/dev/null || true)"
if [ -n "$row" ]; then
  interval="${row%% *}"
  retention="${row#* }"
fi
case "$kind" in
  interval) printf '%s\n' "$interval" ;;
  retention) printf '%s\n' "$retention" ;;
  *)
    echo "Use interval or retention" >&2
    exit 1
    ;;
esac
