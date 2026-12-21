"""Checks and packaging for the HISTORIA FT GitHub Actions workflow."""

import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
import wave
import zipfile

PROJECT = Path(__file__).resolve().parents[1]
SDK = PROJECT / "Packages/com.ptc.vuforia.engine-11.4.4.tgz"
SDK_SHA256 = "47a1a1d41a5268e30910ba4ca9f8650cbe6c1cb3abdcb87163355d02359d7bab"
SDK_SIZE = 138293552
LFS_POINTER = (
    "version https://git-lfs.github.com/spec/v1\n"
    f"oid sha256:{SDK_SHA256}\nsize {SDK_SIZE}\n"
).encode("ascii")
CONFIG = PROJECT / "Assets/Resources/VuforiaConfiguration.asset"
PLAYER = PROJECT / "ProjectSettings/ProjectSettings.asset"
PHOTOS = PROJECT / "Assets/Historia/Photos"
MARKERS = tuple(
    PHOTOS / name
    for name in ("aula.png", "dekanat.jpg", "coe-2025.jpg", "letter-u-halaman.jpg")
)
BOOKLET = PROJECT / "Markers/HISTORIA-FT-Marker.pdf"
UAS_BOOKLET = PROJECT / "Markers/HISTORIA-FT-UAS.pdf"
UAS_SCENES = ("PindaiMarker", "Eksplorasi")
KEY_FIELD = r"(?m)^    vuforiaLicenseKey:.*$"


def require(ok, message):
    if not ok:
        raise SystemExit(message)


def read(path):
    return path.read_text(encoding="utf-8-sig")


