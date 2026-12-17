#!/bin/bash
# The Linux side of the local K-BOT trial: the server of this repository on https://127.0.0.1:5443, the LOCAL base only.
# Usage (as root, inside WSL): wsl.sh setup <folder> | serve <folder> | stop
set -eu
here="$(cd "$(dirname "$0")" && pwd)"
repo="$(cd "$here/../.." && pwd)"
base=/root/kbot
web="$base/web"
account="proba@kbot.local"
folder="${2:-run}"

sync_code() {
    # config.py is never taken from the repository: it is the local one of the test copy
    mkdir -p "$web/PYTHON"
    rsync -a --delete --exclude .venv --exclude __pycache__ --exclude '*.log' --exclude config.py "$repo/PYTHON/" "$web/PYTHON/"
    test -f "$base/PYTHON/config.py" || { echo "lipseste $base/PYTHON/config.py (configuratia locala)"; exit 1; }
    if grep -qE '89\.33\.25\.34|avatarsoft' "$base/PYTHON/config.py"; then
        echo "config.py din copia locala trimite la serverul real: oprit"; exit 1
    fi
    cp "$base/PYTHON/config.py" "$web/PYTHON/config.py"
}

stop_server() {
    pkill -f "$web/run_local.py" || true
}

case "${1:-}" in
setup)
    systemctl start mariadb
    stop_server
    sync_code
    cp "$here/run_local.py" "$web/run_local.py"
    if ! test -f "$web/cert.pem"; then
        openssl req -x509 -newkey rsa:2048 -nodes -days 825 -subj /CN=127.0.0.1 -addext subjectAltName=IP:127.0.0.1 \
            -keyout "$web/key.pem" -out "$web/cert.pem" 2>/dev/null
    fi
    # a test account that exists only in the local base; its password is made here and kept beside the copy
    mkdir -p "$here/$folder"
    test -f "$web/password" || openssl rand -hex 6 > "$web/password"
    password="$(cat "$web/password")"
    for host in '%' localhost; do
        mysql -e "CREATE USER IF NOT EXISTS '$account'@'$host' IDENTIFIED BY '$password'; ALTER USER '$account'@'$host' IDENTIFIED BY '$password';"
    done
    mysql -e "INSERT INTO AVACONT_COMUN.Unitati_Utilizatori (UN, DC, Rol) VALUES ('$account', '000_DEMO', 'Contabil') ON DUPLICATE KEY UPDATE Rol = 'Contabil';"
    printf 'Utilizator: %s\nParola:     %s\n' "$account" "$password" > "$here/$folder/cont.txt"
    echo "Serverul local este pregatit; contul de proba este in $folder/cont.txt."
    ;;
serve)
    systemctl start mariadb
    stop_server
    sync_code
    cp "$here/run_local.py" "$web/run_local.py"
    cd "$web/PYTHON"
    exec "$base/venv/bin/python" "$web/run_local.py" "$web/cert.pem" "$web/key.pem" > "$web/server.log" 2>&1
    ;;
stop)
    stop_server
    echo "Serverul local este oprit."
    ;;
*)
    echo "folosire: wsl.sh setup <folder> | serve <folder> | stop"; exit 2
    ;;
esac
