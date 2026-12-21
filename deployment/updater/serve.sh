#!/bin/sh
set -eu
exec socat TCP-LISTEN:8790,reuseaddr,fork EXEC:/opt/otai-desk-updater/request.sh
