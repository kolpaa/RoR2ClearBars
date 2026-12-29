"""Build a reproducible plugin ZIP and SHA-256 checksum using only Python."""
import argparse
import hashlib
from pathlib import Path
import re
import zipfile

ROOT = Path(__file__).resolve().parents[1]
DIST = ROOT / "dist"
PLUGIN = "RoR2ClearBars"


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("tag", nargs="?", help="Check the Git tag against VERSION")
    tag = parser.parse_args().tag
    version = (ROOT / "VERSION").read_text(encoding="ascii").strip()
    match = re.fullmatch(r"([0-9]+\.[0-9]+\.[0-9]+)-beta\.[0-9]+", version)
    if not match:
        raise SystemExit("Expected a beta version such as 1.0.0-beta.1")
    if tag is not None and tag != "v" + version:
        raise SystemExit("Tag does not match VERSION")

    entry = f"{PLUGIN}/{PLUGIN}.dll"
    binary = (DIST / entry).read_bytes()
    if not (binary.startswith(b"MZ") and b"BepInPlugin" in binary
            and f"{PLUGIN}.dll".encode("ascii") in binary):
        raise SystemExit(f"Unexpected plugin binary at {entry}")
    # BepInPlugin stores the version as its final string, followed by zero named arguments.
    core = match.group(1).encode("ascii")
    if len(core) >= 128 or bytes([len(core)]) + core + b"\0\0" not in binary:
        raise SystemExit("Plugin version does not match VERSION. Rebuild before packaging.")

    files = {entry: binary}
    for name in ("LICENSE", "README.md", "README.ru.md"):
        files[name] = (ROOT / name).read_bytes()
    archive = DIST / f"{PLUGIN}-{version}.zip"
    with zipfile.ZipFile(archive, "w") as out:
        for name, data in sorted(files.items()):
            # Stable timestamps, Unix modes and uncompressed bytes across platforms.
            info = zipfile.ZipInfo(name, date_time=(2026, 1, 1, 0, 0, 0))
            info.create_system = 3
            info.external_attr = 0o100644 << 16
            out.writestr(info, data)
    with zipfile.ZipFile(archive) as check:
        if check.namelist() != sorted(files) or any(
            check.read(name) != data for name, data in files.items()
        ):
            raise SystemExit("Archive verification failed")
    digest = hashlib.sha256(archive.read_bytes()).hexdigest()
    checksum = f"{digest}  {archive.name}"
    (DIST / "SHA256SUMS.txt").write_bytes((checksum + "\n").encode("ascii"))
    print(checksum)


if __name__ == "__main__":
    main()
