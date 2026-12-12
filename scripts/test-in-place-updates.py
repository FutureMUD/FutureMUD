"""Exercise the packaged update scripts against local ZIPs. Never start a real server."""
import hashlib
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
import io
import os
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
import threading
import unittest
import zipfile

WINDOWS = os.name == "nt"
SCRIPT = "Update-FutureMUD.ps1" if WINDOWS else "update-futuremud.py"
ENGINE = "MudSharp.exe" if WINDOWS else "MudSharp"
BOT = "DiscordBotCore.exe" if WINDOWS else "DiscordBotCore"
FLAGS = subprocess.CREATE_NO_WINDOW if WINDOWS else 0
if WINDOWS:
    # Let Windows PowerShell 5.1 find its own utility module when the parent is pwsh.
    os.environ.pop("PSModulePath", None)


class Release(BaseHTTPRequestHandler):
    def do_GET(self):
        self.server.request_path = self.path
        self.send_response(200)
        self.send_header("X-Checksum-SHA256", self.server.checksum)
        self.end_headers()
        self.wfile.write(self.server.archive)

    def log_message(self, *args):
        pass


class InPlaceUpdateTests(unittest.TestCase):
    def setUp(self):
        directory = tempfile.TemporaryDirectory(prefix="futuremud updater ")
        self.addCleanup(directory.cleanup)
        self.root = Path(directory.name).resolve()
        self.server = ThreadingHTTPServer(("127.0.0.1", 0), Release)
        self.addCleanup(self.server.server_close)
        self.addCleanup(self.server.shutdown)
        threading.Thread(target=self.server.serve_forever, daemon=True).start()
        # Substitute the local server in a disposable script. Production has no URL override.
        source = Path(__file__).with_name(SCRIPT).read_text(encoding="utf-8")
        self.script = self.root / SCRIPT
        self.script.write_text(source.replace("https://futuremud.com",
                               f"http://127.0.0.1:{self.server.server_port}"), encoding="utf-8")

    def release(self, files):
        data = io.BytesIO()
        with zipfile.ZipFile(data, "w") as archive:
            for name, payload in files.items():
                archive.writestr(name, payload)
        self.server.archive = data.getvalue()
        self.server.checksum = hashlib.sha256(self.server.archive).hexdigest()

    def update(self, *, check=False, success=True):
        args = ["powershell.exe", "-NoProfile", "-File"] if WINDOWS else [sys.executable]
        args.append(str(self.script))
        if check:
            args.append("-Check" if WINDOWS else "--check")
        result = subprocess.run(args, capture_output=True, text=True, timeout=45, creationflags=FLAGS)
        self.assertEqual(success, result.returncode == 0, result.stdout + result.stderr)
        return result.stdout + result.stderr

    def test_launcher_and_staged_engine(self):
        (self.root / ENGINE).write_bytes(b"old")
        staged = self.root / "Binaries"
        staged.mkdir()
        (staged / ENGINE).write_bytes(b"stale")
        launcher = self.root / ("Start-MUD.bat" if WINDOWS else "Start-MUD.sh")
        launcher.write_bytes(b"local")
        self.release({ENGINE: b"current", "Readme.txt": b"help", launcher.name: b"wrong",
                      "Binaries/injected": b"wrong", "../unexpected": b"wrong",
                      SCRIPT: self.script.read_bytes() + b"\n# new version\n"})
        self.update(check=True)
        self.assertIn("/downloads/engine/latest/", self.server.request_path)
        self.assertEqual(b"old", (self.root / ENGINE).read_bytes())
        self.assertEqual(b"stale", (staged / ENGINE).read_bytes())
        self.update()
        for target in [self.root, staged]:
            self.assertEqual(b"current", (target / ENGINE).read_bytes())
            self.assertTrue((target / SCRIPT).read_bytes().endswith(b"# new version\n"))
            if not WINDOWS:
                self.assertTrue(os.access(target / ENGINE, os.X_OK))
        self.assertEqual(b"local", launcher.read_bytes())
        self.assertFalse((staged / "injected").exists())
        self.assertIn("up to date", self.update())

    def test_reject_invalid_download_and_wrong_product(self):
        binary = self.root / BOT
        binary.write_bytes(b"old")
        self.release({BOT: b"wrong hash"})
        self.server.checksum = "0" * 64
        self.assertIn("SHA-256", self.update(success=False))
        self.assertEqual(b"old", binary.read_bytes())
        self.release({ENGINE: b"other"})
        self.update(success=False)
        self.assertEqual(b"old", binary.read_bytes())
        self.assertFalse((self.root / ENGINE).exists())

    def test_stopped_bot_stays_stopped_and_preserves_data(self):
        (self.root / BOT).write_bytes(b"old")
        for name in ["settings.json", "accountlinks.data"]:
            (self.root / name).write_bytes(b"private")
        self.release({BOT: b"new", "Assets/Spleen-LICENSE.txt": b"license",
                      "settings.json": b"wrong", "accountlinks.data": b"wrong"})
        self.update()
        self.assertIn("/downloads/discordbot/latest/", self.server.request_path)
        self.assertEqual(b"new", (self.root / BOT).read_bytes())
        self.assertEqual(b"license", (self.root / "Assets/Spleen-LICENSE.txt").read_bytes())
        for name in ["settings.json", "accountlinks.data"]:
            self.assertEqual(b"private", (self.root / name).read_bytes())

    def start_dummy(self, path):
        if WINDOWS:
            subprocess.run(["powershell.exe", "-NoProfile", "-Command",
                            "Add-Type -OutputType ConsoleApplication -OutputAssembly " + path.name +
                            " -TypeDefinition 'class Stub { static void Main() { System.Threading.Thread.Sleep(60000); } }'"],
                           cwd=path.parent, check=True, creationflags=FLAGS)
            process = subprocess.Popen([str(path), "60"], cwd=path.parent, creationflags=FLAGS)
        else:
            # A renamed multi-call /bin/sleep may exit immediately. Block in the
            # shell's read builtin so /proc/PID/exe stays at the installation path.
            shutil.copy("/bin/sh", path)
            process = subprocess.Popen([str(path), "-c", "read -r stop"], cwd=path.parent,
                                       stdin=subprocess.PIPE)
            self.addCleanup(process.stdin.close)

        def stop():
            if process.poll() is None:
                process.terminate()
            process.wait(timeout=10)

        self.addCleanup(stop)
        return process

    def test_running_engine_is_never_stopped(self):
        binary = self.root / ENGINE
        process = self.start_dummy(binary)
        original = binary.read_bytes()
        self.release({ENGINE: b"replacement"})
        self.assertIn("Stop the game", self.update(success=False))
        self.assertIsNone(process.poll())
        self.assertEqual(original, binary.read_bytes())

    def test_bot_restart_targets_only_this_installation(self):
        other = self.root / "second"
        other.mkdir()
        (self.root / "settings.json").write_bytes(b"local")
        unrelated = self.start_dummy(other / BOT)
        target = self.start_dummy(self.root / BOT)
        if WINDOWS:
            subprocess.run(["powershell.exe", "-NoProfile", "-Command",
                            """Add-Type -OutputType ConsoleApplication -OutputAssembly new.exe -TypeDefinition 'class Stub {
                            static void Main() { System.IO.File.WriteAllText("started", "ok"); System.Threading.Thread.Sleep(3000); }
                            }'"""], cwd=self.root, check=True, creationflags=FLAGS)
            update = (self.root / "new.exe").read_bytes()
        else:
            update = b"#!/bin/sh\nprintf ok > started\nsleep 3\n"
        self.release({BOT: update})
        self.update(check=True)
        self.assertIsNone(target.poll())
        self.update()
        self.assertIsNotNone(target.poll())
        self.assertIsNone(unrelated.poll())
        self.assertEqual("ok", (self.root / "started").read_text())
        # Wait until the short-lived replacement has released the executable.
        if WINDOWS:
            import time
            time.sleep(1.5)


if __name__ == "__main__":
    unittest.main(verbosity=2)
