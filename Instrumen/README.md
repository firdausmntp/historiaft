# HISTORIA FT • Panduan pengujian kelompok 4

**Untuk peneliti.** Bagikan hanya tautan responden. Kunci jawaban ada di bagian bawah panduan ini. Tiga berkas TXT tidak memuat kunci.

| Urutan sesi | Bahan | Waktu anjuran |
|---|---|---|
| 1 | [Tes awal](01-Pre-test.txt) · 12 pilihan ganda | 6–8 menit |
| 2 | Eksplorasi HISTORIA FT dengan tugas di bawah | 10–15 menit |
| 3 | [SUS](02-SUS.txt) · 10 pernyataan berskala 1–5 | 2–3 menit |
| 4 | [Tes akhir](03-Post-test.txt) · 12 pilihan ganda | 6–8 menit |

## Membuat tiga Google Forms

**Otomatis.** Buat proyek kosong di [Google Apps Script](https://script.google.com/), salin seluruh isi [Buat-Form.gs](Buat-Form.gs) ke editor, simpan, pilih fungsi `buatDrafHistoriaFT`, dan jalankan sekali. Tinjau permintaan akses Google Forms. Buka tiga tautan edit dari log eksekusi. Setiap eksekusi membuat tiga draf baru. Skrip tidak menerbitkan, mengirim, atau merekam jawaban. Periksa akses responden dan uji pratinjau sebelum menerbitkan sendiri. Lihat [pembuatan formulir dengan status publikasi](https://developers.google.com/apps-script/reference/forms/form-app) dan [pengaturan skala](https://developers.google.com/apps-script/reference/forms/scale-item).

**Manual.** Buat formulir biasa untuk setiap TXT. Pakai baris pertama sebagai judul dan dua paragraf pembuka sebagai deskripsi. Sertakan juga petunjuk skala pada SUS.

1. Tambahkan satu kotak centang wajib berjudul “Persetujuan peserta” dengan satu opsi persetujuan sesuai TXT. Jika peserta menolak, ia dapat menutup formulir tanpa mengirim respons.
2. Tambahkan kode sebagai jawaban singkat wajib. Gunakan validasi pola `^HF-[A-Z0-9]{4}$`. Bagikan satu kode acak unik per peserta, misalnya `HF-K7Q2`. Hindari nama, tanggal lahir, dan potongan NIM.
3. Masukkan tiap soal sebagai pilihan ganda wajib. Salin empat opsi beserta huruf A–D. Untuk SUS, masukkan tiap pernyataan sebagai **skala linear 1 sampai 5**, ujung kiri “Sangat tidak setuju”, ujung kanan “Sangat setuju”.
4. Pertahankan urutan pertanyaan dan pilihan. Matikan pengumpulan email, tampilan ringkasan respons, dan pengacakan. Gunakan mode formulir biasa supaya kunci dan skor tidak terlihat selama sesi.

## Tugas yang dibacakan setelah tes awal

> Pindai foto Aula dan Dekanat secara bergantian. Pada setiap gedung, putar dan perbesar miniatur, pilih satu titik detail, lalu bandingkan foto dengan model. Buka kartu Sejarah dan putar narasinya. Gunakan mode Tanpa AR untuk mengamati CoE dan Letter U dengan langkah yang sama. Ikuti Tur Sejarah dari awal sampai akhir. Setelah selesai, tutup aplikasi dan beri tahu pendamping.

Gunakan versi aplikasi dan durasi yang sama untuk semua peserta. Siapkan [marker](../Markers/) sebelum sesi. Arahkan peserta melewati kuis bawaan karena penjelasan jawabannya dapat membocorkan materi tes. Catat jika pelacakan gagal atau peserta membutuhkan bantuan. Berikan SUS segera setelah eksplorasi sebelum diskusi, lalu tes akhir. Bahas jawabannya setelah semua peserta menyelesaikan tes.

Jelaskan kontak peneliti, penyimpanan data dan jangka penyimpanan sesuai rencana kelompok sebelum sesi. Simpan respons di lokasi terbatas, terpisah dari Git. Pastikan peserta mengetahui bahwa mereka boleh tidak ikut. Cek lebih dahulu persyaratan penelitian kampus yang berlaku.

## Kunci dan kisi-kisi khusus tim

| No. | Materi yang dipasangkan | Awal | Akhir |
|---|---|:---:|:---:|
| 1 | Tempat kuliah angkatan perintis | B | C |
| 2 | Dies Natalis ke-37 di Aula | D | A |
| 3 | Layanan Dekanat | A | D |
| 4 | Pusat petrokimia | C | B |
| 5 | Pelatihan di Letter U | B | C |
| 6 | Lokakarya Kedokteran di CoE | C | A |
| 7 | Pendirian sekolah dan pembentukan FT | D | B |
| 8 | Persiapan dan penetapan status negeri | A | D |
| 9 | Kerja sama, pemindahan, dan pembangunan CoE | C | A |
| 10 | Tahap awal dan peresmian Dekanat | A | D |
| 11 | Urutan kegiatan 2019–2021 | D | B |
| 12 | Perubahan kampus 2013–2020 | B | C |

Dasar materi adalah [linimasa dan kartu gedung di aplikasi](../Assets/Historia/Scripts/HistoriaPage.cs) serta [riwayat beserta rujukan kampus](../HISTORIA-FT.md). Soal 1–6 mengukur hubungan tempat dan peristiwa. Soal 7–12 mencakup tahun, urutan, dan hubungan sebelum atau sesudah. Keduanya menguji pengetahuan melalui teks. Tes ini belum mengukur pengenalan visual gedung dari foto baru.

Setiap jawaban benar bernilai satu. Hitung setiap bagian secara terpisah dengan rumus jumlah benar × 100 / 6. Jika perlu, skor gabungan adalah jumlah benar × 100 / 12. Simpan angka penuh dan bulatkan hanya saat melaporkan. Soal awal dan akhir memiliki cakupan yang dipasangkan. Kesetaraan kesulitan keduanya belum diuji. Minta penelaah materi memeriksa kunci dan lakukan uji coba kecil sebelum pengambilan data.

## Menghitung di Google Sheets

Gunakan satu tab respons per formulir. Pastikan A adalah waktu, B persetujuan, C kode, D dan seterusnya jawaban dalam urutan asli. Jika susunan berbeda, sesuaikan referensi kolom. Tempel rumus satu per satu di baris 2 dan tarik ke bawah. Rumus menggunakan pemisah argumen titik koma. Untuk lokal yang memakai koma, ganti semua titik koma dalam rumus dengan koma.

**Tes awal** · P2 untuk gedung dan peristiwa, Q2 untuk urutan waktu.

```text
=IF(COUNTA(D2:O2)=12;((LEFT(D2;1)="B")+(LEFT(E2;1)="D")+(LEFT(F2;1)="A")+(LEFT(G2;1)="C")+(LEFT(H2;1)="B")+(LEFT(I2;1)="C"))*100/6;"")
=IF(COUNTA(D2:O2)=12;((LEFT(J2;1)="D")+(LEFT(K2;1)="A")+(LEFT(L2;1)="C")+(LEFT(M2;1)="A")+(LEFT(N2;1)="D")+(LEFT(O2;1)="B"))*100/6;"")
```

**Tes akhir** · P2 dan Q2 dengan susunan serupa.

```text
=IF(COUNTA(D2:O2)=12;((LEFT(D2;1)="C")+(LEFT(E2;1)="A")+(LEFT(F2;1)="D")+(LEFT(G2;1)="B")+(LEFT(H2;1)="C")+(LEFT(I2;1)="A"))*100/6;"")
=IF(COUNTA(D2:O2)=12;((LEFT(J2;1)="B")+(LEFT(K2;1)="D")+(LEFT(L2;1)="A")+(LEFT(M2;1)="D")+(LEFT(N2;1)="B")+(LEFT(O2;1)="C"))*100/6;"")
```

**SUS** · N2 pada tab SUS, jawaban angka 1–5 pada D2 sampai M2.

```text
=IF(COUNT(D2:M2)=10;((D2-1)+(5-E2)+(F2-1)+(5-G2)+(H2-1)+(5-I2)+(J2-1)+(5-K2)+(L2-1)+(5-M2))*5/2;"")
```

Setiap butir ganjil menyumbang nilai jawaban dikurangi 1. Setiap butir genap menyumbang 5 dikurangi nilai jawaban. Jumlah kontribusi dikalikan 2,5. Skor SUS berkisar 0–100 dan menggambarkan persepsi kemudahan penggunaan. Jangan menuliskannya sebagai persentase keberhasilan atau skor sejarah. Untuk memeriksa rumus, semua jawaban 3 harus menghasilkan 50. Pola 5, 1 berulang lima kali menghasilkan 100 dan pola 1, 5 menghasilkan 0. [Brooke, 1996, bagian Scoring SUS](https://digital.ahrq.gov/sites/default/files/docs/survey/systemusabilityscale%2528sus%2529_comp%255B1%255D.pdf)

## Memindahkan hasil ke jurnal

- **M2–M3.** Isi peserta, cara rekrutmen, instrumen, skala, prosedur dan durasi aktual di [HISTORIA-FT.typ](../HISTORIA-FT.typ). Butir SUS di sini merupakan redaksi Indonesia yang disesuaikan dengan aplikasi. Belum ada uji validitas atau reliabilitas khusus untuk redaksi ini. Untuk mengutip adaptasi Indonesia, bandingkan dengan [Sharfina dan Santoso, 2016](https://doi.org/10.1109/ICACSIS.2016.7872776). Laporkan penyesuaian redaksi yang dilakukan.
- **H3.** Cocokkan kode peserta pada kedua tes, bukan urutan baris. Periksa kode ganda dan respons tidak lengkap. Laporkan berapa respons yang dikeluarkan beserta alasannya. Untuk tiap bagian, gunakan hanya pasangan lengkap dan unik. Hitung jumlah pasangan, rerata awal, rerata akhir, serta rerata selisih akhir dikurangi awal. Jangan mengganti respons kosong dengan nol. Perubahan skor tanpa kelompok pembanding belum dapat membuktikan bahwa AR menjadi penyebabnya.
- **H4.** Untuk respons SUS lengkap dan unik, laporkan jumlah respons valid, rerata, dan simpangan baku sampel. Pada kolom skor yang telah dibersihkan gunakan `=COUNT(N2:N)`, `=AVERAGE(N2:N)`, dan `=STDEV.S(N2:N)` untuk sedikitnya dua respons. Hitung jumlah respons SUS secara terpisah dari jumlah pasangan tes.
- **H1, H2 dan H5.** Pengujian fungsi, pengukuran deteksi marker dan penelaahan materi memerlukan catatan sendiri. Ketiga formulir ini tidak menggantikan ketiganya.
