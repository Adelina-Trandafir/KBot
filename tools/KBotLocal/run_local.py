"""The K-BOT server of this repository, for trials on this computer only: https on 127.0.0.1, nothing goes out.

Started by wsl.sh from the copy of PYTHON whose config.py is the LOCAL one. argv: certificate, key.
"""
import socket
import sys

_LOCAL = ("127.0.0.1", "::1", "localhost")


def _refuse_outside(real):
    def connect(self, address):
        if self.family in (socket.AF_INET, socket.AF_INET6) and address[0] not in _LOCAL:
            raise OSError(f"proba locala: iesire refuzata catre {address[0]}:{address[1]}")
        return real(self, address)

    return connect


# mail, ANAF, FTP and any other public address are refused, whatever the settings or the code say
socket.socket.connect = _refuse_outside(socket.socket.connect)
socket.socket.connect_ex = _refuse_outside(socket.socket.connect_ex)

sys.path.insert(0, ".")
import config  # noqa: E402

for name in ("DB_CONFIG", "DB_CONFIG_NEW", "DB_CONFIG_PROVIZIONARE", "READER_DB_CONFIG"):
    settings = getattr(config, name, None)
    if settings and settings.get("host", "127.0.0.1") not in _LOCAL:
        sys.exit(f"{name} nu este local: oprit")

from main import app  # noqa: E402

app.run(host="127.0.0.1", port=5443, ssl_context=(sys.argv[1], sys.argv[2]), threaded=True)
