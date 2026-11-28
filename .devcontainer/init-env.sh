#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
# Separate random credentials per workspace; never commit or print them.
if [[ ! -s .env ]]; then
  umask 077
  printf 'ORACLE_PWD=LabA1%s\nLAB_APP_PASSWORD=LabB2%s\n' "$(openssl rand -hex 12)" "$(openssl rand -hex 12)" > .env
fi
chmod 600 .env
