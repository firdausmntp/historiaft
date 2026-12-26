# Presentasi HISTORIA FT

**Kelompok 4, Sistem Multimedia A**

Buka [PowerPoint](HISTORIA-FT.pptx) dalam mode Penyaji untuk melihat naskah dan sumber di bawah setiap slide. Di ponsel, buka [Catatan.pdf](Catatan.pdf). Nomor halaman sama dengan nomor slide. Tersedia juga [naskah rekaman](VIDEO.md), [peran dan NIM](../PERAN.md) serta [lembar khusus aset dan marker](FIRDAUS.md).

| Slide | Waktu | Pembicara | Topik |
| --- | --- | --- | --- |
| 1 | 00:00–00:15 | Sirrul | HISTORIA FT |
| 2 | 00:15–00:45 | Sirrul | Tim HISTORIA FT |
| 3 | 00:45–01:15 | Sirrul | Apa hubungan Aula dengan buku sejarah FT? |
| 4 | 01:15–01:35 | Firdaus | Dua foto untuk dua miniatur |
| 5 | 01:35–02:00 | Firdaus | Bangku dan lampu di pelataran |
| 6 | 02:00–02:55 | Sirrul | Bagaimana kamera memilih gedung? |
| 7 | 02:55–03:40 | Lano | Menelusuri tangga kaca Dekanat |
| 8 | 03:40–05:10 | Zidan | Demo pemindaian Aula dan Dekanat |
| 9 | 05:10–05:45 | Adim | Apa yang sudah diuji di Unity? |
| 10 | 05:45–06:20 | Adim | Apa yang diingat setelah melihat Aula? |

Slide 11 memuat CoE dan Letter U untuk diskusi tambahan selama 40 detik. Jika waktu terbatas, akhiri sesi di slide 10.

## Sebelum tampil

1. Sirrul membuka build, mengizinkan kamera, menyiapkan potongan kode dan mengecek apakah narasi otomatis aktif. Hindari menampilkan jendela berisi kunci lisensi.
2. Firdaus menyiapkan satu layar terpisah atau cetakan A4 berskala 100% untuk [dua foto UAS](../Markers/HISTORIA-FT-UAS.pdf). Gunakan foto asli dari PDF saat pemindaian. Foto pada slide 4 hanya untuk menjelaskan pasangannya.
3. Lano mencoba rotasi, skala, tombol Depan dan titik B. Zidan memeriksa rekaman layar serta volume narasi. Adim menyiapkan [catatan uji](PENGUMPULAN.md) dan memeriksa kondisi awal paspor.
4. Untuk kelas dengan APK lengkap, siapkan [PDF empat marker](../Markers/HISTORIA-FT-Marker.pdf). Paspor versi ini memiliki empat slot. Di versi dua target, buka CoE dan Letter U melalui mode Tanpa AR.

## Sirrul membuka sesi

Tanyakan hubungan Aula dengan buku sejarah FT. Tampilkan lima kartu anggota sebelum memberi jawaban. Pada 29 November 2021, FT meluncurkan buku sejarahnya di Aula saat Dies Natalis ke-37. Kaitkan ciri gedung yang mudah dikenali dengan peristiwa itu, lalu persilakan Firdaus menunjukkan foto marker.

![Lambang Untirta pada Aula](Visual/Fasad.png)

## Firdaus memperlihatkan aset

Di slide 4, tunjuk pasangan foto dan miniatur. Di slide 5, perlihatkan bangku dan lampu jalan dalam satu pelataran. Sebut nama Kay Lousberg, paket KayKit City Builder Bits dan lisensi CC0. Kembalikan giliran kepada Sirrul setelah menjelaskan pergantian foto. [Naskah 45 detik dan berkas aset](FIRDAUS.md).

## Sirrul menjelaskan pelacakan

Bagan alur untuk dokumentasi Adim dan penjelasan sistem di slide 6.

```mermaid
flowchart TD
  A[Menu utama] --> B[Pindai Marker dan Buka Kamera]
  B --> C[Registrasi dua foto di Eksplorasi]
  C --> D{Ada target terlacak?}
  D -- Tidak --> E[Sembunyikan model dan tampilkan panduan]
  E --> D
  D -- Ya --> F[Pilih gedung sesuai indeks foto]
  F --> G[Tampilkan miniatur, foto dan cerita]
  G --> H[Catat stempel setelah 0,55 detik stabil]
  G --> I[Rotasi, skala dan titik informasi]
  I --> D
```

