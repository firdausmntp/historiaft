# HISTORIA FT

Buka `Assets/Scenes/MenuUtama.unity` di Unity 6000.0.85f2 dan tekan Play. Gunakan rasio 9:16 di Game View untuk pratinjau ponsel.

## Alur pengunjung

1. **Menu Utama** menampilkan miniatur aula. Pengunjung dapat memutarnya, mengganti bangunan dengan panah, atau langsung membuka panduan pemindaian.
2. **Mulai Tur** membawa pengunjung ke sebelas momen sejarah FT dari 1982 hingga 2026. Gunakan Lanjut atau Sebelumnya untuk berpindah tahun. **Buka sumber Untirta** membuka rujukan bab di peramban dan memerlukan internet. Teks tur bisa dibaca secara luring. Miniatur menggambarkan kampus masa kini sebagai ilustrasi lokasi.
3. **Pindai Marker** memperlihatkan [foto aula](Assets/Historia/Photos/aula.png). Buka foto di layar lain atau cetak dengan lebar 18 cm tanpa memotong gambar. Letakkan mendatar. Pilih Buka Kamera dan arahkan ke seluruh bidang foto.
4. **Eksplorasi** menampilkan miniatur di atas foto ketika Vuforia mengenali target. Jika target hilang, arahkan kamera kembali. Satu marker berlaku untuk keempat pilihan bangunan. Pakai panah untuk berganti antara aula, dekanat, CoE Petrokimia, dan Gedung Letter U. Geser untuk memutar, cubit untuk mengubah ukuran, atau gunakan kontrol zoom. Pilih Foto untuk melihat dokumentasi dan Sejarah untuk membaca kisah bangunan yang dipilih.
5. **Tanpa AR** membuka penampil yang sama dengan kamera virtual. **Menu utama** mengakhiri eksplorasi.

### Kontrol model 3D

Di **Eksplorasi → Model 3D**, pilih **Layar penuh** untuk menyembunyikan kartu informasi. Tekan **Kembali** untuk menampilkan kartu lagi tanpa kehilangan sudut pandang. Gunakan **Atur ulang** untuk memusatkan model dan mengembalikan ukurannya ke 100%.

| Tujuan | Ponsel | Mouse di Unity |
| --- | --- | --- |
| Memutar | Geser satu jari | Seret dengan tombol kiri |
| Memindahkan | Geser dua jari searah | Seret dengan tombol kanan |
| Mengubah ukuran | Cubit atau renggangkan dua jari | Putar roda mouse |

Mulai gerakan di area model. Tombol **+** dan **−** mengubah ukuran dalam rentang 65–500%. Pada mode AR, gerakan mengikuti bidang marker. Arahkan kembali kamera ke marker yang sama jika pelacakan terputus.

## Persiapan AR

Untuk membuat APK uji, APK bertanda tangan, atau AAB melalui GitHub Actions, ikuti [panduan build Android](ci/README.md).

