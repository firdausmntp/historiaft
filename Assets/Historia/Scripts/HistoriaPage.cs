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
        public Button tourSource, expandView;
        public Button[] tabs;
        public GameObject tools, scanNotice;
        public RawImage photograph;
        public Texture2D[] photos;

        static bool requestCamera;
        static int selected;
        int chapter, tab, photoIndex;
        Rect lastSafe;
        bool loading;
        bool isScanning;
        bool expanded;
        int displayedZoom;

        static readonly string[] Names = { "Aula Fakultas Teknik", "Gedung Dekanat", "CoE Petrokimia", "Gedung Letter U" };
        static readonly string[] Hints = {
            "Temukan tugu di depan aula.",
            "Cari tangga di balik kaca biru.",
            "Amati ilustrasi CoE-1 dan CoE-2.",
            "Lihat halaman di antara dua sayap gedung."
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
        static readonly Milestone Petrochemical = new Milestone("2013", "Jejak petrokimia",
            "Pada 27 Februari, CoE Industri Petrokimia pindah ke kampus Cilegon. Pengelolaan gedung pusat pelatihan ini dimulai pada 20 November 2014.",
            2, "https://ft.untirta.ac.id/layanan/center-of-excellence-petrokimia/");
        static readonly Milestone LetterLab = new Milestone("2020", "Belajar di Letter U",
            "Pada 30 Januari, staf akademik, pengelola jurusan, dan petugas keamanan berlatih menggunakan Word dan Excel di laboratorium komputer Gedung Letter U.",
            3, "https://ft.untirta.ac.id/2020/01/30/para-tendik-ft-untirta-ikuti-pelatihan-aplikasi-ms-office/");
        static readonly Milestone[] BuildingStories = { HallBook, DeanOpening, Petrochemical, LetterLab };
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
            Petrochemical,
            new Milestone("2015", "Dekanat baru",
                "Pada akhir 2015, FT menyelesaikan tahap awal pembangunan dekanat. Gedung seluas sekitar 3.000 m² ini menambah ruang untuk dosen dan pengelola jurusan.",
                1, "https://www.untirta.ac.id/wp-content/uploads/simple-file-list/Dokumen-Kampus/06-RIP-Untirta-2001-2025.pdf#page=59"),
            new Milestone("2016", "Tahap kedua",
                "FT membutuhkan lebih banyak ruang untuk kegiatan akademik dan administrasi. APBN Perubahan 2016 mengalokasikan Rp14,8 miliar untuk tahap kedua pembangunan dekanat.",
                1, "https://eprints.untirta.ac.id/3060/"),
            DeanOpening,
            LetterLab,
            HallBook,
            new Milestone("2026", "Kisah para perintis",
                "Pada ulang tahun FT ke-42, dekan pertama Ir. Djoko Subagyo mengenang izin dari PT Krakatau Steel untuk membangun kampus di lahan perusahaan.",
                0, Founders)
        };
        const string CoePhotos = "https://www.untirta.ac.id/wp-content/uploads/simple-file-list/Dokumen-Kampus/06-RIP-Untirta-2001-2025.pdf#page=58";
        const string CampusStudy = "https://jurnalvokasi.ung.ac.id/jvst/index.php/jvst/article/download/38/31/254";
        // Matches the texture order in the gallery. One building can have several views.
        static readonly (int Building, string Caption, string Link)[] Gallery = {
            (0, "Tugu di halaman aula  /  FT Untirta via IDN Times", null),
            (1, "Tampak depan dekanat  /  KF Map", null),
            (1, "Detail fasad dekanat  /  KF Map", null),
            (2, "Denah kampus FT. Cari CoE-1 dan CoE-2 di kanan atas. Foto kedua gedung tersedia pada Gambar 7.2 di arsip Untirta.  /  Yadi dkk., JVST", CoePhotos),
            (3, "Foto udara Letter U di kanan bawah. Garis kuning menandai jalur dari gedung menuju titik kumpul.  /  Yadi dkk., JVST", CampusStudy + "#page=6"),
            (3, "Kampus Cilegon pada peta perluasan lahan tahun 2012. Perhatikan bentuk atap di sebelah kiri lapangan.  /  Kurnia Nugraha", "https://knugraha.wordpress.com/2012/07/28/kampus-untirta-cilegon/")
        };

        void Start()
        {
            if (!Application.IsPlaying(gameObject)) return;
            Application.targetFrameRate = 60;
            Layout();
            primary.onClick.AddListener(Primary);
            secondary.onClick.AddListener(Secondary);
            headerAction.onClick.AddListener(Header);
            previous.onClick.AddListener(() => Step(-1));
            next.onClick.AddListener(() => Step(1));
            more.onClick.AddListener(More);
            for (int i = 0; i < tabs.Length; i++)
            {
                int index = i;
                tabs[i].onClick.AddListener(() => SelectTab(index));
            }
            if (page == Page.PindaiMarker) return;
            campus.Show(selected);
            caption.text = Names[selected];

            if (page == Page.TurSejarah)
            {
                tourSource.onClick.AddListener(() => Application.OpenURL(Timeline[chapter].Source));
                Chapter(0);
            }
            if (page == Page.Eksplorasi)
            {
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
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && page != Page.MenuUtama)
            {
                if (expanded) Expand(false);
                else Open(Page.MenuUtama);
            }
            if (page == Page.Eksplorasi && tab == 0)
            {
                int zoom = Mathf.RoundToInt(campus.Zoom * 100);
                if (displayedZoom != zoom)
                {
                    displayedZoom = zoom;
                    caption.text = Names[selected] + "   /   " + zoom + "%";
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

        void Open(Page destination)
        {
            if (loading) return;
            loading = true;
            if (scanner && isScanning) scanner.StopScanning();
            SceneManager.LoadSceneAsync(destination.ToString());
        }

        void Explore(bool camera)
        {
            requestCamera = camera;
            Open(Page.Eksplorasi);
        }

        void Header()
        {
            if (expanded) Expand(false);
            else if (page == Page.MenuUtama) Open(Page.PindaiMarker);
            else Open(Page.MenuUtama);
        }

        void Primary()
        {
            switch (page)
            {
                case Page.MenuUtama: Open(Page.TurSejarah); break;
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
            if (page == Page.MenuUtama) Open(Page.PindaiMarker);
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
            if (page == Page.MenuUtama || page == Page.TurSejarah) Explore(false);
            else if (page == Page.Eksplorasi)
            {
                if (tab == 1) Application.OpenURL(Gallery[photoIndex].Link);
                else if (tab == 2) Application.OpenURL(BuildingHistory.Source);
                else campus.ResetView();
            }
        }

        void Step(int direction)
        {
            if (page == Page.Eksplorasi && tab == 1)
            {
                photoIndex = (photoIndex + direction + photos.Length) % photos.Length;
                ShowPhoto();
                return;
            }
            selected = (selected + direction + Names.Length) % Names.Length;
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
            rightLabel.text = index == Timeline.Length - 1 ? "Pindai Marker" : "Lanjut ke " + Timeline[index + 1].Year;
            leftLabel.text = index == 0 ? "Menu utama" : "Sebelumnya";
        }

        void ShowPhoto()
        {
            var entry = Gallery[photoIndex];
            selected = entry.Building;
            photograph.texture = photos[photoIndex];
            photograph.GetComponent<AspectRatioFitter>().aspectRatio =
                (float)photograph.texture.width / photograph.texture.height;
            caption.text = (photoIndex + 1) + " dari " + photos.Length;
            kicker.text = "DOKUMENTASI KAMPUS";
            title.text = Names[selected];
            body.text = entry.Caption;
            more.gameObject.SetActive(entry.Link != null);
            if (entry.Link != null)
                more.GetComponentInChildren<Text>().text = entry.Link == CoePhotos ? "Lihat foto CoE di arsip Untirta" : "Buka sumber gambar";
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
            else body.text = Hints[selected] + " "
                + "Putar dengan satu jari. Geser dengan dua jari, lalu renggangkan atau cubit untuk mengubah ukuran hingga 5×.";
        }
    }
}
