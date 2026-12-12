#!/usr/bin/env python3
"""Update one Linux FutureMUD installation. Run as the installation owner."""
import argparse
import hashlib
import os
from pathlib import Path
import platform
import shutil
import signal
import subprocess
import sys
import tempfile
import time
import urllib.request
import zipfile

BINARIES = {"engine": "MudSharp", "discordbot": "DiscordBotCore"}


def runtime(product):
    arch = platform.machine().lower()
    if sys.platform == "linux":
        if arch in ("x86_64", "amd64"):
            return "linux-x64"
        if arch in ("aarch64", "arm64") and product == "engine":
            return "linux-arm64"
    raise ValueError(f"No {product} release for {sys.platform} {arch}.")


def digest(path):
    checksum = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            checksum.update(block)
    return checksum.hexdigest()


def download(product, path):
    url = f"https://futuremud.com/downloads/{product}/latest/{runtime(product)}"
    request = urllib.request.Request(url, headers={"User-Agent": "FutureMUD-Updater/1.0"})
    with urllib.request.urlopen(request, timeout=120) as response:
        expected = response.headers.get("X-Checksum-SHA256", "").lower()
        with path.open("xb") as output:
            shutil.copyfileobj(response, output)
    if digest(path) != expected:
        raise ValueError("Missing or incorrect release SHA-256. No files were installed.")


def stage(root, product, archive, work):
    exe = BINARIES[product]
    targets = [root]
    # Start-MUD reapplies this directory on every launch if it contains MudSharp.
    if product == "engine" and (root / "Binaries" / exe).is_file():
        targets.append(root / "Binaries")

    extra = "Readme.txt" if product == "engine" else "Assets/Spleen-LICENSE.txt"
    changes = []
    with zipfile.ZipFile(archive) as package:
        # Extract only known release files to paths chosen here, never ZIP-supplied paths.
        for name in (extra, "update-futuremud.py", exe):
            entries = [item for item in package.infolist() if item.filename == name]
            if not entries and name != exe:
                continue
            if len(entries) != 1 or not entries[0].file_size:
                raise ValueError(f"Missing, empty or duplicate release file: {name}")
            source = work / Path(name).name
            with package.open(entries[0]) as payload, source.open("xb") as output:
                shutil.copyfileobj(payload, output)
            checksum = digest(source)
            for target in targets:
                path = target / name
                if any(p.is_symlink() for p in (target, path.parent, path)):
                    raise ValueError(f"Refusing to update a linked path: {path}")
                if path.exists() and not path.is_file():
                    raise ValueError(f"Expected a regular file at {path}.")
                if path.exists() and digest(path) == checksum and (name != exe or os.access(path, os.X_OK)):
                    continue
                new = work / f"new-{len(changes)}"
                shutil.copyfile(source, new)
                new.chmod(0o755 if name == exe or name.endswith(".py") else 0o644)
                changes.append((new, path))
    return changes


def matches(pid, binary):
    try:
        return os.readlink(f"/proc/{pid}/exe") == str(binary)
    except (FileNotFoundError, ProcessLookupError, PermissionError):
        return False


def stop_bot_if_running(binary):
    running = [int(p.name) for p in Path("/proc").iterdir() if p.name.isdigit() and matches(p.name, binary)]
    if not running:
        return False
    if binary.name == "MudSharp":
        raise RuntimeError("Stop the game cleanly and exit its launcher before updating.")
    if len(running) != 1:
        raise RuntimeError("Multiple bots use this installation. Stop them manually first.")
    pid = running[0]
    if not (binary.parent / "settings.json").is_file() or os.readlink(f"/proc/{pid}/cwd") != str(binary.parent):
        raise RuntimeError("Stop the bot and restart it from its normal working directory.")
    if not matches(pid, binary):
        raise RuntimeError("Bot process changed during update. Retry after it stops.")
    os.kill(pid, signal.SIGTERM)
    for _ in range(150):
        if not matches(pid, binary):
            return True
        time.sleep(0.1)
    raise RuntimeError("The Discord bot did not stop.")


def start_bot(binary):
    bot = subprocess.Popen([str(binary)], cwd=binary.parent, start_new_session=True,
                           stdin=subprocess.DEVNULL, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    try:
        bot.wait(timeout=2)
    except subprocess.TimeoutExpired:
        return
    raise RuntimeError("Discord bot exited during startup. Check the bot logs.")


def install(binary, changes, work):
    installed = []
    restart = stop_bot_if_running(binary)
    try:
        for new, path in changes:
            path.parent.mkdir(exist_ok=True)
            backup = None
            if path.exists():
                backup = work / f"old-{len(installed)}"
                os.link(path, backup)
            os.replace(new, path)
            installed.append((path, backup))
        if restart:
            start_bot(binary)
    except BaseException:
        for path, backup in reversed(installed):
            if backup:
                os.replace(backup, path)
            else:
                path.unlink()
        if restart:
            start_bot(binary)
        raise
    for _, backup in installed:
        if backup:
            backup.unlink()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--install-root", type=Path, default=Path(__file__).resolve().parent)
    parser.add_argument("--product", choices=BINARIES)
    parser.add_argument("--check", action="store_true", help="Verify and preview without stopping or installing")
    args = parser.parse_args()
    root = args.install_root.resolve()
    product = args.product
    if not product:
        found = [key for key, exe in BINARIES.items() if (root / exe).is_file()]
        if len(found) != 1:
            parser.error("Specify --product engine or discordbot and the correct --install-root.")
        product = found[0]
    binary = root / BINARIES[product]
    if not binary.is_file():
        parser.error(f"Missing {binary}. This updater requires an existing installation.")

    work = Path(tempfile.mkdtemp(prefix=".futuremud-update-", dir=root))
    try:
        archive = work / "release.zip"
        download(product, archive)
        changes = stage(root, product, archive, work)
        if not changes:
            print(f"{product} is up to date.")
            return
        for _, path in changes:
            print(f"Update {path}")
        if args.check:
            print("Check only. Nothing installed.")
            return
        install(binary, changes, work)
        print(f"Updated {product} in {root}.")
    finally:
        if any(work.glob("old-*")):
            print(f"Previous files retained in {work}.", file=sys.stderr)
        else:
            shutil.rmtree(work)


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError, RuntimeError, zipfile.BadZipFile) as error:
        sys.exit(str(error))
