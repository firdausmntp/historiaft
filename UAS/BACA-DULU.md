# HISTORIA FT · Demo UAS Kelompok 4

Buka proyek dengan Unity 6000.0.85f2. Paket demo menggunakan **satu scene AR, dua target dan dua interaksi utama**. Menu, panduan dan tur merupakan scene pendukung.

## Menjalankan sumber

1. Ekstrak ZIP lengkap ke direktori yang bisa ditulis. Ambil Vuforia Engine untuk Unity versi 11.4.4 dari [portal resmi Vuforia](https://developer.vuforia.com/downloads/sdk) atau salin paket dari instalasi proyek milik kelompok. Simpan arsip asli sebagai `Packages/com.ptc.vuforia.engine-11.4.4.tgz` sebelum membuka proyek. Manifest Unity merujuk langsung ke berkas lokal ini. SDK dan kunci pribadi tidak disertakan dalam ZIP untuk Drive.
2. Buka folder yang memuat Assets, Packages dan ProjectSettings melalui Unity Hub. Tunggu hingga dependensi selesai diimpor. Masukkan App License Key milik penguji di Window → Vuforia Configuration. Jangan membagikan berkas konfigurasi berisi kunci.
3. Untuk webcam, pilih kamera yang tersedia pada konfigurasi Play Mode Vuforia dan izinkan akses kamera. Untuk Android, pasang Android Build Support beserta SDK, NDK dan OpenJDK.
4. Buka `Assets/Scenes/MenuUtama.unity`, jalankan aplikasi dan pilih **Pindai Marker → Buka Kamera**. Gunakan PDF dalam folder Markers pada A4 skala 100%. Tampilkan satu gambar penuh dalam bingkai.
5. Setelah foto dikenali, model menampilkan fasad. Pilih **Depan**, **Kiri**, **Kanan**, **Belakang** atau **Atas** untuk memusatkan model pada sisi pilihan dengan skala 100%.
6. Seret satu jari atau tombol kiri mouse ke samping untuk memutar dan ke atas atau bawah untuk memiringkan. Ketuk Geser untuk memindahkan model dengan satu jari. Pilih Putar untuk kembali. Perbesar dengan dua jari atau roda mouse. Untuk berganti model, keluarkan marker pertama lalu hadirkan marker kedua.

Untuk membandingkan detail dan foto, ketuk **B** pada tampak depan Dekanat lalu **Lihat foto**. Usap foto ke samping untuk melihat dokumentasi lain. Kembali ke **Model 3D** dan ketuk area kosong untuk menutup detail.

Di halaman **Pindai Marker**, Paspor kampus menampilkan dua stempel. Pilih ikon Aula atau Dekanat untuk melihat foto marker. Setelah kamera mengenali foto, miniatur muncul bertahap dan kunjungan tersimpan di perangkat. Setelah animasi, beri waktu sekitar 14 detik untuk mendengar cerita. Suara dapat dijeda atau diulang. Pengaturan narasi otomatis berada di bawah **Buka Kamera**. Untuk meninjau stempel, buka lagi **Menu utama → Pindai Marker**. Kredit dan naskah audio tersedia di [Rujukan.md](Rujukan.md).

## Isi demo

| Indeks | Foto | Lebar fisik | Model |
| --- | --- | --- | --- |
| 0 | aula.png | 18 cm | Aula FT |
| 1 | dekanat.jpg | 11,25 cm | Dekanat FT |

Di scene Eksplorasi, `HistoriaScan` mendaftarkan foto ke Vuforia dan mengikuti perubahan pelacakan. `HistoriaPage` memilih konten berdasarkan indeks. `CampusView` menampilkan dan menggerakkan model. Kedua prefab menggunakan [bangku dan lampu dari KayKit](Design/KayKit/README.md). CoE dan Letter U tersedia dalam tur, galeri dan mode tanpa kamera.

Informasi sumber sejarah dan dokumentasi terdapat di [Rujukan.md](Rujukan.md).
