// Google Apps Script (V8). Dijalankan sendiri oleh peneliti di script.google.com.
// Satu kali eksekusi membuat tiga DRAF BARU di Drive. Tidak mengirim atau membagikan formulir.
// Gunakan formulir biasa agar skor dan kunci tidak bocor. Lihat README.md untuk skoring.
function buatDrafHistoriaFT() {
  const pembuka = "Kelompok 4 Sistem Multimedia mempelajari penggunaan HISTORIA FT untuk mengenalkan sejarah Fakultas Teknik Universitas Sultan Ageng Tirtayasa. Keikutsertaan bersifat sukarela. Anda dapat berhenti sebelum mengirim tanpa konsekuensi akademik. Tim akan memasangkan jawaban melalui kode acak dan melaporkan hasil secara kelompok untuk tugas akhir dan naskah penelitian. Jangan cantumkan nama, NIM, atau alamat email. Silakan tanyakan hal yang belum jelas kepada pendamping. Jika tidak bersedia, tutup formulir tanpa mengirim.";
  const formulir = [
    {
      "title": "HISTORIA FT | Tes awal sejarah FT Untirta",
      "guide": "Kerjakan sebelum membuka HISTORIA FT. Pilih satu jawaban yang paling tepat untuk setiap soal tanpa bantuan orang lain, aplikasi, atau internet. Perkiraan waktu 6–8 menit.",
      "after": "Terima kasih. Simpan kode Anda dan ikuti instruksi pendamping untuk mencoba HISTORIA FT.",
      "questions": [
        [
          "Ke mana mahasiswa angkatan awal Sekolah Tinggi Teknologi di Cilegon datang untuk mengikuti perkuliahan akhir pekan?",
          "Ke aula kantor pemerintah kota",
          "Ke pusat pelatihan PT Krakatau Steel",
          "Ke laboratorium industri petrokimia",
          "Ke ruang rapat pengelola pelabuhan"
        ],
        [
          "Apa yang diluncurkan di Aula FT saat penutupan Dies Natalis ke-37?",
          "Peta perluasan kampus",
          "Modul pendidikan dokter",
          "Program pelatihan industri",
          "Buku sejarah fakultas"
        ],
        [
          "Saat peresmian Gedung Dekanat, layanan apa yang direncanakan berlangsung di sana?",
          "Layanan akademik dan administrasi",
          "Pelatihan operator pabrik",
          "Layanan pemeriksaan kesehatan",
          "Pengujian bahan baku industri"
        ],
        [
          "Bidang industri apa yang menjadi fokus pendidikan dan riset pusat unggulan (CoE) di Kampus Cilegon?",
          "Baja",
          "Tekstil",
          "Petrokimia",
          "Otomotif"
        ],
        [
          "Di mana tenaga kependidikan FT berlatih menggunakan Word dan Excel pada Januari 2020?",
          "Ruang rapat Dekanat",
          "Laboratorium komputer Letter U",
          "Ruang pelatihan CoE",
          "Aula fakultas"
        ],
        [
          "Apa yang disiapkan dosen Program Studi Kedokteran dalam lokakarya di kompleks CoE pada 2019?",
          "Pedoman praktik rumah sakit",
          "Rencana pembangunan klinik",
          "Modul untuk dua semester pertama",
          "Panduan penerimaan mahasiswa baru"
        ],
        [
          "Peristiwa mana yang terjadi lebih dahulu daripada pembentukan Fakultas Teknik pada 1984?",
          "Peresmian Gedung Dekanat",
          "Penetapan Untirta sebagai perguruan tinggi negeri",
          "Pemindahan CoE ke Cilegon",
          "Pendirian Sekolah Tinggi Teknologi di Cilegon"
        ],
        [
          "Tahap persiapan pendirian universitas negeri dimulai pada 1999. Kapan Untirta resmi ditetapkan sebagai perguruan tinggi negeri?",
          "2001",
          "2003",
          "2000",
          "2002"
        ],
        [
          "Manakah urutan yang sesuai dengan riwayat CoE di Cilegon, dari awal ke akhir?",
          "Gedung selesai → kerja sama disepakati → CoE pindah",
          "CoE pindah → gedung selesai → kerja sama disepakati",
          "Kerja sama disepakati → CoE pindah → gedung selesai",
          "Kerja sama disepakati → gedung selesai → CoE pindah"
        ],
        [
          "Tahap awal pembangunan Dekanat selesai pada 2015. Peristiwa apa yang tercatat pada 2017?",
          "Peresmian gedung",
          "Alokasi anggaran tahap kedua",
          "Pemindahan CoE ke Cilegon",
          "Pelatihan aplikasi perkantoran"
        ],
        [
          "Kegiatan mana yang berlangsung setelah lokakarya penyusunan modul kedokteran tetapi sebelum peluncuran buku sejarah FT?",
          "Peresmian Dekanat",
          "Penyelesaian gedung CoE",
          "Pembentukan Fakultas Teknik",
          "Pelatihan Word dan Excel bagi tenaga kependidikan"
        ],
        [
          "Manakah urutan perkembangan kampus dari peristiwa paling awal ke paling akhir?",
          "Peresmian Dekanat → CoE pindah → pelatihan aplikasi perkantoran",
          "CoE pindah → peresmian Dekanat → pelatihan aplikasi perkantoran",
          "Pelatihan aplikasi perkantoran → CoE pindah → peresmian Dekanat",
          "CoE pindah → pelatihan aplikasi perkantoran → peresmian Dekanat"
        ]
      ]
    },
    {
      "title": "HISTORIA FT | Kuesioner kemudahan penggunaan (SUS)",
      "guide": "Isi segera setelah mencoba HISTORIA FT, sebelum mendiskusikan pengalaman Anda. Pilih angka yang paling sesuai dengan kesan pertama Anda pada setiap pernyataan. Tidak ada jawaban benar atau salah. Perkiraan waktu 2–3 menit.\n\n1 = Sangat tidak setuju\n2 = Tidak setuju\n3 = Netral\n4 = Setuju\n5 = Sangat setuju",
      "after": "Terima kasih. Gunakan kode yang sama untuk mengikuti tes akhir.",
      "scale": true,
      "questions": [
        [
          "Saya ingin sering menggunakan HISTORIA FT."
        ],
        [
          "Menurut saya, HISTORIA FT lebih rumit daripada yang seharusnya."
        ],
        [
          "Saya merasa mudah menggunakan HISTORIA FT."
        ],
        [
          "Saya merasa perlu bantuan orang yang menguasai teknologi untuk menggunakan HISTORIA FT."
        ],
        [
          "Menurut saya, berbagai fitur HISTORIA FT bekerja dengan baik sebagai satu kesatuan."
        ],
        [
          "Saya menjumpai banyak hal yang tidak konsisten saat menggunakan HISTORIA FT."
        ],
        [
          "Saya membayangkan kebanyakan orang dapat mempelajari cara menggunakan HISTORIA FT dengan cepat."
        ],
        [
          "Saya merasa penggunaan HISTORIA FT merepotkan."
        ],
        [
          "Saya percaya diri saat menggunakan HISTORIA FT."
        ],
        [
          "Saya perlu mempelajari banyak hal terlebih dahulu sebelum bisa mulai menggunakan HISTORIA FT."
        ]
      ]
    },
    {
      "title": "HISTORIA FT | Tes akhir sejarah FT Untirta",
      "guide": "Kerjakan setelah mencoba HISTORIA FT. Tutup aplikasi. Pilih satu jawaban yang paling tepat untuk setiap soal tanpa melihat catatan atau mencari jawaban. Perkiraan waktu 6–8 menit.",
      "after": "Terima kasih. Silakan beri tahu pendamping bahwa Anda sudah selesai.",
      "questions": [
        [
          "Pusat pelatihan milik perusahaan mana yang menjadi tempat kuliah akhir pekan angkatan pertama Sekolah Tinggi Teknologi di Cilegon?",
          "PT Pupuk Kujang",
          "PT Semen Gresik",
          "PT Krakatau Steel",
          "PT Industri Telekomunikasi Indonesia"
        ],
        [
          "Di lokasi manakah buku Sejarah Fakultas Teknik Untirta diluncurkan dalam perayaan ulang tahun fakultas?",
          "Aula FT",
          "Gedung Letter U",
          "Gedung Dekanat",
          "Kompleks CoE"
        ],
        [
          "Gedung mana yang pada peresmiannya diperkenalkan sebagai tempat layanan akademik dan administrasi fakultas?",
          "Gedung Letter U",
          "Kompleks CoE",
          "Aula FT",
          "Gedung Dekanat"
        ],
        [
          "Fasilitas mana yang dikembangkan untuk mendukung pelatihan dan penelitian industri petrokimia di Kampus Cilegon?",
          "Laboratorium komputer Letter U",
          "Kompleks CoE",
          "Ruang pertemuan Dekanat",
          "Aula FT"
        ],
        [
          "Kegiatan apa yang diikuti tenaga kependidikan di laboratorium komputer Letter U pada Januari 2020?",
          "Pelatihan pemodelan bangunan",
          "Pelatihan keselamatan kerja",
          "Pelatihan pengolahan dokumen dan lembar kerja",
          "Pelatihan pengelolaan jaringan"
        ],
        [
          "Di mana dosen Kedokteran Untirta mengadakan lokakarya untuk menyiapkan modul semester pertama dan kedua pada 2019?",
          "Kompleks CoE Cilegon",
          "Ruang rapat Dekanat FT",
          "Aula FT Cilegon",
          "Laboratorium komputer Letter U"
        ],
        [
          "Apa yang terjadi dua tahun setelah pendirian Sekolah Tinggi Teknologi di Cilegon pada 1982?",
          "Untirta ditetapkan sebagai perguruan tinggi negeri",
          "Penggabungan sekolah dengan Universitas Tirtayasa Banten melahirkan FT",
          "CoE mulai berkegiatan di Kampus Cilegon",
          "Gedung Dekanat diresmikan"
        ],
        [
          "Untirta resmi menjadi perguruan tinggi negeri pada 2001. Pada tahun berapa tahap persiapannya dimulai?",
          "1996",
          "1998",
          "2000",
          "1999"
        ],
        [
          "Tahap apa yang berlangsung setelah kesepakatan kerja sama petrokimia pada 2012 dan sebelum gedung CoE selesai pada 2014?",
          "CoE pindah ke Kampus Cilegon",
          "Gedung Dekanat diresmikan",
          "Lokakarya modul kedokteran diselenggarakan",
          "Buku sejarah FT diluncurkan"
        ],
        [
          "Gedung Dekanat diresmikan pada 2017. Kapan tahap awal pembangunan gedung tersebut selesai?",
          "Akhir 2013",
          "Akhir 2016",
          "Akhir 2014",
          "Akhir 2015"
        ],
        [
          "Manakah urutan kegiatan warga kampus dari yang paling awal?",
          "Pelatihan Word dan Excel → lokakarya modul → peluncuran buku",
          "Lokakarya modul → pelatihan Word dan Excel → peluncuran buku",
          "Peluncuran buku → pelatihan Word dan Excel → lokakarya modul",
          "Lokakarya modul → peluncuran buku → pelatihan Word dan Excel"
        ],
        [
          "Apa yang terjadi setelah CoE pindah ke Cilegon tetapi sebelum pelatihan aplikasi perkantoran untuk tenaga kependidikan pada Januari 2020?",
          "Pembentukan Fakultas Teknik",
          "Peluncuran buku sejarah FT",
          "Peresmian Gedung Dekanat",
          "Penetapan Untirta sebagai perguruan tinggi negeri"
        ]
      ]
    }
  ];
  const validasi = FormApp.createTextValidation()
    .requireTextMatchesPattern('^HF-[A-Z0-9]{4}$')
    .setHelpText("Masukkan kode dari pendamping. Gunakan HF- diikuti empat huruf kapital atau angka.")
    .build();

  for (const f of formulir) {
    const form = FormApp.create(f.title, false);
    console.log(f.title + ' — ' + form.getEditUrl());
    form.setDescription(pembuka + '\n\n' + f.guide)
      .setCollectEmail(false)
      .setIsQuiz(false)
      .setPublishingSummary(false)
      .setAllowResponseEdits(false)
      .setShowLinkToRespondAgain(false)
      .setShuffleQuestions(false)
      .setConfirmationMessage(f.after);
    form.addCheckboxItem().setTitle('Persetujuan peserta')
      .setChoiceValues(["Saya memahami penjelasan di atas dan bersedia berpartisipasi."]).setRequired(true);
    form.addTextItem().setTitle("Kode peserta (gunakan kode yang sama pada ketiga formulir)")
      .setHelpText("Masukkan kode dari pendamping. Gunakan HF- diikuti empat huruf kapital atau angka.")
      .setValidation(validasi).setRequired(true);
    f.questions.forEach(([soal, ...opsi], i) => {
      const judul = (i + 1) + '. ' + soal;
      if (f.scale) {
        form.addScaleItem().setTitle(judul).setBounds(1, 5)
          .setLabels('Sangat tidak setuju', 'Sangat setuju').setRequired(true);
      } else {
        form.addMultipleChoiceItem().setTitle(judul)
          .setChoiceValues(opsi.map((v, j) => 'ABCD'[j] + '. ' + v))
          .setRequired(true);
      }
    });
  }
}
