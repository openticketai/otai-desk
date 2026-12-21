#!/bin/sh
# Keep the newest base backup and every base newer than the retention window.
# Delete archived WAL from before the oldest base we still keep.
set -eu

retention_days="${1:?retention days}"
base_backups=/var/lib/postgresql/base-backups
wal_archive=/var/lib/postgresql/wal-archive
now="$(date -u +%s)"
cutoff=$((now - retention_days * 86400))

newest=""
newest_mtime=0
for dir in "$base_backups"/base-*; do
  [ -d "$dir" ] || continue
  [ -f "$dir/backup_label" ] || continue
  mtime="$(stat -c %Y "$dir")"
  if [ "$mtime" -ge "$newest_mtime" ]; then
    newest="$dir"
    newest_mtime=$mtime
  fi
done

[ -n "$newest" ] || exit 0

oldest_keep=$newest_mtime
for dir in "$base_backups"/base-*; do
  [ -d "$dir" ] || continue
  [ -f "$dir/backup_label" ] || continue
  mtime="$(stat -c %Y "$dir")"
  if [ "$dir" = "$newest" ] || [ "$mtime" -ge "$cutoff" ]; then
    if [ "$mtime" -lt "$oldest_keep" ]; then
      oldest_keep=$mtime
    fi
    continue
  fi
  rm -rf "$dir"
done

# An hour of overlap so a WAL segment closed just before the base backup stays.
wal_cutoff=$((oldest_keep - 3600))
for segment in "$wal_archive"/*; do
  [ -f "$segment" ] || continue
  case "$segment" in
    *.tmp) continue ;;
  esac
  mtime="$(stat -c %Y "$segment")"
  if [ "$mtime" -lt "$wal_cutoff" ]; then
    rm -f "$segment"
  fi
done
