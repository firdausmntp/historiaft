# Naskah video HISTORIA FT

**Target durasi 5 menit 40 detik · Kelompok 4 · Sistem Multimedia A**

Sesuaikan pembicara dengan [pembagian peran](../PERAN.md) yang disepakati. Bagian dalam tanda kutip adalah contoh narasi. Gunakan satu perangkat Android atau webcam Unity Editor yang sudah diuji. Rekam layar dan suara tanpa memperlihatkan kunci Vuforia, akun, atau kredensial.

**Untuk presentasi kelas**, gunakan [catatan pembicara dan empat visual gedung](PRESENTASI.md) beserta [empat foto penanda](../Markers/HISTORIA-FT-Marker.pdf). Untuk video UAS di bawah, gunakan [dua foto penanda](../Markers/HISTORIA-FT-UAS.pdf) dan paket UAS. Jika memakai APK lengkap, tunjukkan dua dari empat target untuk demonstrasi dan sebutkan jumlah sebenarnya.

## 00.00–00.45 · Tim dan tugas

Tampilkan judul, nama, NIM, dan peran. Setiap anggota memperkenalkan diri lalu menjelaskan satu kontribusi pribadi. Gunakan pekerjaan yang benar-benar dilakukan.

- Emejleano Rusmin Nggepo — koordinasi dan integrasi scene Unity.
- Muhammad Zidan Heiqmatyar — izin kamera dan Image Target Vuforia.
- Sirrul Fatih Ahdiat — prefab, aset KayKit, dan kontrol 3D.
- Firdaus Satrio Utomo — antarmuka, dokumentasi foto, dan rujukan sejarah.
- Adim Agus Sugianto — pengujian, rekaman, dan dokumentasi.

## 00.45–01.20 · Konsep

Tampilkan menu, satu halaman tur, lalu dua foto cetak.

> Apa hubungan aula dengan buku sejarah Fakultas Teknik? Di mana kegiatan administrasi fakultas berlangsung? Kami membuat HISTORIA FT agar pengguna bisa menghubungkan peristiwa dengan gedungnya. Saat kamera mengenali foto, miniatur muncul di atas gambar. Kita bisa melihat bentuknya dari berbagai sudut dan membuka arsip tentang lokasi tersebut.

## 01.20–02.00 · Alur dan arsitektur

Buka Build Settings dan perlihatkan empat scene. Tunjuk **Eksplorasi** sebagai satu-satunya scene tempat demo AR berlangsung.

```text
MenuUtama ──→ PindaiMarker ──→ Eksplorasi
   └────────→ TurSejarah ────→ PindaiMarker

Kamera → Vuforia → HistoriaScan → HistoriaPage → CampusView
                      │                └──────→ Foto dan Sejarah
                      └──── status pelacakan ─→ posisi miniatur
```

> Menu utama memberi pilihan untuk mengikuti tur atau langsung memindai. Di panduan, kita bisa melihat contoh marker. Saat Buka Kamera dipilih, HistoriaPage membuka scene Eksplorasi. Pemindai mengurus Vuforia, sedangkan CampusView mengatur model dan gerakan pengguna. Mode tanpa kamera bisa dipakai untuk mempelajari empat bangunan.

## 02.00–03.15 · Logika utama dan aset

Perbesar kode di editor teks. Tunjukkan satu fungsi setiap kali agar terbaca.

