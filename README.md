# HISTORIA FT

HISTORIA FT memperkenalkan sejarah Fakultas Teknik Untirta melalui empat lokasi di Kampus Cilegon. Pindai foto gedung untuk melihat miniaturnya, membuka dokumentasi, dan mendengarkan narasi. Tur Sejarah menyusun peristiwa dari 1982 hingga 2026.

## Menjalankan proyek

1. Setelah mengkloning repositori, jalankan `git lfs pull` untuk mengunduh paket Vuforia Engine 11.4.4.
2. Buka proyek di Unity 6000.0.85f2. Pilih [MenuUtama](Assets/Scenes/MenuUtama.unity) dan gunakan rasio 9:16 di Game View untuk pratinjau ponsel.
3. Untuk mode kamera, ikuti [persiapan AR](#persiapan-ar) dan tampilkan salah satu [foto marker](Markers/HISTORIA-FT-Marker.pdf) di layar kedua atau pada kertas. Untuk melihat model tanpa kamera, pilih **Tanpa AR**.

[Pembagian peran](PERAN.md) · [Presentasi](UAS/HISTORIA-FT.pptx) · [Draf jurnal](Jurnal/HISTORIA-FT.typ)

Untuk membuat PDF jurnal dari folder utama proyek, jalankan `typst compile Jurnal/HISTORIA-FT.typ`.

## Demo UAS

Proyek utama mempertahankan empat marker. Versi UAS membatasi AR pada Aula dan Dekanat di scene Eksplorasi. Gunakan [PDF dua marker](Markers/HISTORIA-FT-UAS.pdf). Dua interaksi utama untuk demo adalah rotasi dan skala. Di pelataran kedua gedung terdapat [model siap pakai dari KayKit](Design/KayKit/README.md).

Jalankan `python ci/uas.py` untuk menghasilkan dua ZIP di `Pengumpulan`. Gunakan `HISTORIA-FT-UAS-Lokal.zip` dengan SDK Vuforia untuk bekerja. Salinan dalam `Kelompok_4_HISTORIA_FT` ditujukan untuk Drive dan memuat petunjuk pemasangan SDK terpisah.

## Alur pengunjung

1. **Menu Utama** menampilkan miniatur aula. Putar model atau gunakan panah untuk memilih gedung. **Tentang → Tim penyusun** menampilkan Kelompok 4 dan lima anggotanya. **Kuis** mengajak pengunjung menjawab empat pertanyaan tentang gedung, membaca penjelasan, dan melihat skor.
2. **Mulai Tur** membawa pengunjung ke empat belas momen sejarah FT dari 1982 hingga 2026. Gunakan Lanjut atau Sebelumnya untuk berpindah tahun. Tombol **Buka sumber Untirta** atau **Buka foto arsip** membuka rujukan bab di peramban dan memerlukan internet. Teks tur dan foto tersedia secara luring. Tiap miniatur menjadi ilustrasi lokasi yang sama untuk beberapa tahun.
3. **Pindai Marker** menampilkan empat foto yang bisa dilihat bergantian dengan usapan horizontal atau panah. Buka satu foto di layar lain atau cetak [PDF empat marker](Markers/HISTORIA-FT-Marker.pdf) pada A4 dengan skala 100%. Lebar foto Aula, CoE, dan Letter U adalah 18 cm. Lebar foto Dekanat adalah 11,25 cm. Letakkan halaman mendatar. Pilih **Buka Kamera** lalu arahkan ke seluruh foto.
4. **Eksplorasi** menampilkan miniatur gedung sesuai foto yang dikenali Vuforia. Arahkan kamera ke halaman lain untuk berganti gedung. Jika pelacakan terputus, arahkan kembali ke foto. Tab **Foto** menampilkan dokumentasi gedung yang dipindai dan **Sejarah** menampilkan kisahnya.
5. **Tanpa AR** membuka penampil dengan kamera virtual. Gunakan panah untuk berganti gedung atau menelusuri galeri. **Menu utama** mengakhiri eksplorasi.

### Paspor dan pemandu suara

Di **Pindai Marker**, ketuk ikon gedung untuk memilih foto. Stempel berwarna dan bertanda centang berarti gedung itu sudah dipindai. Paspor membaca jumlah target yang terpasang di scene, dua untuk UAS atau empat untuk versi lengkap. Mode tanpa kamera tidak menambah stempel.

Saat Vuforia mengenali foto, pelataran, gedung, atap dan taman muncul selama 2,35 detik. Animasi memperlihatkan susunan miniatur dan tidak menyatakan urutan pembangunan historis. `CampusPassport` menyimpan satu stempel per gedung di PlayerPrefs setelah pelacakan stabil selama 0,55 detik. Progres tersimpan di perangkat dan bisa hilang jika data aplikasi dihapus.

Narasi otomatis aktif saat pertama kali dipakai. Ketuk **Matikan** di bawah tombol **Buka Kamera** untuk mengubahnya. Aplikasi mengingat pilihan tersebut. `CampusNarration` memutar satu klip per gedung per sesi pemindaian, setelah animasi selesai di tab **Model 3D**. Saat marker hilang sebentar, suara yang sedang berjalan tetap terdengar. Mengganti gedung menghentikan klip sebelumnya. Gunakan **Putar narasi**, **Jeda**, **Lanjutkan narasi**, atau **Ulangi narasi** untuk mengatur suara. Mode tanpa kamera memakai pemutaran manual.

### Dari miniatur ke foto

Ketuk **A** atau **B** di tampak depan. Kartu menampilkan cerita bagian itu. Ketuk **Lihat foto** untuk membuka dokumentasi yang sesuai, lalu usap ke samping untuk menelusuri foto lain. Saat kamera aktif, galeri hanya berisi foto gedung yang dipindai. Kembali ke **Model 3D** dan ketuk ruang kosong untuk menutup detail. Jika penanda tidak tampak, keluar dari layar penuh dan pilih **Atur ulang model**.

| Miniatur | A | B |
| --- | --- | --- |
| Aula | Atap bertingkat | Tugu FT |
| Dekanat | Jendela | Tangga di balik kaca |
| Kompleks CoE | CoE-1, gedung berbingkai merah | Gedung Petrokimia, sudut kaca biru |
| Letter U | Deretan palem | Sayap kanan |

`BuildingDetails.cs` menghubungkan titik lokal pada prefab dengan foto. `CampusView.ProjectDetail` menghitung posisi penanda dari kamera aktif setelah model bergerak. Penanda menghilang ketika membelakangi kamera, keluar dari bingkai, atau masuk layar penuh.

### Kontrol model 3D

Di **Eksplorasi → Model 3D**, pilih **Layar penuh** untuk menyembunyikan kartu informasi. Tekan **Kembali** untuk menampilkan kartu lagi tanpa kehilangan sudut pandang. Gunakan **Atur ulang** untuk memusatkan model dan mengembalikan ukurannya ke 100%.

Saat marker terdeteksi, lima tombol tampilan muncul di atas model AR. Pilih **Depan**, **Kiri**, **Kanan**, **Belakang** atau **Atas**. Setiap tombol memusatkan model, mengembalikan ukuran ke 100% dan mengaktifkan mode putar. Pilih **Depan** untuk kembali dari tampilan atap. Lokasi gedung mengikuti marker, sedangkan arah pandang mengikuti kamera dan kendali pengguna. Untuk melihat sisi lain, putar model dengan jari.

| Tujuan | Ponsel | Mouse di Unity |
| --- | --- | --- |
| Memutar atau memiringkan | Seret satu jari ke samping atau atas dan bawah | Seret dengan tombol kiri |
| Memindahkan | Ketuk **Geser** lalu seret satu jari, atau langsung geser dua jari searah | Seret dengan tombol kanan |
| Mengubah ukuran | Cubit atau renggangkan dua jari | Putar roda mouse |

Mulai gerakan di area model. Tombol **+** dan **−** mengubah ukuran dalam rentang 65–500%. Dalam mode geser, objek mengikuti gerakan di layar. Ketuk **Putar** untuk kembali mengubah sudut dengan satu jari. Arahkan kembali kamera ke marker yang sama jika pelacakan terputus.

## Persiapan AR

Untuk membuat APK uji, APK bertanda tangan, atau AAB melalui GitHub Actions, ikuti [panduan build Android](ci/README.md).

Target ponsel adalah Android 10 (API 29) atau lebih baru, prosesor ARM64, dan OpenGL ES 3. Proyek menggunakan IL2CPP. Lihat [dukungan perangkat Vuforia](https://developer.vuforia.com/library/vuforia-engine/platform-support/supported-versions/).

Untuk uji lokal, masukkan App License Key proyek melalui Window → Vuforia Configuration. Kosongkan lagi sebelum commit. Untuk CI, gunakan secret `VUFORIA_LICENSE_KEY`. Saat Vuforia siap, aplikasi membuat empat Image Target dari `aula.png`, `dekanat.jpg`, `coe-2025.jpg` dan `letter-u-halaman.jpg` di `Assets/Historia/Photos`. Pertahankan Read/Write aktif dan Compression di None. Urutan array markers di PindaiMarker dan Eksplorasi harus sama dengan urutan model. Untuk build Android, pasang Android Build Support beserta SDK, NDK, dan OpenJDK pada versi Unity yang digunakan.

Ikon menggunakan siluet Dekanat dengan empat baris jendela. [Master SVG](Design/HistoriaFT.svg) dan aset PNG di `Assets/Historia/UI` dipakai untuk identitas aplikasi. Player Settings memakai PNG utama dan lapisan terpisah untuk ikon adaptif Android.

## Sejarah Fakultas Teknik Untirta

| Tahun | Peristiwa | Sumber |
| --- | --- | --- |
| 1982 | PT Krakatau Steel mendirikan Sekolah Tinggi Teknologi (STT) di Cilegon. Para perintis ingin membuka kesempatan bagi anak muda Banten untuk bekerja di industri sekitar Cilegon, Merak, dan Anyer. Pada masa awal, mahasiswa memakai ruang diklat perusahaan pada akhir pekan. | [Profil FT](https://ft.untirta.ac.id/2024/01/17/profil-fakultas-teknik-untirta/) dan [kesaksian dekan pertama][perintis] |
| 1984 | STT bergabung dengan Universitas Tirtayasa Banten dan menjadi Fakultas Teknik. Tahun inilah yang menjadi dasar penghitungan usia fakultas. | [Sejarah FT][profil] dan [Dies Natalis ke-42][perintis] |
| 1999 | Keppres Nomor 130 tanggal 13 Oktober memulai persiapan pendirian Universitas Negeri Sultan Ageng Tirtayasa. | [Profil FT][profil] |
| 2001 | Keppres Nomor 32 menetapkan Universitas Sultan Ageng Tirtayasa sebagai perguruan tinggi negeri. | [Profil FT][profil] |
| 2006 | Pada 15 Februari, Damardp memotret gedung kuliah FT dari halaman. Tampak deretan palem dan selasar terbuka di tiga lantai. Tahun ini merujuk pada tanggal pemotretan. | [Engineeringuntirta.jpg, Damardp](https://commons.wikimedia.org/wiki/File:Engineeringuntirta.jpg) |
| 2013 | Pada 27 Februari, Center of Excellence Industri Petrokimia pindah ke kampus Cilegon. Untirta dan Kementerian Perindustrian telah menandatangani nota kesepahaman pada 29 Oktober 2012. | [Riwayat CoE Petrokimia](https://coe.untirta.ac.id/profil/sejarah-coe/) |
| 2014 | Pembangunan gedung CoE selesai tahun ini. Pengelolaan gedung dimulai pada 20 November. CoE menjadi tempat pendidikan, pelatihan, dan riset petrokimia. | [RIP Untirta, hlm. 51](https://untirta.ac.id/wp-content/uploads/simple-file-list/Dokumen-Kampus/06-RIP-Untirta-2001-2025.pdf#page=58) dan [riwayat pengelolaan](https://coe.untirta.ac.id/profil/sejarah-coe/) |
| 2015 | RIP Untirta mencatat penyelesaian gedung perkantoran FT seluas sekitar 3.000 m² pada akhir 2015. Ada tahap lanjutan pada tahun berikutnya. | [RIP Untirta 2001–2025, halaman cetak 52, gambar 7.4](https://www.untirta.ac.id/wp-content/uploads/simple-file-list/Dokumen-Kampus/06-RIP-Untirta-2001-2025.pdf#page=59) |
| 2016 | Proyek pembangunan dekanat tahap kedua mendapat pembiayaan Rp14,8 miliar dari APBN Perubahan 2016 untuk memenuhi kebutuhan fasilitas akademik dan administrasi. Nilai ini khusus untuk tahap kedua. | [Muhamad Ridwan, skripsi FT Untirta, 2017](https://eprints.untirta.ac.id/3060/) |
| 2017 | Menristekdikti Muhammad Nasir meresmikan Gedung Dekanat pada 20 Maret. Saat peresmian, rektor menjelaskan rencana layanan akademik dan administrasi di gedung ini. | [Berita peresmian FT](https://ft.untirta.ac.id/2017/03/20/peresmian-gedung-dekanat-ft-untirta/) |
| 2019 | Pada 26–27 September, Program Studi Kedokteran mengadakan lokakarya untuk menyiapkan modul semester pertama dan kedua di kompleks CoE kampus Cilegon. | [Berita Untirta](https://untirta.ac.id/2019/09/27/fk-untirta-selenggarakan-workshop-sosialisasi-dan-persiapan-modul/) |
| 2020 | Pada 30 Januari, tenaga kependidikan FT mengikuti pelatihan Microsoft Word dan Excel di laboratorium komputer Gedung Letter U. Tanggal ini mendokumentasikan pemanfaatan gedung. | [Arsip pelatihan FT](https://ft.untirta.ac.id/2020/01/30/para-tendik-ft-untirta-ikuti-pelatihan-aplikasi-ms-office/) |
| 2021 | Pada 29 November, sivitas akademika merayakan Dies Natalis ke-37 di aula kampus Cilegon. Dalam acara penutupan, fakultas meluncurkan buku perdana *Sejarah Fakultas Teknik Untirta*. | [Dies Natalis ke-37](https://ft.untirta.ac.id/2021/11/29/dies-natalis-ke-37-fakultas-teknik-untirta/) |
| 2026 | Pada Dies Natalis ke-42, dekan pertama Ir. Djoko Subagyo menceritakan kembali peran Direktur Utama PT Krakatau Steel Tungki Ariwibowo dalam pemberian izin pemanfaatan lahan kampus. | [Cerita para pendiri][perintis] |

[profil]: https://ft.untirta.ac.id/2024/01/17/profil-fakultas-teknik-untirta/
[perintis]: https://ft.untirta.ac.id/2026/11/28/dies-natalis-ke-42-ft-untirta-mengenang-perjuangan-para-pendiri-memperkuat-sinergi-dan-meneguhkan-komitmen-masa-depan/

## Gedung dalam tur

**Dekanat dan aula** memperkenalkan dua bagian perjalanan FT. Pengunjung bisa menghubungkan pembangunan dekanat dengan bertambahnya kebutuhan ruang dan menghubungkan aula dengan peluncuran buku sejarah. [Studi Soelarso dan Baehaki](https://ojs.unud.ac.id/index.php/jsn/article/download/32917/19903#page=1) membahas desain awal tiga lantai dan analisis penambahan tiga lantai pada dekanat. Jumlah lantai dalam analisis struktur perlu dibedakan dari kondisi akhir bangunan.

| Gedung | Cerita yang bisa disampaikan | Tampilan di aplikasi |
| --- | --- | --- |
| CoE Industri Petrokimia | [Riwayat CoE](https://coe.untirta.ac.id/profil/sejarah-coe/) menghubungkan pendidikan teknik dan industri Cilegon. Pada Februari 2017, dekan dan rektor menetapkan tim pengelola. | Bab 2013 dan 2014 memperlihatkan kompleks CoE-1 dan CoE-2. Tujuh tampilan galeri mencakup foto kedua gedung, kunjungan, ruang pelatihan, dan denah. |
| Letter U | [Arsip FT tanggal 30 Januari 2020](https://ft.untirta.ac.id/2020/01/30/para-tendik-ft-untirta-ikuti-pelatihan-aplikasi-ms-office/) mendokumentasikan pelatihan tenaga kependidikan di laboratorium komputer. [Penelitian gedung perkuliahan](https://jurnalvokasi.ung.ac.id/jvst/index.php/jvst/article/download/38/31#page=4) juga mencatat fungsi ruang kelas dan laboratorium. | Bab 2006 dan 2020 menampilkan ilustrasi gedung tiga lantai. Galeri memuat dua foto halaman, satu foto laboratorium, foto udara, serta peta kampus 2012. |
| BR | [Penelitian di repositori Untirta](https://eprints.untirta.ac.id/28793/) mengidentifikasi BR dan Letter U sebagai gedung perkuliahan. | Belum disertakan sebagai model tersendiri. |

Tahun pembangunan Letter U dan BR serta kepanjangan BR belum terverifikasi. Tahun kegiatan dan tahun publikasi riset tidak dapat dijadikan tahun pembangunan.

### Hubungan CoE dengan Fakultas Kedokteran

[Proposal Pendidikan Dokter Untirta, Maret 2015, Lampiran k](https://kurnianugraha.dosen.untirta.ac.id/wp-content/uploads/sites/8/2021/07/Proposal-Kedokteran-Untirta-2015-awal.pdf) mencantumkan ruang kuliah di lantai 3 CoE-1 dan laboratorium di lantai 2 CoE-2. Daftar itu memuat fasilitas yang tersedia atau direncanakan. [Dokumen layanan kebersihan kampus, hlm. 105](https://untirta.ac.id/wp-content/uploads/2022/09/Penyedia-PT.-Rianas-Dok-2.pdf#page=105) juga mencantumkan kedua gedung di bagian Fakultas Kedokteran.

[Arsip FT tahun 2017](https://ft.untirta.ac.id/2017/09/17/pelatihan-asesor-kompetensi-industri-kimia/) mencatat pelatihan asesor industri kimia di lantai 3 dan 4 CoE-2. Pada 2019, [berita Prodi Kedokteran](https://untirta.ac.id/2019/09/27/fk-untirta-selenggarakan-workshop-sosialisasi-dan-persiapan-modul/) menyebut kegiatan di CoE tanpa merinci nomor gedung. Nomor gedung dalam cerita tahun 2015 mengikuti proposal. Dokumen itu tidak memastikan kapan kegiatan perkuliahan dimulai atau berakhir di sana.

## Acuan visual

**CoE Petrokimia.** [Gambar 7.2 dalam RIP Untirta](https://untirta.ac.id/wp-content/uploads/simple-file-list/Dokumen-Kampus/06-RIP-Untirta-2001-2025.pdf#page=58) memperlihatkan kedua gedung CoE. Galeri memakai [satu lembar foto asli](Assets/Historia/Photos/coe-arsip.jpg) dan menampilkan tiap gedung secara terpisah. Salinan RIP juga tersedia melalui [Dokumen Kampus Untirta](https://untirta.ac.id/dokumen/).

- [Foto samping tahun 2014 dari Pemprov Banten melalui Bisnis.com](https://kabar24.bisnis.com/read/20140610/78/234905/center-of-excellence-petrokimia-peminat-sudah-anda-badan-hukum-belum-punya) menjadi acuan empat kolom jendela, kaca lantai dasar, dan tiga baris tulisan di [sisi gedung putih](Assets/Historia/Photos/coe-petrokimia-samping.jpg). Sayap rendah di kanan dan atap yang menjorok mengikuti foto arsip.
- [Kunjungan BKK PII, 10 Juni 2025](https://ft.untirta.ac.id/2025/06/11/eksplorasi-sinergi-akademik-profesional-bkk-pii-sambangi-coe-petrokimia-fakultas-teknik-untirta/) memperlihatkan sudut kaca biru di pertemuan dinding bertulisan dan sisi pintu masuk, halaman, dan ruang pelatihan. Galeri memuat [foto halaman](Assets/Historia/Photos/coe-2025.jpg) dan [foto di dalam gedung](Assets/Historia/Photos/coe-lab.jpg).
- [Foto CoE-1 dari tim](Assets/Historia/Photos/coe-1-depan.png) menjadi acuan untuk bingkai merah di lantai atas, kaca sudut, unit AC luar, pintu masuk dengan ramp dan kanopi parkir hijau. Pada menit 01.07 video referensi tim, plakat di atas pintu gedung ini terbaca **GEDUNG CoE 1**.

[Denah kampus](Assets/Historia/Photos/denah-coe.jpg) dari [Yadi, Dewantari, dan Fadilah, hlm. 91](https://jurnalvokasi.ung.ac.id/jvst/index.php/jvst/article/download/38/31/254#page=3) membantu mengenali kedua gedung. Pilihan **Atas** mengikuti sketsa tim. Gedung Petrokimia berada di kiri dan CoE-1 di kanan. Pada gedung putih, tulisan menghadap tepi kiri sketsa (**Kiri**) dan pintu utama di bawah kanopi menghadap tepi atas (**Depan**). Saat menghadap pintu dari luar, posisi kedua gedung di layar berbalik. Model dibuka dari sudut yang memperlihatkan kedua sisi gedung putih. Jarak, dimensi, sisi belakang dan detail kecil seperti emblem merupakan perkiraan. Ukuran huruf diperbesar agar terbaca di ponsel.

**Letter U.** [Penelitian Yadi, Dewantari, dan Fadilah, hlm. 91–92](https://jurnalvokasi.ung.ac.id/jvst/index.php/jvst/article/download/38/31/254#page=3) menyebut Gedung Kuliah A sebagai Letter U dan Gedung Kuliah B sebagai BR. Keterangan foto eksterior menyebut gedung kuliah FT. Identifikasi Letter U mengikuti bentuk halaman dan lokasi pada denah. Sisi luar, belakang, kedalaman sayap, dan jarak antarkolom masih berupa perkiraan.

- [Foto halaman di Ciomasblog](https://ciomasblog.wordpress.com/2015/09/21/universitas-sultan-ageng-tirtayasa-untirta-banten/) memperlihatkan area parkir, jendela dan unit AC di ujung sayap kanan, serta selasar di kiri. [Foto lebar](Assets/Historia/Photos/letter-u-halaman.jpg) memuat tulisan asli. Tahun 2015 merujuk pada tanggal publikasi blog. Bentuk kendaraan dan posisi marka parkir dalam miniatur adalah ilustrasi.
- [Engineeringuntirta.jpg](https://commons.wikimedia.org/wiki/File:Engineeringuntirta.jpg) karya Damardp, 15 Februari 2006, Wikimedia Commons. [Foto arsip](Assets/Historia/Photos/letter-u-2006.jpg) disertakan tanpa perubahan dengan lisensi [CC BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0/). Atap merah dan palem menjadi acuan visual model.
- [Dokumentasi FT Untirta](https://ft.untirta.ac.id/2020/01/30/para-tendik-ft-untirta-ikuti-pelatihan-aplikasi-ms-office/) mengidentifikasi [laboratorium komputer Letter U](Assets/Historia/Photos/letter-u-lab.jpg) sebagai lokasi pelatihan Word dan Excel pada 30 Januari 2020.
- [Foto udara dari artikel JVST, halaman 94](https://jurnalvokasi.ung.ac.id/jvst/index.php/jvst/article/download/38/31/254#page=6) dan [peta kampus tahun 2012 milik Kurnia Nugraha](https://knugraha.wordpress.com/2012/07/28/kampus-untirta-cilegon/) membantu memperkirakan bentuk sayap bangunan. Artikel JVST menguraikan tiga lantai beserta fungsi ruang. Kedua dokumentasi tersedia di galeri dalam bentuk [foto udara](Assets/Historia/Photos/letter-u.jpg) dan [peta](Assets/Historia/Photos/kampus-2012.jpg).

Kedua miniatur adalah ilustrasi. Ukuran, fasad, penempatan papan nama, dan taman merupakan interpretasi visual. Periksa hak penggunaan gambar sumber sebelum publikasi aplikasi.

Model dekanat mengikuti foto sudut kiri depan dari pemilik proyek serta dua foto KF Map. Perhatikan tiga celah yang bergantian dengan satu ceruk lebar, bidang kaca tangga, dan bingkai merah pada sisi gedung. Kedalaman, tampak belakang, dan ukuran elemen merupakan perkiraan visual. Angka luas dalam RIP mengacu pada luas bangunan dan tidak menentukan panjang setiap sisi.
- [Foto aula dan tugu FT Untirta melalui IDN Times Banten](https://banten.idntimes.com/life/education/fakultas-jurusan-dan-akreditasi-di-untirta-c1c2-01-d37wh-0cch5l)
- [Foto dekanat dan fasad samping dari KF Map](https://kfmap.asia/university/sultan-ageng-tirtayasa-university-campus-b-17263)
- [Gambar 7.4, RIP Untirta](https://untirta.ac.id/wp-content/uploads/simple-file-list/Dokumen-Kampus/06-RIP-Untirta-2001-2025.pdf#page=59) memuat [foto dekanat malam hari dan sudut kiri depan](Assets/Historia/Photos/dekanat-arsip.jpg).
- [Lambang Untirta pada fasad Aula](Assets/Historia/Photos/untirta.png) berasal dari berkas transparan `LOGO_ORIGINAL.png` dalam paket logo universitas yang disediakan kelompok. Unity memakai kanal alfa PNG pada komponen RawImage dan membatasi tekstur saat impor hingga 512 piksel.

## Kredit dan naskah narasi

Keempat narasi menggunakan suara laki-laki sintetis M1 dari [Supertonic 3 buatan Supertone](https://huggingface.co/Supertone/supertonic-3), dengan bahasa Indonesia dipilih saat pembuatan audio lokal. Naskah disusun dari rujukan sejarah dan foto di atas. Audio sintetis diolah dengan penyaringan frekuensi rendah, penyesuaian volume, dan jeda pendek untuk demo pendidikan ini. Aplikasi memutar WAV lokal dan tidak memerlukan layanan suara.

- **Aula** — Perhatikan tugu di depan Aula Fakultas Teknik. Pada dua puluh sembilan November dua ribu dua puluh satu, warga kampus berkumpul di sini. Di aula inilah buku Sejarah Fakultas Teknik Untirta diluncurkan.
- **Dekanat** — Coba lihat tangga di balik kaca biru itu. Pada dua puluh Maret dua ribu tujuh belas, Menteri Muhammad Nasir meresmikan Gedung Dekanat Fakultas Teknik Untirta.
- **CoE** — Kedua gedung pusat industri petrokimia ini punya cerita lain. Pada tahun dua ribu lima belas, proposal pendidikan dokter menyebut ruang kuliah di gedung satu, dan laboratorium di gedung dua.
- **Letter U** — Perhatikan deretan palem di halaman gedung Letter U. Selasar terbuka menghubungkan ruang kelas di tiga lantai. Pada Januari dua ribu dua puluh, staf kampus mengikuti pelatihan di laboratorium komputer gedung ini.

Untuk mengganti suara dengan rekaman tim, ganti isi WAV di `Assets/Historia/Audio` dan pertahankan berkas `.meta`. Urutan klip pada `HistoriaPage` di scene Eksplorasi adalah Aula, Dekanat, CoE, lalu Letter U.
