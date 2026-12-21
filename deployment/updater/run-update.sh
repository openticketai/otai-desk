#!/bin/sh
set -eu

status_file=/tmp/otai-desk-update-status
dir="${AI_STUDIO_DESK_STACK_DIR:-}"
if [ -z "$dir" ] || [ ! -f "$dir/deployment/update.sh" ]; then
  printf 'failed\nSet AI_STUDIO_DESK_STACK_DIR to the host path of otai-desk and mount that path at the same place in the updater.\n' >"$status_file"
  exit 1
fi
if /bin/sh "$dir/deployment/update.sh"; then
  printf 'finished\nUpdate finished.\n' >"$status_file"
else
  printf 'failed\nThe update did not finish. People stay on the Desk that was already healthy.\n' >"$status_file"
  exit 1
fi