- [HistoriaScan.cs](../Assets/Historia/Scripts/HistoriaScan.cs) mendaftarkan foto dan lebar fisik lewat `Register`. Di `RefreshTarget`, target aktif dipertahankan selama terlacak.
- [HistoriaPage.cs](../Assets/Historia/Scripts/HistoriaPage.cs) menghubungkan indeks dengan gedung melalui `MarkerFound`. Fungsi `UpdateVisit` memeriksa kestabilan pelacakan untuk paspor lokal. Narasi otomatis dimulai setelah animasi miniatur selesai.
- [CampusView.cs](../Assets/Historia/Scripts/CampusView.cs) menampilkan miniatur relatif terhadap posisi marker. Saat pelacakan hilang, jelaskan mengapa model perlu disembunyikan.

## Lano memperagakan antarmuka

Sorot `OnDrag` dan `MoveView` pada CampusView. Satu jari mengubah arah atau kemiringan dalam mode putar. Dua jari menggeser dan mengubah skala hingga 5 kali. Tunjukkan tombol Depan untuk kembali ke 100%. Ketuk titik B pada [tangga kaca Dekanat](Visual/Detail-B.png), lalu pilih Lihat foto.

## Zidan memandu demo langsung

Setelah pengantar slide 8, tampilkan kamera selama 90 detik. Mulai dengan Aula dan biarkan narasi terdengar. Putar, perbesar, buka Foto dan Sejarah. Singkirkan Aula, tunggu panduan kembali lalu arahkan kamera ke Dekanat. Akhiri di [Paspor kampus](Visual/Paspor-UAS.png). Stempel yang pernah disimpan bisa sudah terlihat sejak awal.

Jika pemindaian gagal, ratakan kertas, kurangi pantulan dan pastikan seluruh foto masuk bingkai. Jika perlu, beralih ke webcam Editor yang sudah diuji. Mode Tanpa AR bisa dipakai untuk menjelaskan konten sambil mengatasi kendala. Video tugas tetap membutuhkan pemindaian langsung.

## Adim menyampaikan hasil dan penutup

Sebutkan 30 kombinasi simulasi kendali model dalam [Tabel 4 draf jurnal](../HISTORIA-FT.typ). Laporkan uji kamera secara terpisah dengan perangkat, jarak, cahaya, jumlah percobaan dan hasil aktual. [Instrumen evaluasi](../Instrumen/README.md) memuat 12 soal per tes dan 10 pernyataan SUS. Jangan menyimpulkan peningkatan pemahaman atau skor SUS sebelum data terkumpul.

Tutup dengan pertanyaan awal tentang Aula. Untuk diskusi, Sirrul dapat melanjutkan ke slide 11. Bandingkan perpindahan CoE ke Cilegon pada 2013 dengan selesainya pembangunan pada 2014. Di Letter U, tanggal 30 Januari 2020 mencatat pelatihan Word dan Excel. [Rujukan sejarah dan kredit](../HISTORIA-FT.md).

## Jawaban singkat untuk diskusi

**Dekanat selesai tahun 2015 atau 2017?** Tahap pertama selesai pada akhir 2015. Anggaran tahap kedua tercatat pada 2016 dan peresmian berlangsung pada 20 Maret 2017.


**Bisa memindai gedung asli?** Versi ini memakai foto penanda yang terdaftar di Vuforia. Untuk demo yang konsisten, gunakan foto dalam PDF. Pengenalan bangunan langsung di lapangan belum diuji.

**Mengapa perlu AR kalau sudah ada galeri?** Saat melihat bidang kaca pada miniatur, pengguna bisa memutar gedung dan memilih titik pada bagian yang sama dengan foto. Galeri membantu membandingkan model dengan keadaan yang terekam dalam dokumentasi.

**Apakah model persis seperti bangunan aslinya?** Model merupakan ilustrasi berdasarkan referensi foto. Dimensi dan bagian belakang masih berupa perkiraan. [Rujukan sejarah dan kredit](../HISTORIA-FT.md) memuat sumber setiap lokasi.

**Mengapa ada versi dua dan empat marker?** APK lengkap memuat empat target. Paket UAS membatasi demonstrasi AR pada Aula dan Dekanat sesuai lingkup tugas. Kedua versi tetap menyediakan tur serta empat model tanpa kamera.


## Memperbarui pegangan

Edit [Catatan.typ](Catatan.typ) dan jalankan `typst compile UAS/Catatan.typ UAS/Catatan.pdf` dari root proyek. Jika durasi atau narasi berubah, samakan catatan PowerPoint, naskah, dan jadwal bicara.
