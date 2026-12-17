using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace Historia
{
    [ExecuteAlways]
    public class HistoriaPage : MonoBehaviour
    {
        public enum Page { MenuUtama, TurSejarah, PindaiMarker, Eksplorasi }
        public Page page;
        public Canvas canvas;
        public RectTransform safe, card, stage, switcher;
        public CampusView campus;
        public HistoriaScan scanner;
        public Text kicker, title, body, caption, leftLabel, rightLabel;
        public Button primary, secondary, headerAction, previous, next, more;
        public Button tourSource, expandView, panToggle;
        public Button[] tabs;
        public GameObject tools, scanNotice;
        public RawImage photograph;
        public Texture2D[] photos;
        public Texture2D[] markers;
        HistoriaMenu menu;

        static bool requestCamera;
        static int selected;
        int chapter, tab, photoIndex;
        Rect lastSafe;
        bool loading;
        bool isScanning;
        bool expanded;
        int displayedZoom;
        bool displayedPan;

        static readonly string[] Names = { "Aula Fakultas Teknik", "Gedung Dekanat", "CoE Petrokimia", "Gedung Letter U" };
        static readonly string[] Hints = {
            "Temukan tugu di depan aula.",
            "Cari tangga di balik kaca biru.",
            "CoE-2 di kiri, CoE-1 Petrokimia di kanan.",
            "Ikuti selasar yang mengitari halaman."
        };
        readonly struct Milestone
        {
            public readonly string Year, Title, Story, Source;
            public readonly int Building;

            public Milestone(string year, string title, string story, int building, string source)
            {
                Year = year;
                Title = title;
                Story = story;
                Building = building;
                Source = source;
            }
        }

        const string Profile = "https://ft.untirta.ac.id/2024/01/17/profil-fakultas-teknik-untirta/";
        const string Founders = "https://ft.untirta.ac.id/2026/11/28/dies-natalis-ke-42-ft-untirta-mengenang-perjuangan-para-pendiri-memperkuat-sinergi-dan-meneguhkan-komitmen-masa-depan/";
        static readonly Milestone DeanOpening = new Milestone("2017", "Dekanat diresmikan",
            "Pada 20 Maret, Menristekdikti Muhammad Nasir meresmikan Gedung Dekanat FT. Di sini ada layanan akademik, auditorium, dan laboratorium bahasa.",
            1, "https://ft.untirta.ac.id/2017/03/20/peresmian-gedung-dekanat-ft-untirta/");
        static readonly Milestone HallBook = new Milestone("2021", "Sejarah dalam buku",
            "Pada 29 November, warga FT berkumpul di aula kampus Cilegon. Perayaan ulang tahun ke-37 itu ditutup dengan peluncuran buku Sejarah Fakultas Teknik Untirta.",
            0, "https://ft.untirta.ac.id/2021/11/29/dies-natalis-ke-37-fakultas-teknik-untirta/");
        const string CampusPlan = "https://untirta.ac.id/wp-content/uploads/simple-file-list/Dokumen-Kampus/06-RIP-Untirta-2001-2025.pdf";
        const string CoeVisit = "https://ft.untirta.ac.id/2025/06/11/eksplorasi-sinergi-akademik-profesional-bkk-pii-sambangi-coe-petrokimia-fakultas-teknik-untirta/";
        static readonly Milestone Petrochemical = new Milestone("2014", "Gedung CoE rampung",
            "Untirta dan Kementerian Perindustrian menyelesaikan pembangunan gedung CoE di Cilegon. Di sini mahasiswa dan tenaga industri bisa berlatih dan meneliti proses petrokimia.",
            2, CampusPlan + "#page=58");
        static readonly Milestone CoeHistory = new Milestone("2014–2015", "CoE dan Pendidikan Dokter",
            "Gedung CoE rampung pada 2014. Setahun kemudian, proposal Pendidikan Dokter Untirta mencantumkan ruang kuliah di lantai 3 CoE-1 dan laboratorium di lantai 2 CoE-2.",
            2, "https://kurnianugraha.dosen.untirta.ac.id/wp-content/uploads/sites/8/2021/07/Proposal-Kedokteran-Untirta-2015-awal.pdf");
        const string LetterArchive = "https://commons.wikimedia.org/wiki/File:Engineeringuntirta.jpg";
        static readonly Milestone LetterLab = new Milestone("2020", "Belajar di Letter U",
            "Pada 30 Januari, staf akademik, pengelola jurusan, dan petugas keamanan berlatih menggunakan Word dan Excel di laboratorium komputer Gedung Letter U.",
            3, "https://ft.untirta.ac.id/2020/01/30/para-tendik-ft-untirta-ikuti-pelatihan-aplikasi-ms-office/");
        static readonly Milestone[] BuildingStories = { HallBook, DeanOpening, CoeHistory, LetterLab };
        static readonly Milestone[] Timeline = {
            new Milestone("1982", "Dari kota baja",
                "PT Krakatau Steel mendirikan Sekolah Tinggi Teknologi di Cilegon. Mahasiswa angkatan awal kuliah pada akhir pekan di pusat pelatihan perusahaan.",
                0, Founders),
            new Milestone("1984", "Lahirnya fakultas",
                "Sekolah Tinggi Teknologi bergabung dengan Universitas Tirtayasa Banten. Dari penggabungan ini lahirlah Fakultas Teknik di Cilegon.",
                0, Profile),
            new Milestone("1999", "Menuju kampus negeri",
                "Pada 13 Oktober, Keputusan Presiden Nomor 130 membuka tahap persiapan pendirian Universitas Negeri Sultan Ageng Tirtayasa.",
                0, Profile),
            new Milestone("2001", "Resmi menjadi negeri",
                "Dua tahun kemudian, Keputusan Presiden Nomor 32 menetapkan Universitas Sultan Ageng Tirtayasa sebagai perguruan tinggi negeri.",
                0, Profile),
            new Milestone("2006", "Halaman Letter U",
                "Pada 15 Februari 2006, Damardp memotret gedung kuliah FT dari halaman. Di balik deretan palem, selasar terbuka menghubungkan ruang-ruang di tiga lantai.",
                3, LetterArchive),
            new Milestone("2013", "Jejak petrokimia",
                "Pada 27 Februari, CoE Industri Petrokimia pindah ke kampus Cilegon. Kerja sama Untirta dan Kementerian Perindustrian ini berawal dari kesepakatan pada Oktober 2012.",
                2, "https://ft.untirta.ac.id/layanan/center-of-excellence-petrokimia/"),
            Petrochemical,
            new Milestone("2015", "Dekanat baru",
                "Pada akhir 2015, FT menyelesaikan tahap awal pembangunan dekanat. Gedung seluas sekitar 3.000 m² ini menambah ruang untuk dosen dan pengelola jurusan.",
                1, CampusPlan + "#page=59"),
            new Milestone("2016", "Tahap kedua",
                "FT membutuhkan lebih banyak ruang untuk kegiatan akademik dan administrasi. APBN Perubahan 2016 mengalokasikan Rp14,8 miliar untuk tahap kedua pembangunan dekanat.",
                1, "https://eprints.untirta.ac.id/3060/"),
            DeanOpening,
            new Milestone("2019", "Kedokteran di CoE",
                "Pada 26–27 September, Prodi Kedokteran Untirta menggelar lokakarya di kompleks CoE Cilegon. Para dosen menyiapkan modul untuk mahasiswa semester pertama dan kedua.",
                2, "https://untirta.ac.id/2019/09/27/fk-untirta-selenggarakan-workshop-sosialisasi-dan-persiapan-modul/"),
            LetterLab,
            HallBook,
            new Milestone("2026", "Kisah para perintis",
                "Pada ulang tahun FT ke-42, dekan pertama Ir. Djoko Subagyo mengenang izin dari PT Krakatau Steel untuk membangun kampus di lahan perusahaan.",
                0, Founders)
        };
        const string CampusStudy = "https://jurnalvokasi.ung.ac.id/jvst/index.php/jvst/article/download/38/31/254";
        // Each archival plate contains two photos. Show one at a time using the original texture.
        readonly struct Photo
        {
            public readonly int Building;
            public readonly string Caption, Link;
            public readonly Rect Region;
            public Photo(int building, string caption, string link = null, float left = 0, float right = 1)
            {
                Building = building;
                Caption = caption;
                Link = link;
                Region = new Rect(left, 0, right - left, 1);
            }
        }

        static readonly Photo[] Gallery = {
            new Photo(0, "Tugu di halaman aula  /  FT Untirta via IDN Times"),
            new Photo(1, "Tampak depan dekanat  /  KF Map"),
            new Photo(1, "Detail fasad dekanat  /  KF Map"),
            new Photo(1, "Dekanat pada malam hari. Lampu menyorot nama universitas di atas pintu masuk.  /  RIP Untirta, Gambar 7.4", CampusPlan + "#page=59", 8f/782, 374f/782),
            new Photo(1, "Dekanat dari sisi kiri. Deretan jendela membentang hingga ke sayap belakang.  /  RIP Untirta, Gambar 7.4", CampusPlan + "#page=59", 375f/782, 776f/782),
            new Photo(2, "Tampak depan CoE-1 pada 2014. Papan nama menempati sisi kiri di atas lobi kaca.  /  Pemprov Banten via Bisnis.com", "https://kabar24.bisnis.com/read/20140610/78/234905/center-of-excellence-petrokimia-peminat-sudah-anda-badan-hukum-belum-punya"),
            new Photo(2, "CoE-1 dari kanan. Perhatikan sayap rendah yang menjorok keluar dan atap lebar di atas deretan jendela.  /  RIP Untirta, Gambar 7.2", CampusPlan + "#page=58", 5f/686, 350f/686),
            new Photo(2, "Arsip CoE-2 dari kanan depan. Bandingkan bingkai jendela dan area masuk dengan foto berikutnya.  /  RIP Untirta, Gambar 7.2", CampusPlan + "#page=58", 357f/686, 681f/686),
            new Photo(2, "CoE-2 dengan bingkai merah, kaca sudut dan kanopi parkir hijau. Pintu masuk berada di sebelah kiri dinding hitam beremblem.  /  Foto referensi proyek"),
            new Photo(2, "Kunjungan Badan Kejuruan Kimia PII pada 10 Juni 2025. Di sudut kiri CoE-1 terlihat deretan kaca biru.  /  FT Untirta", CoeVisit),
            new Photo(2, "Ruang pelatihan CoE saat kunjungan Badan Kejuruan Kimia PII, Juni 2025.  /  FT Untirta", CoeVisit),
            new Photo(2, "Lihat sudut kanan atas denah. Pada tampilan awal model, CoE-2 di kiri dan CoE-1 di kanan.  /  Yadi dkk., JVST", CampusStudy + "#page=3"),
            new Photo(3, "Halaman gedung kuliah FT di Cilegon. Dari sini terlihat selasar di kiri dan deretan jendela di ujung sayap kanan.  /  Ciomasblog", "https://ciomasblog.wordpress.com/2015/09/21/universitas-sultan-ageng-tirtayasa-untirta-banten/"),
            new Photo(3, "Selasar gedung kuliah FT dan deretan palem, 15 Februari 2006.  /  Damardp, Wikimedia Commons · CC BY-SA 3.0", LetterArchive),
            new Photo(3, "Tenaga kependidikan berlatih menggunakan Word dan Excel di laboratorium komputer Letter U pada 30 Januari 2020.  /  FT Untirta", LetterLab.Source),
            new Photo(3, "Foto udara Letter U di kanan bawah. Garis kuning menandai jalur dari gedung menuju titik kumpul.  /  Yadi dkk., JVST", CampusStudy + "#page=6"),
            new Photo(3, "Kampus Cilegon pada peta perluasan lahan tahun 2012. Perhatikan bentuk atap di sebelah kiri lapangan.  /  Kurnia Nugraha", "https://knugraha.wordpress.com/2012/07/28/kampus-untirta-cilegon/")
        };

        void Start()
        {
            if (!Application.IsPlaying(gameObject)) return;
            Application.targetFrameRate = 60;
            Layout();
            if (page == Page.MenuUtama)
            {
                menu = GetComponent<HistoriaMenu>();
                menu.Bind(this);
            }
            else
            {
                primary.onClick.AddListener(Primary);
                secondary.onClick.AddListener(Secondary);
                headerAction.onClick.AddListener(Header);
                more.onClick.AddListener(More);
            }
            previous.onClick.AddListener(() => Step(-1));
            next.onClick.AddListener(() => Step(1));
            for (int i = 0; i < tabs.Length; i++)
            {
                int index = i;
                tabs[i].onClick.AddListener(() => SelectTab(index));
            }
            if (page == Page.PindaiMarker)
            {
                // The UAS project includes only the first two AR targets.
                if (selected >= markers.Length) selected = 0;
                ShowMarker();
                return;
            }
            campus.Show(selected);
            caption.text = Names[selected];

            if (page == Page.TurSejarah)
            {
                tourSource.onClick.AddListener(() => Application.OpenURL(Timeline[chapter].Source));
                Chapter(0);
            }
            if (page == Page.Eksplorasi)
            {
                panToggle.onClick.AddListener(campus.TogglePan);
                expandView.onClick.AddListener(() =>
                {
                    if (expanded) campus.ResetView();
                    else Expand(true);
                });
                isScanning = requestCamera;
                requestCamera = false;
                SelectTab(0);
                if (isScanning) scanner.Begin();
            }
        }

        void Update()
        {
            if (!Application.IsPlaying(gameObject))
            {
                if (!canvas || !card || !campus || !campus.preview || !switcher || Screen.height < 1) return;
                if (lastSafe != Screen.safeArea || !Mathf.Approximately(canvas.scaleFactor, ExpectedScale(Screen.safeArea)))
                {
                    Layout();
                    campus.ResetView();
                    campus.PositionCamera();
                }
                return;
            }
            if (lastSafe != Screen.safeArea) Layout();
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (menu) menu.Back();
                else if (expanded) Expand(false);
                else Open(Page.MenuUtama);
            }
            if (page == Page.Eksplorasi && tab == 0)
            {
                int zoom = Mathf.RoundToInt(campus.Zoom * 100);
                if (displayedPan != campus.PanMode || displayedZoom == 0)
                {
                    displayedPan = campus.PanMode;
                    var text = panToggle.GetComponentInChildren<Text>(true);
                    text.text = displayedPan ? "Putar" : "Geser";
                    text.color = displayedPan ? Color.white : new Color32(19, 54, 96, 255);
                    panToggle.image.color = displayedPan ? new Color32(23, 64, 112, 255) : Color.white;
                    body.text = Hints[selected] + (displayedPan
                        ? " Seret satu jari ke segala arah. Ketuk Putar untuk mengubah sudut pandang. Cubit untuk zoom hingga 5×."
                        : " Seret untuk memutar atau memiringkan. Ketuk Geser atau seret dua jari untuk memindahkan model. Cubit untuk zoom hingga 5×.");
                    displayedZoom = 0;
                }
                if (displayedZoom != zoom)
                {
                    displayedZoom = zoom;
                    caption.text = (displayedPan ? "Mode geser" : Names[selected]) + "   /   " + zoom + "%";
                }
            }
        }

        void Expand(bool active)
        {
            expanded = active;
            card.gameObject.SetActive(!expanded);
            expandView.GetComponentInChildren<Text>().text = expanded ? "Atur ulang" : "Layar penuh";
            headerAction.GetComponentInChildren<Text>().text = expanded ? "Kembali" : "Menu utama";
            Layout();
        }

        static float ExpectedScale(Rect bounds)
        {
            bool wide = bounds.width > bounds.height;
            return Mathf.Min(bounds.width / (wide ? 1880 : 1000), bounds.height / (wide ? 1060 : 1750));
        }

        public void Layout() => Layout(Screen.safeArea, new Vector2(Screen.width, Screen.height));

        void Layout(Rect bounds, Vector2 size)
        {
            lastSafe = bounds;
            bool wide = lastSafe.width > lastSafe.height;
            canvas.scaleFactor = ExpectedScale(bounds);
            safe.anchorMin = lastSafe.min / size;
            safe.anchorMax = lastSafe.max / size;
            safe.offsetMin = safe.offsetMax = Vector2.zero;
            card.anchorMin = card.anchorMax = wide ? new Vector2(1, 0.5f) : new Vector2(0.5f, 0);
            card.anchoredPosition = wide ? new Vector2(-480, -42) : new Vector2(0, 425);
            stage.anchorMin = Vector2.zero;
            stage.anchorMax = Vector2.one;
            stage.offsetMin = new Vector2(26, wide || expanded ? 156 : 992);
            stage.offsetMax = new Vector2(wide && !expanded ? -962 : -26, -157);
            campus.CancelGesture();
            switcher.anchorMin = switcher.anchorMax = new Vector2(0.5f, 0);
            switcher.anchoredPosition = new Vector2(0, -64);
            Canvas.ForceUpdateCanvases();
        }

        internal void Open(Page destination)
        {
            if (loading) return;
            loading = true;
            if (scanner && isScanning) scanner.StopScanning();
            SceneManager.LoadSceneAsync(destination.ToString());
        }

        internal void Explore(bool camera)
        {
            requestCamera = camera;
            Open(Page.Eksplorasi);
        }

        void Header()
        {
            if (expanded) Expand(false);
            else Open(Page.MenuUtama);
        }

        void Primary()
        {
            switch (page)
            {
                case Page.TurSejarah:
                    if (chapter == Timeline.Length - 1) Open(Page.PindaiMarker);
                    else Chapter(chapter + 1);
                    break;
                case Page.PindaiMarker: Explore(true); break;
                case Page.Eksplorasi:
                    if (isScanning)
                    {
                        scanner.StopScanning();
                        isScanning = false;
                        SelectTab(0);
                    }
                    else Open(Page.PindaiMarker);
                    break;
            }
        }

        void Secondary()
        {
            if (page == Page.PindaiMarker) Explore(false);
            if (page == Page.Eksplorasi) Open(Page.TurSejarah);
            if (page == Page.TurSejarah)
            {
                if (chapter > 0) Chapter(chapter - 1);
                else Open(Page.MenuUtama);
            }
        }

        void More()
        {
            if (page == Page.TurSejarah) Explore(false);
            else if (page == Page.Eksplorasi)
            {
                if (tab == 1) Application.OpenURL(Gallery[photoIndex].Link);
                else if (tab == 2) Application.OpenURL(BuildingHistory.Source);
                else campus.ResetView();
            }
        }

        void ShowMarker()
        {
            var image = markers[selected];
            photograph.texture = image;
            photograph.GetComponent<AspectRatioFitter>().aspectRatio = (float)image.width / image.height;
            kicker.text = $"PANDUAN AR    /    {selected + 1} DARI {markers.Length}";
            caption.text = Names[selected];
            title.text = "Pindai satu foto";
            body.text = "Cetak halaman booklet pada ukuran asli atau tampilkan foto ini di layar lain. " +
                "Pilih Buka Kamera dan arahkan ke seluruh foto. Ganti foto untuk berganti gedung.";
        }

        public void MarkerFound(int index)
        {
            if (!isScanning || loading || selected == index) return;
            selected = index;
            campus.Show(index);
            SelectTab(tab);
        }

        void Step(int direction)
        {
            if (page == Page.Eksplorasi && tab == 1)
            {
                do
                {
                    photoIndex = (photoIndex + direction + Gallery.Length) % Gallery.Length;
                } while (isScanning && Gallery[photoIndex].Building != selected);
                ShowPhoto();
                return;
            }
            if (isScanning) return;
            int count = page == Page.PindaiMarker ? markers.Length : Names.Length;
            selected = (selected + direction + count) % count;
            if (page == Page.PindaiMarker)
            {
                ShowMarker();
                return;
            }
            campus.Show(selected);
            caption.text = Names[selected] + (page == Page.TurSejarah ? "  /  Ilustrasi 3D" : "");
            if (page == Page.Eksplorasi) SelectTab(tab);
        }

        void Chapter(int index)
        {
            chapter = index;
            var moment = Timeline[index];
            selected = moment.Building;
            if (campus.Index != selected) campus.Show(selected);
            caption.text = Names[selected] + "  /  Ilustrasi 3D";
            kicker.text = "LINIMASA     /     " + (index + 1) + " DARI " + Timeline.Length;
            title.text = moment.Year + "\n" + moment.Title;
            body.text = moment.Story;
            tourSource.GetComponentInChildren<Text>().text =
                moment.Source == LetterArchive ? "Buka foto arsip" : "Buka sumber Untirta";
            rightLabel.text = index == Timeline.Length - 1 ? "Pindai Marker" : "Lanjut ke " + Timeline[index + 1].Year;
            leftLabel.text = index == 0 ? "Menu utama" : "Sebelumnya";
        }

        void ShowPhoto()
        {
            var entry = Gallery[photoIndex];
            selected = entry.Building;
            photograph.texture = photos[photoIndex];
            photograph.uvRect = entry.Region;
            photograph.GetComponent<AspectRatioFitter>().aspectRatio =
                photograph.texture.width * entry.Region.width / photograph.texture.height;
            int first = isScanning ? System.Array.FindIndex(Gallery, p => p.Building == selected) : 0;
            int last = isScanning ? System.Array.FindLastIndex(Gallery, p => p.Building == selected) : Gallery.Length - 1;
            caption.text = (photoIndex - first + 1) + " dari " + (last - first + 1);
            previous.gameObject.SetActive(first != last);
            next.gameObject.SetActive(first != last);
            kicker.text = "DOKUMENTASI KAMPUS";
            title.text = Names[selected];
            body.text = entry.Caption;
            more.gameObject.SetActive(entry.Link != null);
            if (entry.Link != null)
                more.GetComponentInChildren<Text>().text = "Buka sumber gambar";
            if (campus.Index != selected) campus.Show(selected);
        }

        static Milestone BuildingHistory => BuildingStories[selected];

        void SelectTab(int index)
        {
            tab = index;
            for (int i = 0; i < tabs.Length; i++)
            {
                tabs[i].image.color = i == index ? new Color32(23, 64, 112, 255) : new Color32(230, 240, 249, 255);
                tabs[i].GetComponentInChildren<Text>().color = i == index ? Color.white : new Color32(23, 64, 112, 255);
            }
            photograph.gameObject.SetActive(tab == 1);
            previous.gameObject.SetActive(!isScanning);
            next.gameObject.SetActive(!isScanning);
            campus.SetVisible(tab != 1);
            tools.SetActive(tab == 0);
            expandView.gameObject.SetActive(tab == 0);
            displayedZoom = 0;
            more.gameObject.SetActive(tab != 1);
            more.GetComponentInChildren<Text>().text = tab == 2 ? "Buka sumber Untirta" : "Atur ulang model";
            scanNotice.SetActive(isScanning && tab != 1);
            rightLabel.text = isScanning ? "Tanpa AR" : "Pindai Marker";
            caption.text = Names[selected];
            if (tab == 1)
            {
                photoIndex = System.Array.FindIndex(Gallery, entry => entry.Building == selected);
                ShowPhoto();
                return;
            }
            kicker.text = tab == 0 ? "KAMPUS CILEGON    /    ILUSTRASI 3D" : "SEJARAH    /    " + BuildingHistory.Year;
            title.text = Names[selected];
            if (tab == 2) body.text = BuildingHistory.Story;
        }
    }
}
