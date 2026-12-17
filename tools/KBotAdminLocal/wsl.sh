#!/bin/bash
# The Linux side of the local KBotAdmin test: an SSH server that listens ONLY on 127.0.0.1, and the current server code.
# Usage (as root, inside WSL): wsl.sh setup | serve
set -eu
here="$(cd "$(dirname "$0")" && pwd)"
repo="$(cd "$here/../.." && pwd)"
base=/root/kbot
sshd_dir="$base/sshd"

sync_code() {
    # config.py of the local copy is never overwritten: it points at the local database only
    rsync -a --delete --exclude .venv --exclude __pycache__ --exclude '*.log' --exclude config.py "$repo/PYTHON/" "$base/PYTHON/"
    test -f "$base/PYTHON/config.py" || { echo "lipseste $base/PYTHON/config.py (configuratia locala)"; exit 1; }
    if grep -qE '89\.33\.25\.34|avatarsoft' "$base/PYTHON/config.py"; then
        echo "config.py din copia locala trimite la serverul real: oprit"; exit 1
    fi
}

case "${1:-}" in
setup)
    if ! command -v /usr/sbin/sshd >/dev/null; then
        DEBIAN_FRONTEND=noninteractive apt-get install -y -q openssh-server >/dev/null \
            || { apt-get update -q >/dev/null && DEBIAN_FRONTEND=noninteractive apt-get install -y -q openssh-server >/dev/null; }
    fi
    systemctl disable --now ssh.socket ssh.service >/dev/null 2>&1 || true   # only our own sshd, only on demand
    mkdir -p "$sshd_dir" /run/sshd
    test -f "$sshd_dir/host_key" || ssh-keygen -q -t ed25519 -N '' -f "$sshd_dir/host_key"
    test -f "$sshd_dir/client_key" || ssh-keygen -q -t ed25519 -N '' -f "$sshd_dir/client_key"
    cp "$sshd_dir/client_key.pub" "$sshd_dir/authorized_keys"
    cat > "$sshd_dir/sshd_config" <<EOF
ListenAddress 127.0.0.1
Port 22022
HostKey $sshd_dir/host_key
PidFile $sshd_dir/sshd.pid
AuthorizedKeysFile $sshd_dir/authorized_keys
PermitRootLogin prohibit-password
PasswordAuthentication no
KbdInteractiveAuthentication no
UsePAM no
StrictModes yes
Subsystem sftp internal-sftp
EOF
    mkdir -p "$here/run"
    cp "$sshd_dir/client_key" "$here/run/key"
    sync_code
    echo "SSH local pregatit (127.0.0.1:22022)."
    ;;
serve)
    mkdir -p /run/sshd
    sync_code
    systemctl start mariadb
    exec /usr/sbin/sshd -D -e -f "$sshd_dir/sshd_config"
    ;;
*)
    echo "folosire: wsl.sh setup | serve"; exit 2
    ;;
esac
