#set document(title: "HISTORIA FT — Pegangan pembicara", author: "Kelompok 4")
#let navy = rgb("#102f4a")
#let rust = rgb("#994218")
#let muted = rgb("#465E71")
#set page(width: 355pt, height: 631pt, fill:rgb("#fffcf6"), margin:(x:22pt, top:42pt, bottom:41pt),
  header: [#text(size:9pt,weight:"bold",fill:navy)[HISTORIA FT] #h(1fr) #text(size:9pt,fill:muted)[Kelompok 4, Sistem Multimedia A]],
  footer: [#text(size:9pt, fill:muted)[Catatan pembicara] #h(1fr) #text(size:9pt,weight:"bold",fill:navy)[#context counter(page).display("1 / 1",both:true)]])
#set text(font:"Arial",size:15pt,fill:navy,lang:"id",hyphenate:false)
#set par(leading:5.7pt,spacing:8pt)
#let judul(sesi,jam,judul)={
  text(size:10pt,weight:"bold",fill:rust)[SLIDE #sesi #h(1fr) #jam]
  v(5pt)
  text(size:21pt,weight:"bold",judul)
  v(5pt)
}
#let aksi(body) = block(above:9pt,below:10pt,inset:(left:9pt,y:1pt),stroke:(left:1.6pt+rust),text(size:13pt,fill:rust,body))
#let gambar(n,w:100%)=align(center,image("Visual/"+n+".png",width:w))

#judul("1   /   SIRRUL","00:00–00:15","HISTORIA FT")
#gambar("Fasad",w:92%)

#aksi[Mulai dari lambang di atas pintu Aula. Beri jeda setelah pertanyaan.]

Selamat datang di HISTORIA FT. Saya Sirrul Fatih Ahdiat dari Kelompok 4, kelas A, Sistem Multimedia. Ada yang mengenali Aula Fakultas Teknik ini? Apa hubungan gedung ini dengan buku sejarah FT Untirta?

#pagebreak()

#judul("2   /   SIRRUL","00:15–00:45","Tim HISTORIA FT")
*Sirrul Fatih Ahdiat*  #h(1fr) #text(size:10pt)[3337230050]\
#text(fill:muted,size:11pt)[Lead AR Developer]

*Firdaus Satrio Utomo*  #h(1fr) #text(size:10pt)[3337230039]\
#text(fill:muted,size:11pt)[Aset 3D dan marker]

*Emejleano Rusmin Nggepo*  #h(1fr) #text(size:10pt)[3337230024]\
#text(fill:muted,size:11pt)[UI dan interaksi]

*Muhammad Zidan Heiqmatyar*  #h(1fr) #text(size:10pt)[3337230084]\
#text(fill:muted,size:11pt)[Produksi dan editing video]

*Adim Agus Sugianto*  #h(1fr) #text(size:10pt)[3337230016]\
#text(fill:muted,size:11pt)[QA dan dokumentasi]

#aksi[Tampilkan kelima kartu. Sirrul memperkenalkan tim, lalu tiap anggota mengisi suara pada bagiannya.]

Saya memimpin pengembangan AR, mengelola repositori dan menyatukan aplikasi di Unity. Firdaus menyiapkan aset tiga dimensi dan foto marker, sekaligus membantu pengembangan di Unity. Emejleano, yang biasa kami panggil Lano, menangani antarmuka dan interaksi. Zidan merekam demo dan menyunting video. Adim menguji aplikasi, menyusun bagan alur dan jurnal, serta menyiapkan dokumen pengumpulan.

#pagebreak()

#judul("3   /   SIRRUL","00:45–01:15","Apa hubungan Aula dengan buku sejarah FT?")
#gambar("Aula-sudut",w:75%)

#aksi[Tunjuk atap Aula, lalu tanggal peluncuran buku. Alihkan ke Firdaus.]

Pada 29 November 2021, dalam Dies Natalis ke-37, Fakultas Teknik meluncurkan buku sejarahnya di Aula. Kita mungkin mengenali atapnya setiap hari, tetapi belum tentu tahu apa yang pernah terjadi di dalamnya. Lewat HISTORIA FT, pengguna bisa memindai foto gedung, memutar miniaturnya, lalu membuka dokumentasi dan mendengarkan cerita tempat itu. Firdaus akan menunjukkan bahan yang kami gunakan.

#pagebreak()

#judul("4   /   FIRDAUS","01:15–01:35","Dua foto untuk dua miniatur")
#grid(columns:(1fr,1fr),gutter:5pt,gambar("Aula-sudut"),gambar("Dekanat"),[Aula, 18 cm],[Dekanat, 11,25 cm])

#aksi[Tunjukkan dua halaman PDF. Pasangkan masing-masing foto dengan model di sebelahnya.]

Halo, saya Firdaus Satrio Utomo. Di HISTORIA FT, saya menyiapkan aset 3D dan marker, sekaligus ikut membantu pengembangan di Unity. Untuk demo ini, kami menggunakan miniatur Aula dan Gedung Dekanat. Tim kami membuat ilustrasi kedua gedung ini berdasarkan foto kampus.

#pagebreak()

#judul("5   /   FIRDAUS","01:35–02:00","Bangku dan lampu di pelataran")
#gambar("Taman",w:70%)

#aksi[Tunjuk dua objek di pelataran. Sisipkan foto Aula lalu Dekanat saat menyebut pergantian marker.]

Di bagian depan gedung, ada bangku dan lampu jalan dari KayKit City Builder Bits karya Kay Lousberg dengan lisensi CC0. Bentuknya sederhana dan sesuai dengan suasana pelataran kampus. Saya juga menyiapkan foto Aula dan Dekanat sebagai marker. Saat kamera mengenali foto Aula, miniatur Aula muncul. Kalau fotonya kita ganti dengan Dekanat, modelnya juga ikut berganti.

#pagebreak()

#judul("6   /   SIRRUL","02:00–02:55","Bagaimana kamera memilih gedung?")


#aksi[Tunjukkan bagan. Beralih ke editor kode dan sorot Register, RefreshTarget, MarkerFound, lalu UpdateVisit. Kembali ke slide sebelum Lano berbicara.]

Dari menu utama, pengguna memilih Pindai Marker dan membuka kamera. Di scene Eksplorasi, fungsi Register pada HistoriaScan mendaftarkan setiap foto beserta lebar cetaknya sebagai Image Target Vuforia. Saat kamera mengenali gambar, RefreshTarget memilih satu target dengan status TRACKED.

Indeks target itu diteruskan ke MarkerFound di HistoriaPage. Indeks yang sama menentukan miniatur, galeri foto, dan narasi sehingga ceritanya mengikuti gedung yang dipindai. Selama target terlihat, UpdateVisit menghitung waktu pelacakan. Setelah stabil selama 0,55 detik, aplikasi menyimpan satu stempel di perangkat. Saat foto hilang dari kamera, aplikasi menyembunyikan miniatur dan menampilkan kembali panduan pindai. Lano akan menjelaskan cara pengguna mengamati gedungnya.

#pagebreak()

#judul("7   /   LANO","02:55–03:40","Menelusuri tangga kaca Dekanat")


#aksi[Perbesar kode OnDrag dan MoveView, lalu tampilkan titik B dan tombol Lihat foto di Dekanat.]

Saya Emejleano Rusmin Nggepo, biasa dipanggil Lano. Saya menangani antarmuka dan interaksi. Di CampusView, OnDrag membaca perubahan posisi jari. Saat pengguna menyeret ke samping, miniatur berputar. Seretan vertikal mengubah kemiringan supaya kita bisa melihat fasad atau atap. MoveView mengatur posisi dan skala. Rentangkan dua jari untuk memperbesar hingga lima kali.

Kalau sudutnya sulit dilihat, pilih Depan untuk kembali ke tampilan awal. Coba perhatikan bidang kaca biru di Dekanat. Ketuk titik B, lalu pilih Lihat foto untuk membandingkan letak tangga dengan dokumentasi gedung. Sekarang Zidan akan memperagakannya.

#pagebreak()

#judul("8   /   ZIDAN","03:40–05:10","Demo pemindaian Aula dan Dekanat")


#aksi[Gunakan slide ini sebagai pengantar singkat. Selanjutnya isi layar dengan rekaman kamera langsung. Ucapkan setiap bagian hanya setelah hal itu terlihat.]

*03:40*  Saya Muhammad Zidan Heiqmatyar. Saya merekam demo AR dan menyunting video ini. Di halaman Pindai Marker, saya pilih Aula, lalu Buka Kamera. Saya arahkan kamera ke foto pertama.

*03:55*  Pelataran dan gedung muncul bertahap. Mari dengarkan sebentar cerita Aula.

*04:10*  Sekarang saya putar miniatur, perbesar bagian depan, lalu pilih Depan. Saya buka Foto dan Sejarah untuk melihat dokumentasinya.

*04:30*  Saya singkirkan foto Aula dan ganti dengan foto Dekanat. Perhatikan gedung yang muncul. Saya ketuk titik B, lalu Lihat foto. Di balik kaca biru ini ada tangga. Pada tab Sejarah, kita bisa membaca bahwa gedung ini diresmikan pada 20 Maret 2017.

*04:55*  Saya kembali ke Pindai Marker untuk melihat stempel yang tersimpan. Adim akan menjelaskan apa saja yang sudah kami uji.

#pagebreak()

#judul("9   /   ADIM","05:10–05:45","Apa yang sudah diuji di Unity?")


#aksi[Tunjukkan tiga komponen simulasi, lalu bedakan dengan pengujian langsung. Masukkan data ponsel hanya jika tersedia.]

Saya Adim Agus Sugianto, bagian pengujian dan dokumentasi. Kami memeriksa dua miniatur dalam tiga kemiringan marker virtual. Pada setiap posisi, kami memilih lima tampilan gedung. Seluruh 30 kombinasi memenuhi kriteria orientasi dan skala di Unity.

Simulasi ini dimulai saat posisi marker sudah diketahui. Untuk mengukur kemampuan kamera mengenali foto, kami perlu mencatat jarak, cahaya dan hasil pemindaian langsung pada perangkat.

#pagebreak()

#judul("10   /   ADIM","05:45–06:20","Apa yang diingat setelah melihat Aula?")
#gambar("Aula-sudut",w:66%)

#aksi[Tutup dengan pertanyaan awal. Bedakan rencana evaluasi dari hasil yang tersedia.]

Kami menyiapkan dua belas soal sebelum dan sesudah penggunaan untuk melihat apakah peserta bisa menghubungkan tempat dengan peristiwa serta mengurutkan waktunya. Hasilnya baru bisa kami laporkan setelah datanya terkumpul. Sekarang kita kembali ke Aula. Ketika melihat atap ini, kita bisa mengingat peluncuran buku sejarah FT pada 2021. Itulah hubungan antara tempat dan peristiwa yang ingin kami kenalkan. Terima kasih.

#pagebreak()

#judul("11   /   SIRRUL","Opsional, 40 detik","Dua lokasi lain di Kampus Cilegon")
#grid(columns:(1fr,1fr),gutter:5pt,gambar("CoE"),gambar("Letter-U"))

#aksi[Untuk diskusi kelas setelah penutup. Pakai APK lengkap dan halaman 3 serta 4 PDF empat marker atau gunakan mode Tanpa AR.]

CoE Industri Petrokimia pindah ke kampus Cilegon pada 2013. Pembangunan gedungnya selesai pada 2014. Di Gedung Letter U, tenaga kependidikan FT mengikuti pelatihan Word dan Excel pada 30 Januari 2020. Tanggal itu mencatat kegiatan di gedung tersebut. Kita perlu membedakan kapan sebuah gedung dibangun dan kapan sebuah peristiwa berlangsung di dalamnya.
