using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace Historia
{
    [ExecuteAlways]
    [DefaultExecutionOrder(100)]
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
        public Button zoomIn, zoomOut;
        public Button[] tabs;
        public GameObject tools, scanNotice;
        public RawImage photograph;
        public Texture2D[] photos;
        public Texture2D[] markers;
        public AudioClip[] narration;
        HistoriaMenu menu;
        BuildingDetails details;
        CampusNarration guide;
        CampusPassport passport;
        float lockedAt;
        bool confirmed;
        string stamp;
        bool showingTarget;
        RectTransform tabLine;

        static bool requestCamera;
        static int selected;
        int chapter, tab, photoIndex;
        Rect lastSafe;
        bool loading;
        bool isScanning;
        bool expanded;
        int displayedZoom;
        bool displayedPan;
        static readonly (CampusView.ArView View, string Label, int Width)[] ViewOptions = {
            (CampusView.ArView.Front, "Depan", 148),
            (CampusView.ArView.Left, "Kiri", 116),
            (CampusView.ArView.Right, "Kanan", 148),
            (CampusView.ArView.Back, "Belakang", 188),
            (CampusView.ArView.Top, "Atas", 128)
        };
        Button[] viewButtons;
        CampusView.ArView displayedView;
        bool showingViews;

        static readonly string[] Names = { "Aula Fakultas Teknik", "Gedung Dekanat", "CoE Petrokimia", "Gedung Letter U" };
        static readonly string[] Hints = {
            "A   Atap bertingkat       B   Tugu FT",
            "A   Jendela       B   Tangga kaca",
            "A   CoE-2       B   CoE-1 Petrokimia",
            "A   Palem       B   Sayap kanan"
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
            "Pada 20 Maret 2017, Menristekdikti Muhammad Nasir meresmikan Gedung Dekanat FT Untirta di Cilegon. Rektor saat itu menjelaskan rencana layanan akademik dan administrasi di gedung ini.",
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
            StyleInterface();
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
                tabs[i].onClick.AddListener(() => { if (tab != index) SelectTab(index); });
            }
            if (page == Page.PindaiMarker)
            {
                // The UAS project includes only the first two AR targets.
                if (selected >= markers.Length) selected = 0;
                campus.SwipePhoto = Step;
                passport = new CampusPassport(this, index => {
                    selected = index;
                    ShowMarker();
                });
                ShowMarker();
                return;
            }
            campus.Show(selected);
            caption.text = Names[selected];
            if (menu) menu.ShowBuilding(selected);

            if (page == Page.TurSejarah)
            {
                tourSource.onClick.AddListener(() => Application.OpenURL(Timeline[chapter].Source));
                Chapter(0);
            }
            if (page == Page.Eksplorasi)
            {
                details = new BuildingDetails(this, () => SelectTab(1));
                guide = new CampusNarration(this);
                if (requestCamera) CreateViewButtons();
                panToggle.onClick.AddListener(campus.TogglePan);
                expandView.onClick.AddListener(() =>
                {
                    if (expanded) ResetModel();
                    else Expand(true);
                });
                isScanning = requestCamera;
                requestCamera = false;
                SelectTab(0);
                if (isScanning) scanner.Begin();
            }
        }

        void StyleInterface()
        {
            foreach (var image in safe.GetComponentsInChildren<Image>(true))
            {
                if (image.type == Image.Type.Sliced) image.pixelsPerUnitMultiplier = 3.5f;
                if (page != Page.Eksplorasi && image.transform.parent == safe && image.transform != card)
                    image.color = Color.clear;
            }
            var ink = new Color32(16, 47, 84, 255);
            title.color = ink;
            kicker.color = new Color32(150, 83, 12, 255);
            body.color = new Color32(52, 68, 79, 255);
            more.image.color = Color.clear;
            more.GetComponentInChildren<Text>(true).color = ink;
            foreach (var button in new[] { primary, secondary })
            {
                if (button.image.color.r < .5f) button.image.color = ink;
                else button.image.color = new Color32(233, 237, 236, 255);
            }
            if (page != Page.Eksplorasi) return;
            // Keep the building clear, even on short screens. The zoom controls share
            // the existing navigation strip and disappear together on the photo tab.
            var strip = (RectTransform)tools.transform;
            strip.SetParent(switcher, false);
            strip.anchorMin = strip.anchorMax = new Vector2(.5f, .5f);
            strip.anchoredPosition = Vector2.zero;
            ((RectTransform)zoomOut.transform).anchoredPosition = new Vector2(-218, 0);
            ((RectTransform)zoomIn.transform).anchoredPosition = new Vector2(40, 0);
            ((RectTransform)panToggle.transform).anchoredPosition = new Vector2(198, 0);
            var rule = new GameObject("Tab aktif", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            rule.raycastTarget = false;
            rule.color = new Color32(224, 147, 36, 255);
            tabLine = rule.rectTransform;
            tabLine.SetParent(card, false);
            tabLine.sizeDelta = new Vector2(172, 7);
        }

        void CreateViewButtons()
        {
            // Reuse the tracking banner, leaving the entire model area free for gestures.
            var panel = scanner.status.rectTransform.parent;
            viewButtons = new Button[ViewOptions.Length];
            const int gap = 6;
            float x = -(ViewOptions.Length - 1) * gap / 2f;
            foreach (var option in ViewOptions) x -= option.Width / 2f;
            for (int i = 0; i < ViewOptions.Length; i++)
            {
                var option = ViewOptions[i];
                var button = Instantiate(panToggle, panel, false);
                button.name = "Tampak " + option.Label;
                var rect = (RectTransform)button.transform;
                rect.sizeDelta = new Vector2(option.Width, 98);
                rect.anchoredPosition = new Vector2(x + option.Width / 2f, 0);
                x += option.Width + gap;
                var label = button.GetComponentInChildren<Text>(true);
                label.rectTransform.sizeDelta = new Vector2(option.Width - 8, 90);
                label.text = option.Label;
                button.onClick.AddListener(() => campus.SelectArView(option.View));
                button.gameObject.SetActive(false);
                viewButtons[i] = button;
            }
        }

        void RefreshViewButtons()
        {
            bool show = tab == 0 && campus.HasMarker;
            if (showingViews == show && (!show || displayedView == campus.CurrentView)) return;
            showingViews = show;
            displayedView = campus.CurrentView;
            scanner.status.gameObject.SetActive(!show);
            for (int i = 0; i < viewButtons.Length; i++)
            {
                var button = viewButtons[i];
                button.gameObject.SetActive(show);
                if (!show) continue;
                bool selectedView = displayedView == ViewOptions[i].View;
                button.image.color = selectedView ? Color.white : new Color32(255, 255, 255, 18);
                button.GetComponentInChildren<Text>(true).color = selectedView
                    ? new Color32(19, 54, 96, 255) : Color.white;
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
            if (viewButtons != null) RefreshViewButtons();
            if (guide != null) UpdateVisit();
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
                    RefreshModelText();
                    displayedZoom = 0;
                }
                if (displayedZoom != zoom)
                {
                    displayedZoom = zoom;
                    caption.text = zoom + "%";
                }
            }
        }

        void LateUpdate() => details?.Project(tab == 0 && !expanded, isScanning);

        void OnDestroy()
        {
            details?.Dispose();
            passport?.Dispose();
        }

        void UpdateVisit()
        {
            bool tracked = isScanning && campus.HasMarker;
            if (tracked != showingTarget)
            {
                showingTarget = tracked;
                if (tab == 0) RefreshModelText();
            }
            // Ignore brief accidental recognitions as the camera moves across a page.
            if (tracked && !confirmed && Time.unscaledTime - lockedAt >= .55f)
            {
                confirmed = true;
                bool added = CampusPassport.Collect(selected, markers.Length);
                int count = CampusPassport.Count(markers.Length);
                string status = count == markers.Length ? "PASPOR LENGKAP" : added ? "STEMPEL BARU" : "PASPOR KAMPUS";
                stamp = status + $"    /    {count} DARI {markers.Length}";
                if (tab == 0) RefreshModelText();
            }
            guide.Tick(isScanning, tracked && confirmed && !campus.IsAssembling && tab == 0);
        }

        internal void RefreshModelText()
        {
            if (isScanning && !campus.HasMarker)
            {
                details.HidePhoto();
                kicker.text = "PASPOR KAMPUS    /    " + CampusPassport.Count(markers.Length) + " DARI " + markers.Length;
                title.text = "Temukan gedung";
                body.text = "Arahkan kamera ke satu foto marker. Tahan sebentar sampai miniatur muncul dan stempel tersimpan.";
                return;
            }
            if (details.Show(Names[selected])) return;
            kicker.text = isScanning && stamp != null ? stamp : "KAMPUS CILEGON    /    MINIATUR 3D";
            title.text = Names[selected];
            body.text = Hints[selected] + "\n" + (campus.PanMode
                ? "Seret untuk menggeser. Ketuk Putar untuk mengubah sudut pandang."
                : "Ketuk huruf untuk melihat foto. Seret untuk memutar atau memiringkan. Cubit hingga 5×.");
        }

        void ResetModel()
        {
            details.Clear();
            campus.ResetView();
            RefreshModelText();
        }

        void Expand(bool active)
        {
            expanded = active;
            guide.Fullscreen(active);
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
            else if (page == Page.PindaiMarker)
            {
                CampusNarration.Automatic = !CampusNarration.Automatic;
                passport.RefreshSetting();
            }
            else if (page == Page.Eksplorasi)
            {
                if (tab == 1) Application.OpenURL(Gallery[photoIndex].Link);
                else if (tab == 2) Application.OpenURL(BuildingHistory.Source);
                else ResetModel();
            }
        }

        void ShowMarker()
        {
            var image = markers[selected];
            photograph.texture = image;
            photograph.GetComponent<AspectRatioFitter>().aspectRatio = (float)image.width / image.height;
            passport.Select(selected);
            caption.text = Names[selected];
        }

        public void MarkerFound(int index)
        {
            if (!isScanning || loading) return;
            lockedAt = Time.unscaledTime;
            if (selected == index) return;
            stamp = null;
            confirmed = false;
            details.Clear();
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
            if (menu) menu.ShowBuilding(selected);
            details?.Clear();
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
            if (entry.Building != selected) details.Clear();
            selected = entry.Building;
            guide.Select(selected);
            photograph.texture = photos[photoIndex];
            photograph.uvRect = entry.Region;
            photograph.GetComponent<AspectRatioFitter>().aspectRatio =
                photograph.texture.width * entry.Region.width / photograph.texture.height;
            int first = isScanning ? System.Array.FindIndex(Gallery, p => p.Building == selected) : 0;
            int last = isScanning ? System.Array.FindLastIndex(Gallery, p => p.Building == selected) : Gallery.Length - 1;
            caption.text = (photoIndex - first + 1) + " dari " + (last - first + 1);
            previous.gameObject.SetActive(first != last);
            next.gameObject.SetActive(first != last);
            kicker.text = first == last ? "DOKUMENTASI KAMPUS" : "DOKUMENTASI    /    USAP UNTUK FOTO LAIN";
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
            guide.Select(selected);
            tab = index;
            details.HidePhoto();
            campus.CancelGesture();
            campus.SwipePhoto = tab == 1 ? Step : null;
            tabLine.anchoredPosition = new Vector2(((RectTransform)tabs[index].transform).anchoredPosition.x, 241);
            for (int i = 0; i < tabs.Length; i++)
            {
                tabs[i].image.color = Color.clear;
                tabs[i].GetComponentInChildren<Text>().color = i == index ? new Color32(16,47,84,255) : new Color32(83,100,115,255);
            }
            photograph.gameObject.SetActive(tab == 1);
            previous.gameObject.SetActive(!isScanning);
            next.gameObject.SetActive(!isScanning);
            campus.SetVisible(tab != 1);
            tools.SetActive(tab == 0);
            caption.rectTransform.sizeDelta = new Vector2(tab == 0 ? 146 : 550, 77);
            caption.rectTransform.anchoredPosition = new Vector2(tab == 0 ? -89 : 0, 1);
            expandView.gameObject.SetActive(tab == 0);
            displayedZoom = 0;
            more.gameObject.SetActive(tab != 1);
            more.GetComponentInChildren<Text>().text = tab == 2 ? "Buka sumber Untirta" : "Atur ulang model";
            scanNotice.SetActive(isScanning && tab != 1);
            rightLabel.text = isScanning ? "Tanpa AR" : "Pindai Marker";
            caption.text = Names[selected];
            if (tab == 1)
            {
                photoIndex = details.Photo >= 0 ? details.Photo :
                    System.Array.FindIndex(Gallery, entry => entry.Building == selected);
                ShowPhoto();
                return;
            }
            if (tab == 0)
            {
                RefreshModelText();
                return;
            }
            kicker.text = "SEJARAH    /    " + BuildingHistory.Year;
            title.text = Names[selected];
            body.text = BuildingHistory.Story;
        }
    }
}