def digest(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def photo_guids():
    signatures = {".jpg": b"\xff\xd8\xff", ".png": b"\x89PNG\r\n\x1a\n"}
    guids = set()
    for meta in PHOTOS.glob("*.meta"):
        image = meta.with_suffix("")
        if image.suffix not in signatures:
            continue
        require(image.is_file(), f"Foto hilang: {image.name}")
        magic = signatures[image.suffix]
        with image.open("rb") as stream:
            require(
                stream.read(len(magic)) == magic,
                f"Format foto tidak sesuai ekstensi: {image.name}",
            )
        guids.add(read(meta).split("guid: ", 1)[1].splitlines()[0])
    return guids


def check_menu(scene):
    components = {}
    for block in scene.split("--- !u!114 &")[1:]:
        key, _, content = block.partition("\n")
        components[key] = content.split("\n--- !u!", 1)[0]
    for name in ("quiz", "primary", "secondary", "headerAction", "more", "previous", "next"):
        ref = re.search(rf"^  {name}: {{fileID: (\d+)}}", scene, re.MULTILINE)
        require(
            ref and "\n  m_OnClick:" in components.get(ref[1], ""),
            f"Periksa komponen Button untuk {name} di MenuUtama.",
        )


def uas_scene(scene):
    """Keep Aula and Dekanat in the AR lists, preserving all gallery textures."""
    def first_two(match):
        rows = match[1].splitlines(keepends=True)
        require(len(rows) == len(MARKERS), "Jumlah marker sumber tidak sesuai.")
        return "  markers:\n" + "".join(rows[:2])

    result, count = re.subn(r"(?m)^  markers:\n((?:  - .*\n)+)", first_two, scene)
    require(count == 1, "Daftar marker tidak ditemukan.")
    return result.replace("PANDUAN AR    /    1 DARI 4", "PANDUAN AR    /    1 DARI 2")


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
    require(SDK.is_file(), "Paket atau pointer Git LFS Vuforia tidak ada.")
    if SDK.stat().st_size < 1024:
        require(SDK.read_bytes() == LFS_POINTER, "Pointer Git LFS Vuforia tidak sesuai.")
    else:
        verify_sdk()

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
    gallery = read(PROJECT / "Assets/Historia/Scripts/HistoriaPage.cs")
    photo_count = len(re.findall(r"^\s*new Photo\(", gallery, re.MULTILINE))
    textures = photo_guids()
    marker_ids = []
    for marker in MARKERS:
        meta = read(Path(f"{marker}.meta"))
        require(
            marker.is_file() and "isReadable: 1" in meta and "textureCompression: 0" in meta,
            f"Periksa foto, Read/Write, dan kompresi marker {marker.name}.",
        )
        marker_ids.append(meta.split("guid: ", 1)[1].splitlines()[0])
    require(len(set(marker_ids)) == len(MARKERS), "GUID marker harus berbeda.")
    require(BOOKLET.is_file() and UAS_BOOKLET.is_file(), "PDF marker tidak ada.")
    reference = None
    for path, guid in scenes:
        require(
            f"guid: {guid}" in read(PROJECT / (path + ".meta")), f"GUID berbeda: {path}"
        )
        scene = read(PROJECT / path)
        if Path(path).stem == "MenuUtama":
            check_menu(scene)
        if Path(path).stem == "Eksplorasi":
            audio = re.search(r"^  narration:\n((?:  - .*\n)+)", scene, re.MULTILINE)
            require(audio, "Daftar narasi belum terpasang di Eksplorasi.")
            clips = re.findall(r"fileID: 8300000, guid: ([0-9a-f]{32})", audio[1])
            expected_clips = []
            for name in ("Aula", "Dekanat", "CoE", "LetterU"):
                clip = PROJECT / f"Assets/Historia/Audio/{name}.wav"
                expected_clips.append(read(Path(f"{clip}.meta")).split("guid: ", 1)[1].splitlines()[0])
                with wave.open(str(clip), "rb") as wav:
                    require(wav.getnframes() > 0, f"Narasi kosong: {name}")
            require(clips == expected_clips, "Periksa urutan narasi pada scene Eksplorasi.")
        if Path(path).stem in UAS_SCENES:
            markers = re.search(r"^  markers:\n((?:  - .*\n)+)", scene, re.MULTILINE)
            targets = re.findall(r"guid: ([0-9a-f]{32})", markers[1]) if markers else []
            require(targets == marker_ids, f"Periksa urutan marker di {path}.")
            uas_scene(scene)
        require(
            all(f"guid: {p}" in scene for p in prefabs), f"Prefab belum lengkap: {path}"
        )
        photos = re.search(r"^  photos:\n((?:  - .*\n)+)", scene, re.MULTILINE)
        ids = re.findall(r"guid: ([0-9a-f]{32})", photos[1]) if photos else []
        require(
            len(ids) == photo_count > 0 and set(ids) <= textures,
            f"Foto galeri hilang atau jumlahnya berbeda: {path}",
        )
        if reference is None:
            reference = ids
        require(ids == reference, f"Urutan foto berbeda antar-scene: {path}")
    key = re.search(KEY_FIELD, read(CONFIG))
    require(
        key and key.group().split(":", 1)[1].strip() in ("", '""', "''"),
        "Kosongkan App License Key di aset Git. Gunakan VUFORIA_LICENSE_KEY di CI.",
    )
    print(
        f"Unity {version}, {len(scenes)} scene, {len(prefabs)} model, "
        f"{photo_count} tampilan galeri, {len(MARKERS)} marker dan PDF OK."
    )
    if os.getenv("GITHUB_OUTPUT"):
        with open(os.environ["GITHUB_OUTPUT"], "a", encoding="utf-8") as output:
            print(f"unity={version}", file=output)
            print(f"sdk={SDK_SHA256}", file=output)
            print(f"sdk_path={SDK.relative_to(PROJECT).as_posix()}", file=output)


def verify_sdk():
    require(
        SDK.is_file() and SDK.stat().st_size == SDK_SIZE,
        "Paket Vuforia belum lengkap. Jalankan git lfs pull lebih dulu.",
    )
    require(
        digest(SDK) == SDK_SHA256, "SHA-256 tidak cocok dengan Vuforia 11.4.4 proyek."
    )


def prepare():
    require(
        os.getenv("GITHUB_ACTIONS") == "true",
        "prepare hanya untuk checkout sementara Actions.",
    )
    verify_sdk()
    if os.getenv("HISTORIA_UAS") == "true":
        for name in UAS_SCENES:
            path = PROJECT / f"Assets/Scenes/{name}.unity"
            path.write_text(uas_scene(read(path)), encoding="utf-8")
        print("Mode UAS memakai marker Aula dan Dekanat.")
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
    uas = os.getenv("HISTORIA_UAS") == "true"
    photos = MARKERS[:2] if uas else MARKERS
    shutil.copyfile(UAS_BOOKLET if uas else BOOKLET, out / BOOKLET.name)
    with (out / "SHA256SUMS.txt").open("w", encoding="utf-8") as sums:
        for item in (package, *photos):
            shutil.copyfile(item, out / item.name)
            print(f"{digest(item)}  {item.name}", file=sums)
        print(f"{digest(out / BOOKLET.name)}  {BOOKLET.name}", file=sums)
    print(f"{package.name} siap diunduh bersama {BOOKLET.name}.")


if __name__ == "__main__":
    commands = {"check": check, "prepare": prepare, "collect": collect}
    require(
        len(sys.argv) == 2 and sys.argv[1] in commands,
        "Gunakan check, prepare, atau collect.",
    )
    commands[sys.argv[1]]()
