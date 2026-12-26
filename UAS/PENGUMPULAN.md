# Pengumpulan UAS HISTORIA FT

**Kelompok 4 · Kelas A · Sistem Multimedia**

Tenggat Senin, 28 Desember 2026 pukul 23.59 WIB. Satu folder Drive untuk seluruh kelompok. Kelima anggota wajib mengirim URL folder yang sama secara individual.

## Pembagian kerja

Sirrul menyiapkan build dan penjelasan sistem. Firdaus membawa aset dan dua marker, serta ikut membantu pengembangan di Unity. Lano memeriksa antarmuka dan interaksi. Zidan merekam demo, menyunting video serta mengunggahnya ke YouTube. Adim mencatat hasil uji, menyusun bagan dan jurnal, mengisi dokumen tautan serta memeriksa folder Drive. Gunakan [slide](HISTORIA-FT.pptx) dan [pegangan pembicara](Catatan.pdf).

## Sebelum merekam

- [ ] Konfirmasi ide unik dengan kelas dan peran nyata dengan kelima anggota di [PERAN.md](../PERAN.md).
- [ ] Pilih ZIP demo UAS atau jalankan workflow dengan opsi **Demo UAS**. Proyek pengembangan utama memakai empat marker.
- [ ] Cetak [dua marker](../Markers/HISTORIA-FT-UAS.pdf) di A4 ukuran asli, atau tampilkan satu per satu di layar lain.
- [ ] Uji AR melalui Android atau webcam Editor. Rekam hasil aktual pada tabel di bawah.
- [ ] Ikuti [naskah video](VIDEO.md). Rekam perkenalan dan tugas setiap anggota, konsep, alur sistem, kode utama, aset siap pakai, dan demo kamera langsung.

| Skenario | Hasil yang dicari | Hasil aktual dan catatan |
| --- | --- | --- |
| Pindai Aula di meja lalu di layar tegak | Saat pertama kali terdeteksi, bagian depan Aula dan tugu terlihat. | Belum diuji |
| Pilih Atas lalu Depan | Atap terlihat, lalu fasad kembali pada skala 100%. | Belum diuji |
| Pilih Kiri, Kanan dan Belakang | Ketiga sisi berbeda. Pusat miniatur tetap mengikuti foto. | Belum diuji |
| Seret vertikal dan horizontal di mode putar | Kemiringan dan arah dapat diubah, termasuk saat layar penuh. | Belum diuji |
| Putar dan perbesar | Model berputar dan skala berubah mengikuti kontrol. | Belum diuji |
| Ketuk B di Dekanat dan pilih Lihat foto | Foto tampak depan terbuka. Usap ke samping untuk melihat detail fasad. | Belum diuji |
| Seret mulai dari penanda, lalu buka layar penuh | Model berputar tanpa membuka cerita. Penanda hilang di layar penuh. | Belum diuji |
| Singkirkan foto | Model hilang dan panduan pindai muncul. | Belum diuji |
| Pindai Dekanat | Model, dokumentasi dan sejarah beralih ke Dekanat. | Belum diuji |
| Tutup dan buka ulang pemindai | Kamera dapat dipakai kembali. | Belum diuji |
| Pindai Aula dan tahan kamera | Pelataran, gedung, atap, dan taman muncul bertahap. Narasi terdengar setelah animasi. | Belum diuji |
| Hilangkan dan hadirkan kembali marker yang sama | Stempel tetap satu. Narasi dan animasi tidak mulai dari awal. | Belum diuji |
| Jeda, lanjutkan, lalu ganti gedung | Suara bisa dijeda di layar penuh. Narasi lama berhenti saat gedung berganti. | Belum diuji |
| Pindai kedua gedung dan buka kembali aplikasi | Paspor UAS menampilkan dua centang. Tanpa AR saja tidak menambah stempel. | Belum diuji |
| Matikan narasi otomatis dan pindai lagi | Suara hanya terdengar setelah mengetuk Putar narasi. | Belum diuji |

> **Catatan status (26 Des 2026):** Tim melaporkan pengujian sudah dilakukan di perangkat **Android**. Rincian tiap skenario di atas, model/versi Android, jarak, kondisi cahaya, jumlah percobaan, dan waktu deteksi belum diisi di tabel ini.

Adim mencatat tanggal, perangkat, versi Android atau Editor, jarak, kondisi cahaya serta jumlah percobaan dan keberhasilan untuk setiap marker. Hasil simulasi kendali di Unity dicatat terpisah.

## Menyiapkan folder bersama

Jalankan `python ci/uas.py` dari root proyek untuk menyusun folder lokal di `Pengumpulan/Kelompok_4_HISTORIA_FT`. ZIP memuat sumber Unity, dua target, sumber model KayKit beserta lisensi dan petunjuk pemulihan dependensi. SDK Vuforia, kunci lisensi, riwayat Git dan direktori cache lokal dikecualikan. Ekspor ulang setelah ada perubahan pada scene atau kode.

- [ ] Tinjau `PERAN.md` sebelum ekspor terakhir.
- [ ] Setelah video berdurasi 3–10 menit diunggah dengan status Unlisted atau Public, isi `Tautan-YouTube.txt` di folder pengumpulan. Jangan kumpulkan dokumen kosong.
- [ ] Tambahkan APK jika dibuat. Demo webcam Editor juga diperbolehkan.
- [ ] Buat satu folder Google Drive **Kelompok_4_HISTORIA_FT** dan unggah ZIP, PDF marker, dokumen peran, tautan YouTube, serta APK jika ada.
- [ ] Atur akses umum ke **Anyone with the link → Viewer**. Periksa tautan Drive dan video dari jendela privat. Pastikan file ZIP dapat diunduh.
- [ ] Bagikan tautan folder yang sama kepada seluruh anggota. Setiap orang mengirim sendiri melalui form atau media yang ditentukan dosen.

## Bukti pengiriman individu

| Anggota | Waktu kirim WIB | Bukti tersimpan |
| --- | --- | --- |
| Emejleano Rusmin Nggepo | — | Belum |
| Muhammad Zidan Heiqmatyar | — | Belum |
| Sirrul Fatih Ahdiat | — | Belum |
| Firdaus Satrio Utomo | — | Belum |
| Adim Agus Sugianto | — | Belum |