1. **HistoriaScan.cs → Begin dan Register.** “Setelah ada izin kamera dan Vuforia siap, Register membaca setiap tekstur pada daftar markers. CreateImageTarget menerima foto, lebar cetak dalam meter dan nama unik. Untuk demo ini, indeks nol adalah Aula selebar 18 cm dan indeks satu adalah Dekanat selebar 11,25 cm.”
2. **HistoriaScan.cs → RefreshTarget.** “Objek yang masih terlacak tetap aktif. Saat foto lain dikenali, indeks baru dikirim ke MarkerFound. Ketika tidak ada target terlacak, model disembunyikan sampai foto ditemukan lagi.”
3. **HistoriaPage.cs → MarkerFound dan UpdateVisit.** “Indeks marker memilih model, foto, dan suara. Setelah pelacakan stabil, paspor menyimpan satu stempel di perangkat. Narasi diputar setelah animasi selesai.”
4. **CampusView.cs → OnDrag, SelectArView, MoveView, LateUpdate.** “Posisi miniatur mengikuti marker. Untuk menampilkan bagian depan, kami memakai arah dari kamera ke pusat model. Seretan mengubah sudut pandang dan gerakan mencubit mengatur ukuran sampai lima kali. Tombol Depan mengembalikan tampilan awal.”
5. Buka prefab **Aula → Pelataran** dan tunjukkan bangku serta lampu. “Kami memakai dua model siap pakai dari KayKit City Builder Bits karya Kay Lousberg. Keduanya berlisensi CC0. Model gedung merupakan ilustrasi berdasarkan foto kampus.” Tampilkan `Design/KayKit/LICENSE.txt`.

## 03.15–05.05 · Demo langsung

Rekam satu rangkaian dengan kamera aktif. Pastikan tangan, lembar marker, dan model virtual dapat dibedakan. Jika memakai Editor, seret dengan mouse dan gunakan roda gulir.

| Waktu | Aksi yang direkam | Hal yang dijelaskan |
| --- | --- | --- |
| 03.15–03.35 | Dari menu utama pilih Pindai Marker, lalu Buka Kamera. | Tunjukkan paspor sesuai versi, pengaturan narasi dan izin kamera jika muncul. |
| 03.35–04.05 | Pindai Aula. Setelah atap muncul, putar sedikit agar tiang bendera bergeser dari pandangan. Perbesar lambang Untirta di atas pintu dan tunjukkan tugu di halaman. | Beri waktu sekitar 14 detik untuk narasi. Jelaskan bahwa pada 29 November 2021, FT meluncurkan buku sejarah fakultas di Aula saat Dies Natalis ke-37. |
| 04.05–04.25 | Kembali ke Model 3D, keluarkan foto Aula dari bingkai, lalu hadirkan foto Dekanat. | Tunjukkan respons saat kehilangan pelacakan dan pergantian objek tanpa memuat ulang scene. |
| 04.25–04.55 | Perbesar Dekanat, atur ulang, lalu ketuk B dan Lihat foto. | Tunjukkan jendela, bidang kaca, serta hubungan dengan foto dokumentasi. Tunjukkan tanggal peresmian 20 Maret 2017. |
| 04.55–05.05 | Kembali ke Menu utama → Pindai Marker. Perlihatkan stempel yang tersimpan. | Ringkas dua interaksi utama, yaitu memutar dan mengubah skala. |

## 05.05–05.40 · Hasil dan penutup

Sebutkan perangkat yang benar-benar dipakai, kondisi pencahayaan, dan hasil pengujian aktual. Jika ada kendala, jelaskan satu contoh serta penanganannya. Hindari klaim akurasi yang tidak diukur.

> Melalui dua foto, pengguna bisa mengenali bentuk gedung dan menemukan cerita yang berkaitan dengannya. Dokumentasi kampus dan rujukan sejarah dapat diakses dari aplikasi. Terima kasih sudah mengikuti tur HISTORIA FT bersama Kelompok 4.

Tampilkan kredit FT Untirta, sumber foto pada lembar marker, Kay Lousberg, Unity dan Vuforia. Untuk suara sintetis, cantumkan Supertonic 3 dari Supertone (suara laki-laki M1, bahasa Indonesia). Tautannya ada di bagian kredit narasi dalam Rujukan.md pada ZIP. Sesudah penyuntingan, periksa durasi akhir 3–10 menit. Unggah ke YouTube dengan status **Unlisted** atau **Public** dan salin tautan video yang bisa dibuka tanpa akun kelompok.
