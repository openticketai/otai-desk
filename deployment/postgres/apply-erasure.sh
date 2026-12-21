#!/bin/sh
# Re-apply person erasures after a restore. The ledger stores ids only.
# A base backup is a binary copy, so the person is blanked here, not inside the backup files.
set -eu

base_backups=/var/lib/postgresql/base-backups
ledger="$base_backups/erasure-ledger.txt"
[ -f "$ledger" ] || exit 0

while IFS= read -r id || [ -n "$id" ]; do
  case "$id" in
    *[!0-9a-fA-F-]*) continue ;;
  esac
  [ "${#id}" -eq 36 ] || continue
  email="archived+$(printf '%s' "$id" | tr -d '-')@invalid.example"
  psql -U otai -d otai_desk -v ON_ERROR_STOP=1 <<SQL
UPDATE "Users"
SET "Email" = '${email}',
    "DisplayName" = 'Archived',
    "PasswordHash" = 'erased',
    "OidcSubject" = NULL,
    "IsActive" = false
WHERE "Id" = '${id}';
UPDATE "Articles"
SET "Body" = '',
    "Subject" = 'Removed',
    "FromAddress" = '${email}',
    "ToAddress" = 'removed@invalid.example'
WHERE "AuthorUserId" = '${id}'
   OR "TicketId" IN (SELECT "Id" FROM "Tickets" WHERE "RequesterId" = '${id}');
UPDATE "Tickets"
SET "Title" = 'Removed'
WHERE "RequesterId" = '${id}';
UPDATE "TicketAttributeValues"
SET "Value" = ''
WHERE "TicketId" IN (SELECT "Id" FROM "Tickets" WHERE "RequesterId" = '${id}');
DELETE FROM "AiChats" WHERE "UserId" = '${id}';
SQL
done < "$ledger"

echo "otai-desk erasure ledger applied"
