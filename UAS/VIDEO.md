# Naskah video HISTORIA FT

**Kelompok 4, Sistem Multimedia A**

Durasi sasaran 6 menit 20 detik. Gunakan [PowerPoint](HISTORIA-FT.pptx) untuk pengantar, visual dan penjelasan. Beralih ke kode asli dan rekaman kamera saat bagian teknis. Siapkan [PDF dua marker](../Markers/HISTORIA-FT-UAS.pdf) dan paket UAS.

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

## Petunjuk untuk Zidan

- Rekam layar mendatar untuk slide dan kode. Saat demo, pertahankan seluruh layar ponsel agar marker, kontrol, dan pergantian target terlihat. Jangan tampilkan kunci Vuforia atau identitas akun.
- Rekam suara tiap anggota sesuai [pembagian peran](../PERAN.md). Jaga agar suara narator aplikasi tidak bertumpuk dengan suara pembicara.
- Gunakan hasil pemindaian yang benar-benar terjadi. Jika memakai APK lengkap, jelaskan bahwa dua dari empat target dipilih untuk demo. Paspor paket lengkap memiliki empat slot.
- Teks kutipan bisa langsung dibaca. Arahan di luar kutipan untuk proses rekaman.

## 00:00–00:15 · Sirrul · Slide 1

**HISTORIA FT**

Mulai dari lambang di atas pintu Aula. Beri jeda setelah pertanyaan.

> Selamat datang di HISTORIA FT. Saya Sirrul Fatih Ahdiat dari Kelompok 4, kelas A, Sistem Multimedia. Ada yang mengenali Aula Fakultas Teknik ini? Apa hubungan gedung ini dengan buku sejarah FT Untirta?

## 00:15–00:45 · Sirrul · Slide 2

**Tim HISTORIA FT**

Tampilkan kelima kartu. Sirrul memperkenalkan tim, lalu tiap anggota mengisi suara pada bagiannya.

> Saya memimpin pengembangan AR, mengelola repositori dan menyatukan aplikasi di Unity. Firdaus menyiapkan aset tiga dimensi dan foto marker, sekaligus membantu pengembangan di Unity. Emejleano, yang biasa kami panggil Lano, menangani antarmuka dan interaksi. Zidan merekam demo dan menyunting video. Adim menguji aplikasi, menyusun bagan alur dan jurnal, serta menyiapkan dokumen pengumpulan.

## 00:45–01:15 · Sirrul · Slide 3

**Apa hubungan Aula dengan buku sejarah FT?**

Tunjuk atap Aula, lalu tanggal peluncuran buku. Alihkan ke Firdaus.

> Pada 29 November 2021, dalam Dies Natalis ke-37, Fakultas Teknik meluncurkan buku sejarahnya di Aula. Kita mungkin mengenali atapnya setiap hari, tetapi belum tentu tahu apa yang pernah terjadi di dalamnya. Lewat HISTORIA FT, pengguna bisa memindai foto gedung, memutar miniaturnya, lalu membuka dokumentasi dan mendengarkan cerita tempat itu. Firdaus akan menunjukkan bahan yang kami gunakan.

## 01:15–01:35 · Firdaus · Slide 4

**Dua foto untuk dua miniatur**

Tunjukkan dua halaman PDF. Pasangkan masing-masing foto dengan model di sebelahnya.

> Halo, saya Firdaus Satrio Utomo. Di HISTORIA FT, saya menyiapkan aset 3D dan marker, sekaligus ikut membantu pengembangan di Unity. Untuk demo ini, kami menggunakan miniatur Aula dan Gedung Dekanat. Tim kami membuat ilustrasi kedua gedung ini berdasarkan foto kampus.

## 01:35–02:00 · Firdaus · Slide 5

**Bangku dan lampu di pelataran**

Tunjuk dua objek di pelataran. Sisipkan foto Aula lalu Dekanat saat menyebut pergantian marker.

> Di bagian depan gedung, ada bangku dan lampu jalan dari KayKit City Builder Bits karya Kay Lousberg dengan lisensi CC0. Bentuknya sederhana dan sesuai dengan suasana pelataran kampus. Saya juga menyiapkan foto Aula dan Dekanat sebagai marker. Saat kamera mengenali foto Aula, miniatur Aula muncul. Kalau fotonya kita ganti dengan Dekanat, modelnya juga ikut berganti.

## 02:00–02:55 · Sirrul · Slide 6

**Bagaimana kamera memilih gedung?**

Tunjukkan bagan. Beralih ke editor kode dan sorot Register, RefreshTarget, MarkerFound, lalu UpdateVisit. Kembali ke slide sebelum Lano berbicara.