Target ponsel adalah Android 10 (API 29) atau lebih baru, prosesor ARM64, dan OpenGL ES 3. Proyek menggunakan IL2CPP. Lihat [dukungan perangkat Vuforia](https://developer.vuforia.com/library/vuforia-engine/platform-support/supported-versions/).

Masukkan App License Key milik proyek melalui Window → Vuforia Configuration. Aplikasi membuat Image Target dari tekstur aula saat Vuforia siap. Pertahankan Read/Write pada tekstur tersebut. Untuk build Android, pasang Android Build Support beserta SDK, NDK, dan OpenJDK pada versi Unity yang digunakan.

## Sejarah Fakultas Teknik Untirta

| Tahun | Peristiwa | Sumber |
| --- | --- | --- |
| 1982 | PT Krakatau Steel mendirikan Sekolah Tinggi Teknologi (STT) di Cilegon. Para perintis ingin membuka kesempatan bagi anak muda Banten untuk bekerja di industri sekitar Cilegon, Merak, dan Anyer. Pada masa awal, mahasiswa memakai ruang diklat perusahaan pada akhir pekan. | [Profil FT](https://ft.untirta.ac.id/2024/01/17/profil-fakultas-teknik-untirta/) dan [kesaksian dekan pertama][perintis] |
| 1984 | STT bergabung dengan Universitas Tirtayasa Banten dan menjadi Fakultas Teknik. Tahun inilah yang menjadi dasar penghitungan usia fakultas. | [Sejarah FT][profil] dan [Dies Natalis ke-42][perintis] |
| 1999 | Keppres Nomor 130 tanggal 13 Oktober memulai persiapan pendirian Universitas Negeri Sultan Ageng Tirtayasa. | [Profil FT][profil] |
| 2001 | Keppres Nomor 32 menetapkan Universitas Sultan Ageng Tirtayasa sebagai perguruan tinggi negeri. | [Profil FT][profil] |
| 2013 | Pada 27 Februari, Center of Excellence Industri Petrokimia pindah ke kampus Cilegon. Pengelolaan gedung dimulai pada 20 November 2014. Pada 2017, fakultas dan universitas menetapkan tim pengelola. | [Riwayat CoE Petrokimia](https://ft.untirta.ac.id/layanan/center-of-excellence-petrokimia/) |
| 2015 | RIP Untirta mencatat penyelesaian gedung perkantoran FT seluas sekitar 3.000 m² pada akhir 2015. Ada tahap lanjutan pada tahun berikutnya. | [RIP Untirta 2001–2025, halaman cetak 52, gambar 7.4](https://www.untirta.ac.id/wp-content/uploads/simple-file-list/Dokumen-Kampus/06-RIP-Untirta-2001-2025.pdf#page=59) |
| 2016 | Proyek pembangunan dekanat tahap kedua mendapat pembiayaan Rp14,8 miliar dari APBN Perubahan 2016 untuk memenuhi kebutuhan fasilitas akademik dan administrasi. Nilai ini khusus untuk tahap kedua. | [Muhamad Ridwan, skripsi FT Untirta, 2017](https://eprints.untirta.ac.id/3060/) |
| 2017 | Menristekdikti Muhammad Nasir meresmikan Gedung Dekanat pada 20 Maret. Saat peresmian, rektor menjelaskan rencana penggunaan gedung untuk layanan akademik, administrasi, auditorium, dan laboratorium bahasa. | [Berita peresmian FT](https://ft.untirta.ac.id/2017/03/20/peresmian-gedung-dekanat-ft-untirta/) |
| 2020 | Pada 30 Januari, tenaga kependidikan FT mengikuti pelatihan Microsoft Word dan Excel di laboratorium komputer Gedung Letter U. Tanggal ini mendokumentasikan pemanfaatan gedung. | [Arsip pelatihan FT](https://ft.untirta.ac.id/2020/01/30/para-tendik-ft-untirta-ikuti-pelatihan-aplikasi-ms-office/) |
| 2021 | Pada 29 November, sivitas akademika merayakan Dies Natalis ke-37 di aula kampus Cilegon. Dalam acara penutupan, fakultas meluncurkan buku perdana *Sejarah Fakultas Teknik Untirta*. | [Dies Natalis ke-37](https://ft.untirta.ac.id/2021/11/29/dies-natalis-ke-37-fakultas-teknik-untirta/) |
| 2026 | Pada Dies Natalis ke-42, dekan pertama Ir. Djoko Subagyo menceritakan kembali peran Direktur Utama PT Krakatau Steel Tungki Ariwibowo dalam pemberian izin pemanfaatan lahan kampus. | [Cerita para pendiri][perintis] |

[profil]: https://ft.untirta.ac.id/2024/01/17/profil-fakultas-teknik-untirta/
[perintis]: https://ft.untirta.ac.id/2026/11/28/dies-natalis-ke-42-ft-untirta-mengenang-perjuangan-para-pendiri-memperkuat-sinergi-dan-meneguhkan-komitmen-masa-depan/

## Gedung dalam tur

**Dekanat dan aula** memperkenalkan dua bagian perjalanan FT. Pengunjung bisa menghubungkan pembangunan dekanat dengan bertambahnya kebutuhan ruang dan menghubungkan aula dengan peluncuran buku sejarah. [Studi Soelarso dan Baehaki](https://ojs.unud.ac.id/index.php/jsn/article/download/32917/19903#page=1) membahas desain awal tiga lantai dan analisis penambahan tiga lantai pada dekanat. Jumlah lantai dalam analisis struktur perlu dibedakan dari kondisi akhir bangunan.

| Gedung | Cerita yang bisa disampaikan | Tampilan di aplikasi |
| --- | --- | --- |
| CoE Industri Petrokimia | [Kerja sama Untirta dan Kementerian Perindustrian](https://coe.untirta.ac.id/profil/sejarah-coe/) menghubungkan pendidikan teknik dengan industri di Cilegon. Perpindahan pusat ke kampus pada 2013 dan awal pengelolaan gedung pada 2014 adalah dua peristiwa berbeda. | Bab 2013 menampilkan ilustrasi kompleks CoE-1 dan CoE-2. Galeri berisi denah serta tautan ke arsip foto Untirta. |
| Letter U | [Arsip FT tanggal 30 Januari 2020](https://ft.untirta.ac.id/2020/01/30/para-tendik-ft-untirta-ikuti-pelatihan-aplikasi-ms-office/) mendokumentasikan pelatihan tenaga kependidikan di laboratorium komputer. [Penelitian gedung perkuliahan](https://jurnalvokasi.ung.ac.id/jvst/index.php/jvst/article/download/38/31#page=4) juga mencatat fungsi ruang kelas dan laboratorium. | Bab 2020 menampilkan model tiga lantai dengan halaman terbuka. Galeri menampilkan foto udara dan peta kampus tahun 2012. |
| BR | [Penelitian di repositori Untirta](https://eprints.untirta.ac.id/28793/) mengidentifikasi BR dan Letter U sebagai gedung perkuliahan. | Belum disertakan sebagai model tersendiri. |

Tahun pembangunan Letter U dan BR serta kepanjangan BR belum terverifikasi. Tahun kegiatan dan tahun publikasi riset tidak dapat dijadikan tahun pembangunan.

## Acuan visual

**CoE Petrokimia.** [Gambar 7.2 dalam RIP Untirta](https://www.untirta.ac.id/wp-content/uploads/simple-file-list/Dokumen-Kampus/06-RIP-Untirta-2001-2025.pdf#page=58) memuat foto CoE-1 dan CoE-2. Warna terang, atap miring, dan bidang kaca mengikuti deskripsi kedua foto yang terindeks. Denah pada halaman 91 artikel [Yadi, Dewantari, dan Fadilah](https://jurnalvokasi.ung.ac.id/jvst/index.php/jvst/article/download/38/31/254#page=3) memperlihatkan kedua bangunan. Tautan foto membuka dokumen eksternal. Galeri luring menyertakan [denah kampus](Assets/Historia/Photos/denah-coe.jpg).

**Letter U.** [Foto udara dari artikel JVST, halaman 94](https://jurnalvokasi.ung.ac.id/jvst/index.php/jvst/article/download/38/31/254#page=6) dan [peta kampus tahun 2012 milik Kurnia Nugraha](https://knugraha.wordpress.com/2012/07/28/kampus-untirta-cilegon/) membantu memperkirakan bentuk sayap bangunan. Artikel JVST menguraikan tiga lantai beserta fungsi ruang. Kedua dokumentasi tersedia di galeri dalam bentuk [foto udara](Assets/Historia/Photos/letter-u.jpg) dan [peta](Assets/Historia/Photos/kampus-2012.jpg).

Kedua miniatur adalah ilustrasi. Ukuran, fasad, penempatan papan nama, dan taman merupakan interpretasi visual. Periksa hak penggunaan gambar sumber sebelum publikasi aplikasi.

Model dekanat mengikuti foto sudut kiri depan dari pemilik proyek serta dua foto KF Map. Perhatikan tiga celah yang bergantian dengan satu ceruk lebar, bidang kaca tangga, dan bingkai merah pada sisi gedung. Kedalaman, tampak belakang, dan ukuran elemen merupakan perkiraan visual. Angka luas dalam RIP mengacu pada luas bangunan dan tidak menentukan panjang setiap sisi.
- [Foto aula dan tugu FT Untirta melalui IDN Times Banten](https://banten.idntimes.com/life/education/fakultas-jurusan-dan-akreditasi-di-untirta-c1c2-01-d37wh-0cch5l)
- [Foto dekanat dan fasad samping dari KF Map](https://kfmap.asia/university/sultan-ageng-tirtayasa-university-campus-b-17263)
- [Lambang Untirta dari LAKIP FT 2017](https://metalurgi.untirta.ac.id/wp-content/uploads/2018/11/LAKIP-FT_UNTIRTA_2017.pdf)
