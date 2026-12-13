"""Checks and packaging for the HISTORIA FT GitHub Actions workflow."""

import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
import zipfile

PROJECT = Path(__file__).resolve().parents[1]
SDK = PROJECT / "Packages/com.ptc.vuforia.engine-11.4.4.tgz"
SDK_SHA256 = "47a1a1d41a5268e30910ba4ca9f8650cbe6c1cb3abdcb87163355d02359d7bab"
LFS_POINTER = b"version https://git-lfs.github.com/spec/"
CONFIG = PROJECT / "Assets/Resources/VuforiaConfiguration.asset"
PLAYER = PROJECT / "ProjectSettings/ProjectSettings.asset"
MARKER = PROJECT / "Assets/Historia/Photos/aula.png"
KEY_FIELD = r"(?m)^    vuforiaLicenseKey:.*$"


def require(ok, message):
    if not ok:
        raise SystemExit(message)


def read(path):
    return path.read_text(encoding="utf-8-sig")


def digest(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def check():
    version = (
        read(PROJECT / "ProjectSettings/ProjectVersion.txt").splitlines()[0].split()[-1]
    )
    require(re.fullmatch(r"\d+\.\d+\.\d+f\d+", version), "Versi Unity tidak valid.")
    for file in ("manifest.json", "packages-lock.json"):
        dependency = json.loads(read(SDK.parent / file))["dependencies"][
            "com.ptc.vuforia.engine"
        ]
        if isinstance(dependency, dict):
            dependency = dependency["version"]
        require(dependency == "file:" + SDK.name, f"Periksa paket Vuforia di {file}.")
    if SDK.exists():
        with SDK.open("rb") as stream:
            pointer = stream.readline().startswith(LFS_POINTER)
        if pointer:
            require(
                f"oid sha256:{SDK_SHA256}" in read(SDK),
                "OID Git LFS Vuforia tidak sesuai.",
            )
        else:
            require(
                digest(SDK) == SDK_SHA256, "Checksum SDK Vuforia lokal tidak sesuai."
            )

    settings = read(PROJECT / "ProjectSettings/EditorBuildSettings.asset")
    scenes = re.findall(
        r"- enabled: 1\n    path: (.+)\n    guid: ([0-9a-f]+)", settings
    )
    expected = ["MenuUtama", "TurSejarah", "PindaiMarker", "Eksplorasi"]
    require(
        [path for path, _ in scenes]
        == [f"Assets/Scenes/{name}.unity" for name in expected],
        "Periksa urutan empat scene HISTORIA FT di Build Settings.",
    )
    prefabs = []
    for name in ("Aula", "Dekanat", "CoE", "Letter U"):
        asset = PROJECT / f"Assets/Historia/Models/{name}.prefab"
        require(asset.is_file(), f"Prefab tidak ada: {name}")
        prefabs.append(
            read(Path(f"{asset}.meta")).split("guid: ", 1)[1].splitlines()[0]
        )
    for path, guid in scenes:
        require(
            f"guid: {guid}" in read(PROJECT / (path + ".meta")), f"GUID berbeda: {path}"
        )
        scene = read(PROJECT / path)
        require(
            all(f"guid: {p}" in scene for p in prefabs), f"Prefab belum lengkap: {path}"
        )
    require(
        MARKER.is_file() and "isReadable: 1" in read(Path(f"{MARKER}.meta")),
        "Foto marker aula harus tersedia dan Read/Write aktif.",
    )
    key = re.search(KEY_FIELD, read(CONFIG))
    require(
        key and key.group().split(":", 1)[1].strip() in ("", '""', "''"),
        "Kosongkan App License Key di aset Git. Gunakan VUFORIA_LICENSE_KEY di CI.",
    )
    print(
        f"Unity {version}, {len(scenes)} scene, {len(prefabs)} model, marker aula OK."
    )
    if os.getenv("GITHUB_OUTPUT"):
        with open(os.environ["GITHUB_OUTPUT"], "a", encoding="utf-8") as output:
            print(f"unity={version}", file=output)


def restore_sdk():
    require(SDK.exists(), "Paket Vuforia tidak ada. Jalankan git lfs pull lebih dulu.")
    require(
        digest(SDK) == SDK_SHA256, "SHA-256 tidak cocok dengan Vuforia 11.4.4 proyek."
    )


def prepare():
    require(
        os.getenv("GITHUB_ACTIONS") == "true",
        "prepare hanya untuk checkout sementara Actions.",
    )
    restore_sdk()
    app_id = os.environ.get("ANDROID_APPLICATION_ID", "").strip()
    if app_id:
        require(
            re.fullmatch(r"[A-Za-z]\w*(?:\.[A-Za-z]\w*)+", app_id, re.ASCII),
            "ANDROID_APPLICATION_ID tidak valid.",
        )
        text, count = re.subn(
            r"(?m)^(  applicationIdentifier:\n    Android: ).+$",
            lambda m: m[1] + app_id,
            read(PLAYER),
        )
        require(count == 1, "Application ID Android tidak ditemukan.")
        PLAYER.write_text(text, encoding="utf-8")
    elif "com.UnityTechnologies.com.unity.template.urpblank" in read(PLAYER):
        print(
            "::warning::Application ID masih bawaan Unity. Tetapkan ANDROID_APPLICATION_ID sebelum distribusi."
        )

    key = os.environ.get("VUFORIA_LICENSE_KEY", "").strip()
    if key:
        text, count = re.subn(
            KEY_FIELD,
            lambda _: "    vuforiaLicenseKey: " + json.dumps(key),
            read(CONFIG),
        )
        require(count == 1, "Kolom Vuforia License Key tidak ditemukan.")
        CONFIG.write_text(text, encoding="utf-8")
    else:
        print("::warning::Tanpa VUFORIA_LICENSE_KEY, gunakan mode Tanpa AR.")


def collect():
    bundle = os.environ["PACKAGE"] == "aab"
    extension = ".aab" if bundle else ".apk"
    candidates = list((PROJECT / "build").rglob("HistoriaFT" + extension))
    require(len(candidates) == 1, f"Harus ada satu hasil build HistoriaFT{extension}.")
    package = candidates[0]
    with zipfile.ZipFile(package) as archive:
        files = archive.namelist()
        manifest = (
            "base/manifest/AndroidManifest.xml" if bundle else "AndroidManifest.xml"
        )
        lib = ("base/" if bundle else "") + "lib/arm64-v8a/libil2cpp.so"
        require(
            manifest in files and lib in files,
            "Paket tidak berisi manifest dan library IL2CPP ARM64.",
        )
        if bundle:
            require(
                any(re.fullmatch(r"META-INF/[^/]+\.(RSA|EC|DSA)", f) for f in files),
                "AAB belum ditandatangani.",
            )
    if bundle:
        subprocess.run(["jarsigner", "-verify", str(package)], check=True)
    else:
        tools = Path(os.environ["ANDROID_HOME"]) / "build-tools"
        signers = sorted(
            p
            for p in tools.glob("*/apksigner")
            if re.fullmatch(r"\d+\.\d+\.\d+", p.parent.name)
        )
        require(signers, "apksigner tidak ditemukan di Android SDK runner.")
        subprocess.run([str(signers[-1]), "verify", str(package)], check=True)

    out = PROJECT / "dist-historia"
    out.mkdir()
    shutil.copyfile(package, out / package.name)
    shutil.copyfile(MARKER, out / MARKER.name)
    with (out / "SHA256SUMS.txt").open("w", encoding="utf-8") as sums:
        for item in (package, MARKER):
            print(f"{digest(item)}  {item.name}", file=sums)
    print(f"{package.name} siap diunduh bersama {MARKER.name}.")


if __name__ == "__main__":
    commands = {"check": check, "prepare": prepare, "collect": collect}
    require(
        len(sys.argv) == 2 and sys.argv[1] in commands,
        "Gunakan check, prepare, atau collect.",
    )
    commands[sys.argv[1]]()
