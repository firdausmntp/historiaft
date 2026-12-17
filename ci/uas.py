"""Export a two-marker UAS copy without changing the working Unity scenes."""

import shutil
from zipfile import ZIP_DEFLATED, ZIP_STORED, ZipFile

from android import PROJECT, SDK, UAS_BOOKLET, UAS_SCENES, check, read, uas_scene, verify_sdk

OUTPUT = PROJECT / "Pengumpulan"
GROUP = OUTPUT / "Kelompok_4_HISTORIA_FT"
SCENES = {f"Assets/Scenes/{name}.unity" for name in UAS_SCENES}
VIDEO = """HISTORIA FT | Kelompok 4 | Sistem Multimedia | Kelas A
Video penjelasan sistem dan demo AR
Tautan YouTube = BELUM DIISI
"""


def export():
    check()
    verify_sdk()
    GROUP.mkdir(parents=True, exist_ok=True)
    shared = GROUP / "HISTORIA-FT-UAS.zip"
    offline = OUTPUT / "HISTORIA-FT-UAS-Lokal.zip"
    with ZipFile(shared, "w", ZIP_DEFLATED, compresslevel=5) as archive:
        for folder in ["Assets", "ProjectSettings", "Design"]:
            for path in sorted((PROJECT / folder).rglob("*")):
                if not path.is_file() or path.is_symlink():
                    continue
                rel = path.relative_to(PROJECT).as_posix()
                if path.name.startswith(".") or path.suffix.lower() in {
                    ".jks", ".keystore", ".p12", ".key", ".pem", ".tgz", ".ulf", ".alf"
                }:
                    continue
                if rel in SCENES:
                    archive.writestr(rel, uas_scene(read(path)))
                else:
                    archive.write(path, rel)
        for rel in ("Packages/manifest.json", "Packages/packages-lock.json", "PERAN.md"):
            archive.write(PROJECT / rel, rel)
        archive.write(UAS_BOOKLET, "Markers/" + UAS_BOOKLET.name)
        guide = read(PROJECT / "UAS/BACA-DULU.md")
        archive.writestr("README.md", guide)
        heading = "## Sejarah Fakultas Teknik Untirta"
        history = read(PROJECT / "HISTORIA-FT.md")
        archive.writestr("Rujukan.md", heading + history.split(heading, 1)[1])

    # The local copy is kept outside the folder intended for sharing.
    with ZipFile(shared) as src, ZipFile(offline, "w", ZIP_DEFLATED, compresslevel=5) as dst:
        for name in src.namelist():
            data = src.read(name)
            if name == "README.md":
                lines = data.decode("utf-8").splitlines()
                step = next(i for i, line in enumerate(lines) if line.startswith("1. "))
                lines[step] = (
                    "1. Ekstrak ZIP lokal. Paket Vuforia Engine 11.4.4 sudah ada di Packages. "
                    "Gunakan ZIP dalam folder kelompok untuk pengumpulan."
                )
                data = "\n".join(lines) + "\n"
            dst.writestr(name, data)
        dst.write(SDK, "Packages/" + SDK.name, compress_type=ZIP_STORED)

    for path in (UAS_BOOKLET, PROJECT / "PERAN.md"):
        shutil.copyfile(path, GROUP / path.name)
    link = GROUP / "Tautan-YouTube.txt"
    if not link.exists():
        link.write_text(VIDEO, encoding="utf-8")
    print(f"Folder kelompok: {GROUP}")
    print(f"ZIP lokal: {offline}")


if __name__ == "__main__":
    export()