> Dari menu utama, pengguna memilih Pindai Marker dan membuka kamera. Di scene Eksplorasi, fungsi Register pada HistoriaScan mendaftarkan setiap foto beserta lebar cetaknya sebagai Image Target Vuforia. Saat kamera mengenali gambar, RefreshTarget memilih satu target dengan status TRACKED. Indeks target itu diteruskan ke MarkerFound di HistoriaPage. Indeks yang sama menentukan miniatur, galeri foto, dan narasi sehingga ceritanya mengikuti gedung yang dipindai. Selama target terlihat, UpdateVisit menghitung waktu pelacakan. Setelah stabil selama 0,55 detik, aplikasi menyimpan satu stempel di perangkat. Saat foto hilang dari kamera, aplikasi menyembunyikan miniatur dan menampilkan kembali panduan pindai. Lano akan menjelaskan cara pengguna mengamati gedungnya.

## 02:55–03:40 · Lano · Slide 7

**Menelusuri tangga kaca Dekanat**

Perbesar kode OnDrag dan MoveView, lalu tampilkan titik B dan tombol Lihat foto di Dekanat.

> Saya Emejleano Rusmin Nggepo, biasa dipanggil Lano. Saya menangani antarmuka dan interaksi. Di CampusView, OnDrag membaca perubahan posisi jari. Saat pengguna menyeret ke samping, miniatur berputar. Seretan vertikal mengubah kemiringan supaya kita bisa melihat fasad atau atap. MoveView mengatur posisi dan skala. Rentangkan dua jari untuk memperbesar hingga lima kali. Kalau sudutnya sulit dilihat, pilih Depan untuk kembali ke tampilan awal. Coba perhatikan bidang kaca biru di Dekanat. Ketuk titik B, lalu pilih Lihat foto untuk membandingkan letak tangga dengan dokumentasi gedung. Sekarang Zidan akan memperagakannya.

## 03:40–05:10 · Zidan · Slide 8

**Demo pemindaian Aula dan Dekanat**

Gunakan slide ini sebagai pengantar singkat. Selanjutnya isi layar dengan rekaman kamera langsung. Ucapkan setiap bagian hanya setelah hal itu terlihat.

**03:40** Tampilkan Pindai Marker, lalu pindah ke rekaman langsung.

> Saya Muhammad Zidan Heiqmatyar. Saya merekam demo AR dan menyunting video ini. Di halaman Pindai Marker, saya pilih Aula, lalu Buka Kamera. Saya arahkan kamera ke foto pertama.

**03:55** Tahan kamera. Beri ruang sekitar 14 detik untuk audio aplikasi.

> Pelataran dan gedung muncul bertahap. Mari dengarkan sebentar cerita Aula.

**04:10** Tampilkan gerakan serta perpindahan tab.

> Sekarang saya putar miniatur, perbesar bagian depan, lalu pilih Depan. Saya buka Foto dan Sejarah untuk melihat dokumentasinya.

**04:30** Ganti foto dalam satu pengambilan agar pergantian target terlihat.

> Saya singkirkan foto Aula dan ganti dengan foto Dekanat. Perhatikan gedung yang muncul. Saya ketuk titik B, lalu Lihat foto. Di balik kaca biru ini ada tangga. Pada tab Sejarah, kita bisa membaca bahwa gedung ini diresmikan pada 20 Maret 2017.

**04:55** Kembali lewat Menu utama. Sebutkan jumlah stempel yang tampak.

> Saya kembali ke Pindai Marker untuk melihat stempel yang tersimpan. Adim akan menjelaskan apa saja yang sudah kami uji.

## 05:10–05:45 · Adim · Slide 9

**Apa yang sudah diuji di Unity?**

Tunjukkan tiga komponen simulasi, lalu bedakan dengan pengujian langsung. Masukkan data ponsel hanya jika tersedia.

> Saya Adim Agus Sugianto, bagian pengujian dan dokumentasi. Kami memeriksa dua miniatur dalam tiga kemiringan marker virtual. Pada setiap posisi, kami memilih lima tampilan gedung. Seluruh 30 kombinasi memenuhi kriteria orientasi dan skala di Unity. Simulasi ini dimulai saat posisi marker sudah diketahui. Untuk mengukur kemampuan kamera mengenali foto, kami perlu mencatat jarak, cahaya dan hasil pemindaian langsung pada perangkat.

## 05:45–06:20 · Adim · Slide 10

**Apa yang diingat setelah melihat Aula?**

Tutup dengan pertanyaan awal. Bedakan rencana evaluasi dari hasil yang tersedia.

> Kami menyiapkan dua belas soal sebelum dan sesudah penggunaan untuk melihat apakah peserta bisa menghubungkan tempat dengan peristiwa serta mengurutkan waktunya. Hasilnya baru bisa kami laporkan setelah datanya terkumpul. Sekarang kita kembali ke Aula. Ketika melihat atap ini, kita bisa mengingat peluncuran buku sejarah FT pada 2021. Itulah hubungan antara tempat dan peristiwa yang ingin kami kenalkan. Terima kasih.

## Setelah rekaman

Zidan menggabungkan klip dan memeriksa durasi 3–10 menit, keterbacaan kode serta suara. Unggah video ke YouTube sebagai **Unlisted** atau **Public**. Kirim URL ke Adim untuk dimasukkan ke `Tautan-YouTube.txt`. Ikuti [daftar pengumpulan](PENGUMPULAN.md) untuk mengecek akses. Slide 11 hanya untuk diskusi tambahan di kelas.
