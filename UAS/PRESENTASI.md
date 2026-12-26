# HISTORIA FT

**Catatan pembicara untuk presentasi Sistem Multimedia, Kelompok 4, Kelas A**

Buka [pegangan enam halaman untuk ponsel](Catatan.pdf) saat latihan. Bagian Firdaus ada di halaman 2 dan 3. Untuk mengubah isinya, edit [Catatan.typ](Catatan.typ) lalu jalankan `typst compile UAS/Catatan.typ UAS/Catatan.pdf` dari folder proyek.

Siapkan APK lengkap, satu layar kedua untuk [empat foto penanda](../Markers/HISTORIA-FT-Marker.pdf), dan suara ponsel. Tampilkan satu halaman PDF setiap kali. Untuk video tugas dengan dua penanda, ikuti [naskah UAS](VIDEO.md) dan gunakan [PDF Aula dan Dekanat](../Markers/HISTORIA-FT-UAS.pdf).

## 1. Pembuka (00.00–00.25)

![Lambang Untirta pada fasad Aula dalam model Unity](Visual/Fasad.png)

> Ada yang mengenali gedung ini dari atap dan lambangnya? Ini Aula Fakultas Teknik di Cilegon. Kita mungkin pernah melewati tempat ini, tetapi apa hubungannya dengan buku sejarah fakultas? Hari ini kami akan menunjukkan cara menemukan jawabannya lewat HISTORIA FT.

## 2. Pembagian bicara (00.25–00.55)

Setiap orang memperkenalkan diri secara singkat. Ini usulan urutan bicara. Sesuaikan dengan [kontribusi nyata anggota](../PERAN.md).

| Pembicara | NIM | Bagian |
| --- | --- | --- |
| Emejleano Rusmin Nggepo | 3337230024 | Pembuka, tujuan dan alur pengguna |
| Firdaus Satrio Utomo | 3337230039 | Hubungan foto, gedung dan sejarah |
| Muhammad Zidan Heiqmatyar | 3337230084 | Vuforia dan pembacaan penanda |
| Sirrul Fatih Ahdiat | 3337230050 | Model Unity dan kontrol sentuh |
| Adim Agus Sugianto | 3337230016 | Demo langsung dan pengujian |

## 3. Mengapa mulai dari Aula? (00.55–01.35)

![Miniatur Aula, atap bertingkat dan tugu](Visual/Aula-sudut.png)

> Pada 29 November 2021, saat Dies Natalis ke-37, FT meluncurkan buku sejarah fakultas di Aula. Pengguna bisa membuka cerita itu dengan menyentuh titik pada atap miniatur. Kalau ingin tahu asal-usul fakultas, pengguna bisa mengikuti Tur Sejarah. Tur ini dimulai dari pendirian Sekolah Tinggi Teknologi pada 1982 dan menceritakan penggabungannya pada 1984 hingga lahir FT.

**Tunjukkan** foto penanda dan model secara bergantian. Jelaskan bahwa model menggambarkan gedung sebagai ilustrasi masa kini. Urutan animasi pelataran, gedung, atap, lalu taman membantu pengguna mengenali bentuknya. Sejarah pembangunan punya urutan tersendiri dalam tur.

## 4. Dua tahun untuk satu Dekanat (01.35–02.10)

![Fasad Dekanat dengan bidang kaca dan bingkai merah](Visual/Dekanat.png)

> Kalau ada pilihan 2015 dan 2017, kapan sebenarnya Dekanat diresmikan? Kedua tahun ini muncul di aplikasi. FT menyelesaikan pembangunan tahap awal pada akhir 2015. Tahun 2016 ada anggaran untuk tahap kedua. Menristekdikti meresmikan gedung pada 20 Maret 2017. Saat demo, perhatikan bidang kaca biru yang menutupi tangga.

**Peralihan untuk Firdaus.** “Kita tadi mulai dari tempat lalu menemukan peristiwanya. Sekarang kita bandingkan dua bangunan lain yang punya fungsi berbeda.”

## 5. CoE dan Letter U (02.10–02.50)

| CoE Petrokimia | Letter U |
| --- | --- |
| ![Dua bangunan CoE](Visual/CoE.png) | ![Halaman Letter U](Visual/Letter-U.png) |
| Putar untuk melihat dinding bertulisan dan pintu di bawah kanopi. | Pilih Atas untuk memperlihatkan tiga sisi yang mengelilingi halaman. |

> CoE Petrokimia pindah ke Kampus Cilegon pada 2013. Gedungnya selesai pada 2014. Letter U punya cerita lain. Pada 30 Januari 2020, tenaga kependidikan mengikuti pelatihan Word dan Excel di laboratorium komputernya. Tanggal itu memberi tahu kita kapan kegiatan berlangsung. Foto halaman tahun 2006 memperlihatkan bahwa gedung ini sudah ada jauh sebelumnya.

**Peralihan ke Zidan.** “Sekarang bagaimana kamera tahu cerita mana yang harus muncul saat kita mengganti foto?”

## 6. Cara kerja aplikasi (02.50–03.50)

