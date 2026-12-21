#!/bin/sh
# Write memory caps for this machine into .env. One Desk, one Postgres, one Keycloak.
# Adding RAM to the host and starting again gives those services a larger share.
# CPU is not capped: a busy service can use cores the others are not using.
set -eu

backup=0
write=0
mem_mb=""

while [ $# -gt 0 ]; do
  case "$1" in
    --write) write=1 ;;
    --backup) backup=1 ;;
    --mem-mb)
      shift
      mem_mb="${1:?--mem-mb needs a number}"
      ;;
    *)
      echo "Use --write, --backup, or --mem-mb N" >&2
      exit 1
      ;;
  esac
  shift
done

if [ -z "$mem_mb" ]; then
  if [ ! -r /proc/meminfo ]; then
    echo "Cannot read /proc/meminfo. Run this on the Desk server." >&2
    exit 1
  fi
  mem_kb=$(awk '/^MemTotal:/ { print $2 }' /proc/meminfo)
  mem_mb=$((mem_kb / 1024))
fi

if [ "$write" -eq 1 ] && [ ! -f .env ]; then
  echo "Copy env.example to .env and set the passwords first." >&2
  exit 1
fi

if [ "$write" -eq 1 ] && grep -q '^AI_STUDIO_DESK_SIZE=manual$' .env; then
  echo "AI_STUDIO_DESK_SIZE=manual, so the memory caps in .env were left as they are." >&2
  exit 0
fi

unit() {
  mb="$1"
  if [ "$mb" -ge 1024 ] && [ $((mb % 1024)) -eq 0 ]; then
    echo "$((mb / 1024))g"
  else
    echo "${mb}m"
  fi
}

reserve=$((mem_mb * 15 / 100))
if [ "$reserve" -lt 1024 ]; then
  reserve=1024
fi
quarter=$((mem_mb / 4))
if [ "$reserve" -gt "$quarter" ]; then
  reserve=$quarter
fi

if [ "$backup" -eq 1 ]; then
  rest=$((mem_mb - reserve))
  postgres=$((rest * 80 / 100))
  if [ "$postgres" -lt 1024 ]; then
    echo "This host has ${mem_mb} MB. The backup Postgres needs at least 1024 MB after memory for the operating system." >&2
    exit 1
  fi
  desk=0
  keycloak=0
  valkey=0
  ldap=0
  caddy=0
  updater=0
else
  updater=256
  rest=$((mem_mb - reserve - updater))
  postgres=$((rest * 50 / 100))
  desk=$((rest * 27 / 100))
  keycloak=$((rest * 12 / 100))
  valkey=$((rest * 6 / 100))
  ldap=$((rest * 3 / 100))
  caddy=$((rest * 2 / 100))

  floor_of() {
    case "$1" in
      postgres) echo 1024 ;;
      desk) echo 512 ;;
      keycloak) echo 768 ;;
      valkey) echo 128 ;;
      ldap) echo 128 ;;
      caddy) echo 64 ;;
    esac
  }

  for name in keycloak ldap caddy valkey desk postgres; do
    floor=$(floor_of "$name")
    eval "now=\$$name"
    if [ "$now" -lt "$floor" ]; then
      eval "$name=$floor"
    fi
  done

  sum=$((postgres + desk + keycloak + valkey + ldap + caddy))
  extra=0
  if [ "$sum" -gt "$rest" ]; then
    extra=$((sum - rest))
    for name in postgres desk keycloak valkey ldap caddy; do
      floor=$(floor_of "$name")
      eval "now=\$$name"
      room=$((now - floor))
      if [ "$room" -gt 0 ] && [ "$extra" -gt 0 ]; then
        cut=$room
        if [ "$cut" -gt "$extra" ]; then
          cut=$extra
        fi
        eval "$name=$((now - cut))"
        extra=$((extra - cut))
      fi
    done
  fi

  if [ "$extra" -gt 0 ]; then
    need=$((reserve + updater + 1024 + 512 + 768 + 128 + 128 + 64))
    echo "This host has ${mem_mb} MB. Production Desk needs about ${need} MB so Postgres, Desk, and Keycloak each get a usable share." >&2
    exit 1
  fi
fi

postgres_shm=$((postgres / 4 + 64))
postgres_reservation=$((postgres / 2))
desk_reservation=$((desk / 2))
keycloak_reservation=$((keycloak / 2))
valkey_max=$((valkey * 3 / 4))

block="# BEGIN otai-desk-size
AI_STUDIO_DESK_POSTGRES_MEM=$(unit "$postgres")
AI_STUDIO_DESK_POSTGRES_MEM_RESERVATION=$(unit "$postgres_reservation")
AI_STUDIO_DESK_POSTGRES_SHM=$(unit "$postgres_shm")
AI_STUDIO_DESK_DESK_MEM=$(unit "$desk")
AI_STUDIO_DESK_DESK_MEM_RESERVATION=$(unit "$desk_reservation")
AI_STUDIO_DESK_KEYCLOAK_MEM=$(unit "$keycloak")
AI_STUDIO_DESK_KEYCLOAK_MEM_RESERVATION=$(unit "$keycloak_reservation")
AI_STUDIO_DESK_VALKEY_MEM=$(unit "$valkey")
AI_STUDIO_DESK_VALKEY_MAXMEMORY=${valkey_max}mb
AI_STUDIO_DESK_LDAP_MEM=$(unit "$ldap")
AI_STUDIO_DESK_CADDY_MEM=$(unit "$caddy")
AI_STUDIO_DESK_UPDATER_MEM=$(unit "$updater")
# END otai-desk-size"

echo "Host RAM ${mem_mb} MB. Operating system keeps about ${reserve} MB."
echo "$block"

if [ "$write" -eq 1 ]; then
  tmp=$(mktemp)
  awk '
    /^# BEGIN otai-desk-size$/ { skip = 1; next }
    /^# END otai-desk-size$/ { skip = 0; next }
    skip { next }
    { print }
  ' .env >"$tmp"
  {
    cat "$tmp"
    echo ""
    echo "$block"
  } >.env
  rm -f "$tmp"
  echo "Wrote memory caps to .env. Start again after you add RAM to this machine."
fi
