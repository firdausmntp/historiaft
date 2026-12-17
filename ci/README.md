# Build Android HISTORIA FT

Workflow [HISTORIA FT Android](../.github/workflows/historia-android.yml) disiapkan untuk repositori privat dengan folder `historiaft` sebagai root. Folder `.github`, `ci`, `Assets`, `Packages`, dan `ProjectSettings` berada di tingkat yang sama. GitHub Actions akan mendeteksi workflow setelah isi folder ini menjadi root repositori tersendiri.

## Mulai

1. Pastikan `.github/workflows/historia-android.yml`, `.gitignore`, `.gitattributes`, `ci/`, `Assets/` beserta file `.meta`, `Packages/manifest.json`, `Packages/packages-lock.json`, dan `ProjectSettings/` tersedia di branch `main` repositori privat.
2. Buka **Settings → Secrets and variables → Actions** di repositori GitHub. Isi **Repository secrets** sesuai tabel. Lihat [panduan aktivasi GameCI](https://game.ci/docs/github/activation/) dan [panduan GitHub Secrets](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-secrets).
3. Buka **Actions → HISTORIA FT Android → Run workflow**, pilih `main`, lalu pilih `apk` untuk uji di HP. Centang **Demo UAS** untuk dua marker Aula dan Dekanat. Paket akan memakai awalan `HistoriaFT-UAS` dan PDF di Artifacts berisi dua halaman. Tanpa centang, keempat marker tersedia.
4. Unduh APK atau AAB dan `HISTORIA-FT-Marker.pdf` dari **Artifacts**. Instal APK untuk uji perangkat. Cetak [PDF](../Markers/HISTORIA-FT-Marker.pdf) pada A4 skala 100% atau buka satu halaman di layar lain. Pindai satu foto untuk setiap gedung. Gunakan **Tanpa AR** jika kunci Vuforia belum tersedia.

## Konfigurasi

| Repository secret | Kegunaan |
| --- | --- |
| `UNITY_EMAIL`, `UNITY_PASSWORD` | Aktivasi Unity melalui GameCI. Wajib untuk semua build. |
| `UNITY_SERIAL` | Opsional. Nomor seri lisensi Plus/Pro. Untuk Personal biarkan kosong; GameCI mengaktifkan lisensi Personal dari email/password. |
| `VUFORIA_LICENSE_KEY` | App License Key untuk kamera AR. Tanpa kunci, aplikasi menyediakan eksplorasi tanpa kamera. |
| `ANDROID_KEYSTORE_BASE64`, `ANDROID_KEYSTORE_PASS` | Isi keystore dalam Base64 dan kata sandinya. Hanya untuk `apk-signed` dan `aab`. |
| `ANDROID_KEYALIAS_NAME`, `ANDROID_KEYALIAS_PASS` | Alias kunci dan kata sandinya. Hanya untuk `apk-signed` dan `aab`. |

Di tab **Variables**, isi `ANDROID_APPLICATION_ID` jika perlu mengganti ID bawaan `com.kelompok4.historiaft`. Gunakan ID dan keystore yang sama untuk pembaruan. Kunci debug pada runner sementara bisa berbeda antar-build.

`UNITY_LICENSE` (berkas `.ulf`) sengaja tidak dipakai: Unity 6 menolak aktivasi manual `.ulf` untuk lisensi Personal dengan `TimeStamp validation failed`, jadi GameCI memakai email/password (atau serial untuk Plus/Pro).

### Paket Vuforia

Paket `Packages/com.ptc.vuforia.engine-11.4.4.tgz` dari [Vuforia Engine](https://developer.vuforia.com/downloads/sdk) sudah tersimpan di Git LFS. Setelah clone, jalankan perintah berikut jika Unity hanya menemukan pointer kecil di folder `Packages`.

```powershell
git lfs install --local
git lfs pull --include="Packages/com.ptc.vuforia.engine-11.4.4.tgz"
```

### Cache Android

Buka **Actions → HISTORIA FT Android → Summary → Cache Android** untuk melihat hasil pemulihan. Build pertama dengan kunci baru dapat memerlukan unduhan. [GitHub Actions](https://docs.github.com/en/actions/reference/workflows-and-actions/dependency-caching) dapat membuang cache lama. Build tetap bisa berjalan dari awal.

| Cache | Isi dan kapan diperbarui |
| --- | --- |
| LFS | Kunci mengikuti SHA-256 SDK. Runner mengambil paket dari LFS jika diperlukan dan menyimpan objek terverifikasi sebelum kompilasi Unity. Job pemeriksaan cukup membaca pointer. |
| Unity | Paket, shader, dan hasil kompilasi memakai kunci berdasarkan versi Unity, platform runner, dependensi, kode, shader, serta pengaturan proyek. Saat kode berubah, runner bisa memakai cache sebelumnya dengan dependensi yang sama. Perubahan foto saja memakai kunci lama. |
| Gradle | Wrapper dan modul dependensi dari direktori yang dipasang sebagai `/root/.gradle` di GameCI. Kunci mengikuti versi Unity dan dependensi Android. |

Direktori proyek Gradle yang dihasilkan, keluaran APK/AAB, dan data impor aset Unity di `Library/Artifacts` tidak masuk cache. Dengan demikian Unity mengimpor ulang aset seperti konfigurasi Vuforia yang diisi saat build.

Sebelum Unity dibuka, runner memeriksa SHA-256 paket dengan nilai di [android.py](android.py). Jika versi SDK berubah, perbarui manifest, lockfile, nama paket, `.gitattributes`, dan checksum bersama-sama. Periksa checksum lokal dari folder proyek dengan `Get-FileHash -Algorithm SHA256 Packages/com.ptc.vuforia.engine-11.4.4.tgz`.

Kosongkan `vuforiaLicenseKey` di `Assets/Resources/VuforiaConfiguration.asset` sebelum commit. Runner mengisi kunci hanya pada salinan build. Kunci aplikasi Vuforia akan menjadi bagian dari aplikasi yang dibagikan. Jangan commit kredensial Unity, keystore, atau file lisensi.

## Kapan workflow berjalan

| Pemicu | Hasil |
| --- | --- |
| Pull request yang mengubah kode, aset, paket, pengaturan Unity, atau workflow | Pemeriksaan statis tanpa memakai secret atau menjalankan Unity. |
| Push perubahan tersebut ke `main` | Pemeriksaan lalu APK uji otomatis saat konfigurasi dasar lengkap. Jika belum lengkap, job build dilewati dengan pemberitahuan. |
| Manual dari `main` | `apk` memakai kunci debug, `apk-signed` menghasilkan APK dengan keystore proyek, dan `aab` menghasilkan Android App Bundle dengan keystore proyek. Konfigurasi tidak lengkap akan menggagalkan permintaan manual. |

[GameCI](https://game.ci/docs/github/builder/) memakai versi editor dari `ProjectSettings/ProjectVersion.txt`, image Android UnityCI, dan pengaturan IL2CPP ARM64 proyek. Nama versi mengikuti Player Settings. Kode versi Android mengikuti nomor run workflow. Menjalankan ulang run yang sama memakai kode yang sama.

Runner memeriksa manifest, library ARM64, dan tanda tangan. Langkah `collect` menghitung checksum dan menyalin empat foto marker beserta PDF pada runner. APK atau AAB dan PDF diunggah sebagai dua artefak terpisah selama 14 hari. Workflow tidak menerbitkan rilis atau mengunggah ke Play Store.

## Pemeriksaan lokal

Jalankan `python ci/android.py check` dari folder `historiaft` dengan Python 3.11 atau lebih baru. Pemeriksaan mencakup urutan scene, prefab, pengaturan dan urutan empat marker, keberadaan PDF, format foto, urutan galeri, dan integritas pointer LFS atau SDK lokal. Kompilasi Unity dan verifikasi tanda tangan berlangsung pada job build.
