#!/bin/bash
# Regenerates the replacements of the SQL catalog. Runs inside the local Linux (WSL), against the LOCAL base only:
#   wsl -d Ubuntu-24.04 -u root -- bash <this folder>/run.sh
set -eu
here="$(cd "$(dirname "$0")" && pwd)"
repo="$(cd "$here/../.." && pwd)"
rsync -a --delete --exclude .venv --exclude __pycache__ --exclude '*.log' --exclude config.py "$repo/PYTHON/" /root/kbot/PYTHON/
if grep -qE '89\.33\.25\.34|avatarsoft' /root/kbot/PYTHON/config.py; then echo "config.py trimite la serverul real: oprit"; exit 1; fi
cd "$here"
/root/kbot/venv/bin/python -B generate.py "$repo" /root/kbot/PYTHON
