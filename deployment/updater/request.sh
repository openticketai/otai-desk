#!/bin/sh
# One HTTP request on stdin. Status and update stay on the internal network.
set -eu

status_file=/tmp/otai-desk-update-status
if [ ! -f "$status_file" ]; then
  printf 'idle\nWaiting for an update.\n' >"$status_file"
fi

read -r method path _
while IFS= read -r line; do
  line=$(printf '%s' "$line" | tr -d '\r')
  [ -z "$line" ] && break
done

case "$method $path" in
  "GET /status")
    body=$(cat "$status_file")
    ;;
  "POST /update")
    state=$(head -n 1 "$status_file")
    if [ "$state" != "running" ]; then
      printf 'running\nUpdate started.\n' >"$status_file"
      nohup /bin/sh /opt/otai-desk-updater/run-update.sh >/tmp/otai-desk-update.log 2>&1 </dev/null &
    fi
    body=$(cat "$status_file")
    ;;
  *)
    body=$(printf 'unavailable\nUnknown request.\n')
    ;;
esac
printf '%s' "$body" >/tmp/otai-desk-update-body
length=$(wc -c </tmp/otai-desk-update-body | tr -d ' ')
printf 'HTTP/1.1 200 OK\r\nContent-Type: text/plain; charset=utf-8\r\nContent-Length: %s\r\nConnection: close\r\n\r\n' "$length"
cat /tmp/otai-desk-update-body
