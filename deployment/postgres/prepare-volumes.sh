#!/bin/sh
# Create the WAL archive and base-backup directories before Postgres starts.
set -eu

wal_archive=/var/lib/postgresql/wal-archive
base_backups=/var/lib/postgresql/base-backups

mkdir -p "$wal_archive" "$base_backups"
chown postgres:postgres "$wal_archive" "$base_backups"
