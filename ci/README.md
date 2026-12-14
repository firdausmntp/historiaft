# Build Android HISTORIA FT

Workflow [HISTORIA FT Android](../.github/workflows/historia-android.yml) disiapkan untuk repositori privat dengan folder `historiaft` sebagai root. Folder `.github`, `ci`, `Assets`, `Packages`, dan `ProjectSettings` berada di tingkat yang sama. GitHub Actions akan mendeteksi workflow setelah isi folder ini menjadi root repositori tersendiri.

## Mulai

1. Pastikan `.github/workflows/historia-android.yml`, `.gitignore`, `.gitattributes`, `ci/`, `Assets/` beserta file `.meta`, `Packages/manifest.json`, `Packages/packages-lock.json`, dan `ProjectSettings/` tersedia di branch `main` repositori privat.
2. Buka **Settings → Secrets and variables → Actions** di repositori GitHub. Isi **Repository secrets** sesuai tabel. Lihat [panduan aktivasi GameCI](https://game.ci/docs/github/activation/) dan [panduan GitHub Secrets](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-secrets).
3. Buka **Actions → HISTORIA FT Android → Run workflow**, pilih `main`, lalu pilih `apk` untuk uji di HP.
4. Setelah selesai, unduh file paket pada **Artifacts → HistoriaFT-…** (langsung berformat `.apk` atau `.aab`, tanpa perlu ekstrak ZIP). Instal `HistoriaFT-….apk`. Untuk AR, buka `aula.png` di layar lain atau cetak selebar 18 cm. Gunakan **Tanpa AR** jika kunci Vuforia belum tersedia.

## Konfigurasi

| Repository secret | Kegunaan |
| --- | --- |
| `UNITY_EMAIL`, `UNITY_PASSWORD` | Aktivasi Unity melalui GameCI. Wajib untuk semua build. |
| `UNITY_SERIAL` | Opsional. Nomor seri lisensi Plus/Pro. Untuk Personal biarkan kosong; GameCI mengaktifkan lisensi Personal dari email/password. |
| `VUFORIA_LICENSE_KEY` | App License Key untuk kamera AR. Tanpa kunci, aplikasi menyediakan eksplorasi tanpa kamera. |
| `ANDROID_KEYSTORE_BASE64`, `ANDROID_KEYSTORE_PASS` | Isi keystore dalam Base64 dan kata sandinya. Hanya untuk `apk-signed` dan `aab`. |
| `ANDROID_KEYALIAS_NAME`, `ANDROID_KEYALIAS_PASS` | Alias kunci dan kata sandinya. Hanya untuk `apk-signed` dan `aab`. |

Di tab **Variables**, isi `ANDROID_APPLICATION_ID` dengan ID aplikasi milik proyek sebelum distribusi. Jika kosong, build memakai nilai dari Player Settings yang saat ini masih berupa ID template Unity. Gunakan ID dan keystore yang sama untuk pembaruan. Kunci debug pada runner sementara bisa berbeda antar-build.

`UNITY_LICENSE` (berkas `.ulf`) sengaja tidak dipakai: Unity 6 menolak aktivasi manual `.ulf` untuk lisensi Personal dengan `TimeStamp validation failed`, jadi GameCI memakai email/password (atau serial untuk Plus/Pro).

### Paket Vuforia

Paket `Packages/com.ptc.vuforia.engine-11.4.4.tgz` dari [Vuforia Engine](https://developer.vuforia.com/downloads/sdk) disimpan di Git LFS melalui `.gitattributes`. Salin file sekitar 132 MiB ke folder `Packages`, lalu unggah objek LFS-nya bersama commit:

```powershell
git add Packages/com.ptc.vuforia.engine-11.4.4.tgz
git lfs push --all origin
git push
```

Runner memakai cache Git LFS (`.git/lfs`), `Library/` Unity, dan cache Gradle agar build berikutnya jauh lebih cepat serta tidak mengunduh ulang paket SDK 132 MiB dari LFS pada setiap run.

Sebelum Unity dibuka, runner memeriksa SHA-256 paket dengan nilai di [android.py](android.py). Jika versi SDK berubah, perbarui manifest, lockfile, nama paket, `.gitattributes`, dan checksum bersama-sama. Periksa checksum lokal dari folder proyek dengan `Get-FileHash -Algorithm SHA256 Packages/com.ptc.vuforia.engine-11.4.4.tgz`.

Kosongkan `vuforiaLicenseKey` di `Assets/Resources/VuforiaConfiguration.asset` sebelum commit. Runner mengisi kunci hanya pada salinan build. Kunci aplikasi Vuforia akan menjadi bagian dari aplikasi yang dibagikan. Jangan commit kredensial Unity, keystore, atau file lisensi.

## Kapan workflow berjalan

| Pemicu | Hasil |
| --- | --- |
| Pull request yang mengubah kode, aset, paket, pengaturan Unity, atau workflow | Pemeriksaan statis tanpa memakai secret atau menjalankan Unity. |
| Push perubahan tersebut ke `main` | Pemeriksaan lalu APK uji otomatis saat konfigurasi dasar lengkap. Jika belum lengkap, job build dilewati dengan pemberitahuan. |
| Manual dari `main` | `apk` memakai kunci debug, `apk-signed` menghasilkan APK dengan keystore proyek, dan `aab` menghasilkan Android App Bundle dengan keystore proyek. Konfigurasi tidak lengkap akan menggagalkan permintaan manual. |

[GameCI](https://game.ci/docs/github/builder/) memakai versi editor dari `ProjectSettings/ProjectVersion.txt`, image Android UnityCI, dan pengaturan IL2CPP ARM64 proyek. Nama versi mengikuti Player Settings. Kode versi Android mengikuti nomor run workflow. Menjalankan ulang run yang sama memakai kode yang sama.

Runner memeriksa manifest, library ARM64, dan tanda tangan sebelum mengunggah paket, marker, serta `SHA256SUMS.txt`. Artefak disimpan selama 14 hari. AAB ditujukan untuk distribusi melalui toko aplikasi. Workflow tidak mengunggah ke Play Store atau menerbitkan GitHub Release.

## Pemeriksaan lokal

Jalankan `python ci/android.py check` dari folder `historiaft` dengan Python 3.11 atau lebih baru. Perintah ini memeriksa konfigurasi, urutan scene, prefab, marker, dan checksum SDK jika file lokal tersedia. Proses kompilasi Unity dan verifikasi tanda tangan asli terjadi pada job build.