> Dari Menu Utama, pengguna membuka Pindai Marker dan memberi izin kamera. Di scene Eksplorasi, Vuforia melacak satu foto yang terdaftar. Aplikasi memakai nomor foto untuk memilih miniatur dan cerita. Foto yang aktif tetap menjadi acuan selama kamera masih melihatnya. Kalau pelacakan hilang, aplikasi menyembunyikan miniatur.

Jika diminta menunjukkan kode, buka fungsi ini secara berurutan.

| Berkas | Hal yang ditunjukkan |
| --- | --- |
| [HistoriaScan.cs](../Assets/Historia/Scripts/HistoriaScan.cs) | `Register` mendaftarkan foto dan lebar fisik. `RefreshTarget` memeriksa status `TRACKED` dan mengirim indeks aktif. |
| [HistoriaPage.cs](../Assets/Historia/Scripts/HistoriaPage.cs) | `MarkerFound` memilih isi gedung. `UpdateVisit` menunggu pelacakan selama 0,55 detik sebelum mencatat kunjungan. |
| [CampusView.cs](../Assets/Historia/Scripts/CampusView.cs) | `SetTracking` memasang model pada penanda. `SelectArView` memilih sisi relatif terhadap kamera. `OnDrag` menangani gerakan tangan. |
| [BuildingDetails.cs](../Assets/Historia/Scripts/BuildingDetails.cs) | Titik detail menghubungkan posisi pada model dengan foto serta keterangan. |

**Catatan Sirrul.** Bangku dan lampu pada pelataran memakai aset siap pakai [KayKit City Builder Bits](../Design/KayKit/README.md) berlisensi CC0. Untuk lambang Aula, Unity membaca kanal alfa PNG pada komponen RawImage. Bagian transparan memperlihatkan cat dinding di belakangnya.

## 7. Demo di ponsel (03.50–05.50)

1. **Aula, halaman 1.** Pilih Pindai Marker lalu Buka Kamera. Biarkan narasi terdengar. Putar sedikit hingga tiang bendera tidak menghalangi lambang. Perbesar, lalu sentuh titik pada atap dan perlihatkan cerita 2021.
2. **Dekanat, halaman 2.** Keluarkan foto sebelumnya. Pilih Depan lalu titik B dan Lihat foto. Cocokkan tangga kaca dengan foto. Pilih Sejarah untuk melihat tanggal peresmian.
3. **CoE, halaman 3.** Kembali ke Model 3D. Putar hingga pintu dan tulisan pada sisi lain terlihat. Pilih Geser, pindahkan model, kemudian kembalikan ke Putar.
4. **Letter U, halaman 4.** Pilih Atas dan tunjukkan halaman. Kembali ke Depan. Buka kembali Pindai Marker untuk memeriksa stempel yang tersimpan.

Jika model menghilang, tampilkan seluruh foto dan hindari pantulan. Jika kamera tetap bermasalah, gunakan Tanpa AR untuk membahas materi dan sebutkan keterbatasannya. Untuk rekaman penilaian AR, ulangi demo dengan kamera atau webcam yang berfungsi.

## 8. Hasil dan penutup (05.50–06.30)

> Di Unity Editor, kami memeriksa dua model pada tiga kemiringan penanda virtual dan lima arah pandang. Seluruh 30 kombinasi memenuhi kriteria arah dan skala. Simulasi itu dimulai ketika posisi penanda sudah tersedia. Untuk menilai pemahaman sejarah, kami menyiapkan tes awal dan akhir, masing-masing 12 soal. Sepuluh pernyataan SUS akan menilai kemudahan penggunaan.

Sampaikan perangkat dan hasil pemindaian yang benar-benar diamati saat demo. Tunjukkan [instrumen penelitian](../Instrumen/README.md) bila ada pertanyaan. Hindari klaim tingkat keberhasilan kamera atau peningkatan pemahaman sebelum memperoleh data.

> Kita kembali ke pertanyaan awal. Sekarang ketika melihat Aula, kita bisa mengingat peluncuran buku sejarah FT di sana. Itulah tujuan HISTORIA FT. Terima kasih.

## Jawaban singkat untuk diskusi

**Bisa memindai gedung asli?** Versi ini memakai foto penanda yang terdaftar di Vuforia. Untuk demo yang konsisten, gunakan foto dalam PDF. Pengenalan bangunan langsung di lapangan belum diuji.

**Mengapa perlu AR kalau sudah ada galeri?** Saat melihat bidang kaca pada miniatur, pengguna bisa memutar gedung dan memilih titik pada bagian yang sama dengan foto. Galeri membantu membandingkan model dengan keadaan yang terekam dalam dokumentasi.

**Apakah model persis seperti bangunan aslinya?** Model merupakan ilustrasi berdasarkan referensi foto. Dimensi dan bagian belakang masih berupa perkiraan. [Rujukan sejarah dan kredit](../HISTORIA-FT.md) memuat sumber setiap lokasi.

**Mengapa ada versi dua dan empat marker?** APK lengkap memuat empat target. Paket UAS membatasi demonstrasi AR pada Aula dan Dekanat sesuai lingkup tugas. Kedua versi tetap menyediakan tur serta empat model tanpa kamera.
