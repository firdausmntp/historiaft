#set document(title: "HISTORIA FT — Pegangan pembicara", author: "Kelompok 4")
#let navy = rgb("#102f4a")
#let rust = rgb("#994218")
#let muted = rgb("#465E71")
#set page(width: 355pt, height: 631pt, fill:rgb("#fffcf6"), margin:(x:22pt, top:42pt, bottom:41pt),
  header: [#text(size:9pt,weight:"bold",fill:navy)[HISTORIA FT] #h(1fr) #text(size:9pt,fill:muted)[Kelompok 4, Sistem Multimedia A]],
  footer: [#text(size:9pt, fill:muted)[Catatan pembicara] #h(1fr) #text(size:9pt,weight:"bold",fill:navy)[#context counter(page).display("1 / 1",both:true)]])
#set text(font:"Arial",size:13pt,fill:navy,lang:"id",hyphenate:false)
#set par(leading:5.7pt,spacing:8pt)
#let judul(sesi,jam,judul)={
  text(size:10pt,weight:"bold",fill:rust)[BAGIAN #sesi #h(1fr) #jam]
  v(5pt)
  text(size:21pt,weight:"bold",judul)
  v(5pt)
}
#let aksi(body) = block(above:9pt,below:10pt,inset:(left:9pt,y:1pt),stroke:(left:1.6pt+rust),text(size:12pt,fill:rust,body))
#let gambar(n,w:100%)=align(center,image("Visual/"+n+".png",width:w))
#let label(x)=block(above:10pt,below:4pt,text(size:14pt,weight:"bold",fill:rust,x))
#judul("1–2","00.00–00.55","Pembuka dan perkenalan")
#gambar("Fasad")
#aksi[Perlihatkan lambang di atas pintu. Beri audiens beberapa detik untuk mengenali gedung.]
“Ada yang mengenali gedung ini dari atap dan lambangnya? Ini Aula FT di Cilegon. Apa hubungannya dengan buku sejarah fakultas? Kami akan menunjukkan cara menemukan jawabannya lewat HISTORIA FT.”

#label("Usulan urutan bicara")
#grid(columns:(90pt,1fr),row-gutter:9pt,
  [*Emejleano*],[Tujuan aplikasi],
  [*Firdaus*],[Foto dan sejarah gedung],
  [*Zidan*],[Cara kerja Vuforia],
  [*Sirrul*],[Model dan interaksi 3D],
  [*Adim*],[Demo dan pengujian])
#v(1fr)
#text(size:10.5pt,fill:muted)[Setiap anggota menyebutkan satu kontribusi nyata saat perkenalan. Sesuaikan pembagian ini dengan tim.]
#pagebreak()
#judul("3–4","00.55–02.10","Aula dan Dekanat")
#label("Firdaus")
#grid(columns:(1fr,1fr),gutter:5pt,gambar("Aula-sudut"),gambar("Dekanat"))
“Pada 29 November 2021, FT meluncurkan buku sejarah fakultas di Aula saat Dies Natalis ke-37. Pengguna bisa menyentuh titik pada atap untuk menemukan cerita itu.”

#aksi[Buka Tur Sejarah bila audiens ingin tahu asal-usul FT. Sekolah Tinggi Teknologi berdiri pada 1982. Penggabungannya pada 1984 melahirkan FT.]

“Kalau diberi dua pilihan, 2015 dan 2017, kapan Dekanat diresmikan? Keduanya muncul di aplikasi karena ada dua peristiwa berbeda.”

*2015*  FT menyelesaikan tahap awal pembangunan gedung perkantoran.

*2016*  Anggaran tahap kedua mendukung penambahan ruang akademik dan administrasi.

*20 Maret 2017*  Menristekdikti meresmikan Gedung Dekanat.
#v(1fr)
#aksi[Tunjuk tangga kaca di bagian depan. Ingatkan bahwa titik B membuka detail ini saat demo.]
#pagebreak()
#judul("5","02.10–02.50","CoE dan Letter U")
#grid(columns:(1fr,1fr),gutter:5pt,gambar("CoE"),gambar("Letter-U"))
#label("CoE Petrokimia")

“Pusat kegiatan ini pindah ke Kampus Cilegon pada 2013. Untirta dan Kementerian Perindustrian menyelesaikan gedungnya pada 2014.”

#aksi[Putar gedung putih. Tunjukkan tulisan di dinding samping, lalu pintu di bawah kanopi pada sisi yang bersebelahan.]

#label("Letter U")

“Di laboratorium komputer Letter U, tenaga kependidikan berlatih Word dan Excel pada 30 Januari 2020. Tahun itu menjelaskan waktu pelatihan. Kita bahkan bisa melihat foto gedungnya dari 2006.”

#aksi[Pilih Atas untuk memperlihatkan tiga sayap yang mengelilingi halaman.]
#v(1fr)
*Peralihan ke Zidan*

“Bagaimana kamera tahu cerita mana yang harus muncul saat kita mengganti foto?”
#pagebreak()
#judul("6","02.50–03.50","Cara kerja aplikasi")
#label("Zidan")
“Ketika pengguna memilih Buka Kamera, aplikasi masuk ke scene Eksplorasi. Vuforia mengenali foto penanda. Setiap foto punya indeks yang menentukan model dan cerita.”

#aksi[*HistoriaScan.cs* \ Register mendaftarkan foto dan lebar cetak. RefreshTarget mempertahankan penanda aktif selama kamera masih melacaknya.]

#aksi[*HistoriaPage.cs* \ MarkerFound memilih gedung. Setelah pelacakan stabil selama 0,55 detik, UpdateVisit mencatat kunjungan di Paspor Kampus.]

#label("Sirrul")
“Model muncul bertahap. Pengguna bisa memutar gedung dan memperbesar detail sampai lima kali. Aplikasi menyembunyikan miniatur ketika kamera kehilangan penanda.”

#aksi[*CampusView.cs* mengatur posisi dan arah model. *BuildingDetails.cs* menghubungkan titik pada gedung dengan foto di galeri.]
#v(1fr)
#text(size:10.5pt,fill:muted)[Bangku dan lampu memakai aset siap pakai KayKit City Builder Bits karya Kay Lousberg, berlisensi CC0. Unity menampilkan lambang Aula dari PNG transparan.]
#pagebreak()
#judul("7","03.50–05.50","Demo di ponsel")
#aksi[Buka PDF empat marker pada layar lain. Perlihatkan satu halaman utuh setiap kali. Keluarkan foto sebelumnya sebelum memindai foto berikutnya.]
#label("1. Aula")
Buka *Pindai Marker*, lalu *Buka Kamera*. Biarkan narasi terdengar. Putar miniatur hingga tiang bendera tidak menutupi lambang. Perbesar dan sentuh titik pada atap.
#v(10pt)
#label("2. Dekanat")
Pilih *Depan*, kemudian titik *B* dan *Lihat foto*. Cocokkan bidang kaca dengan fasad. Buka *Sejarah* untuk mengecek peresmian.
#v(10pt)
#label("3. CoE")
Kembali ke *Model 3D*. Putar sampai tulisan dan pintu tampak bersamaan. Coba *Geser*, lalu kembalikan ke *Putar*.
#v(10pt)
#label("4. Letter U")
Pilih *Atas* dan tunjukkan bentuk halaman. Pilih *Depan*. Buka kembali *Pindai Marker* untuk memeriksa stempel.
#v(1fr)
#aksi[Jika deteksi gagal, kurangi pantulan dan tampilkan tepi foto. Mode Tanpa AR bisa dipakai untuk meneruskan penjelasan materi.]
#pagebreak()
#judul("8","05.50–06.30","Hasil dan penutup")
#label("Adim")
“Di Unity Editor, kami memeriksa dua model pada tiga kemiringan penanda virtual dan lima arah pandang. Seluruh 30 kombinasi memenuhi kriteria arah dan skala.”

#aksi[Simulasi memakai posisi penanda yang sudah tersedia. Sebutkan perangkat dan hasil pindai yang benar-benar terlihat saat demo.]

“Untuk menilai pemahaman sejarah, kami menyiapkan tes awal dan akhir, masing-masing 12 soal. Sepuluh pernyataan SUS akan menilai kemudahan penggunaan.”

#aksi[Hasil tes mahasiswa belum tersedia. Bedakan rencana penelitian dari hasil simulasi.]

#label("Kembali ke pertanyaan awal")

“Sekarang ketika melihat Aula, kita bisa mengingat peluncuran buku sejarah FT di sana. Itulah tujuan HISTORIA FT. Terima kasih.”
#v(1fr)
#text(size:10.5pt,fill:muted)[Untuk video UAS dua marker, ikuti VIDEO.md dan tunjukkan Aula serta Dekanat. Catatan ini mengikuti versi kelas dengan empat marker.]
