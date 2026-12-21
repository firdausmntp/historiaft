using UnityEngine;
using UnityEngine.UI;

namespace Historia
{
    // Each point is in prefab coordinates. Letters keep the two CoE names unambiguous.
    internal sealed class BuildingDetails
    {
        readonly struct Detail
        {
            public readonly Vector3 Point, Normal;
            public readonly int Photo;
            public readonly string Title, Story;

            public Detail(Vector3 point, int photo, string title, string story, float upward = 0, Vector3? facing = null)
            {
                Point = point;
                Normal = (facing ?? new Vector3(0, upward, -1)).normalized;
                Photo = photo;
                Title = title;
                Story = story;
            }
        }

        static readonly Detail[,] Entries = {
            {
                new Detail(new Vector3(-3.4f, 2.8f, -1.05f), 0, "Atap bertingkat",
                    "Dua tingkat atap menaungi aula. Di sinilah FT meluncurkan buku sejarahnya pada 29 November 2021.", 1),
                new Detail(new Vector3(0, 1.15f, -3.98f), 0, "Tugu FT",
                    "Cari huruf merah yang melengkung di kaki tugu. Dari halaman, tulisan itu terlihat tepat di depan aula.", .45f)
            },
            {
                new Detail(new Vector3(-1.95f, 4.34f, -3.57f), 2, "Jendela Dekanat",
                    "Coba hitung jendela di tiap baris. Bukaan lebar bergantian dengan tiga jendela kecil berbingkai merah."),
                new Detail(new Vector3(2.02f, 5.5f, -3.58f), 1, "Tangga kaca",
                    "Di balik bidang kaca biru tampak garis miring anak tangga. Gedung ini diresmikan pada 20 Maret 2017.")
            },
            {
                new Detail(new Vector3(2.6f, 2.55f, 2.37f), 8, "CoE-1",
                    "Proposal Pendidikan Dokter Untirta tahun 2015 mencantumkan ruang kuliah di lantai tiga gedung ini.",
                    facing: Vector3.forward),
                new Detail(new Vector3(-5.55f, 2.42f, 2.12f), 5, "Petrokimia",
                    "Foto 2014 memperlihatkan tulisan di dinding samping. Pintu utama ada di balik sudut kaca, di bawah kanopi.",
                    facing: Vector3.left + Vector3.forward)
            },
            {
                new Detail(new Vector3(-2.49f, 3.1f, -2.88f), 13, "Deretan palem",
                    "Pada foto 15 Februari 2006, deretan palem membingkai selasar tiga lantai. Coba cocokkan dengan miniatur.", .4f),
                new Detail(new Vector3(4.38f, 2.15f, -3.82f), 15, "Sayap kanan",
                    "Ikuti atap dari ujung sayap ini sampai ke sisi seberang. Dari udara, ketiga sisi gedung membentuk huruf U.", .85f)
            }
        };

        readonly HistoriaPage page;
        readonly RawImage[] pins = new RawImage[2];
        readonly Text[] letters = new Text[2];
        readonly Texture2D disk;
        readonly RawImage thumbnail;
        readonly Vector2 bodySize, bodyPosition;
        int active = -1;
        int building = -1;

        bool Selected => active >= 0 && building == page.campus.Index;
        public int Photo => Selected ? Entries[building, active].Photo : -1;

        public BuildingDetails(HistoriaPage owner, UnityEngine.Events.UnityAction showPhoto)
        {
            page = owner;
            bodySize = page.body.rectTransform.sizeDelta;
            bodyPosition = page.body.rectTransform.anchoredPosition;
            disk = CreateDisk();
            for (int i = 0; i < pins.Length; i++)
            {
                var ring = Image("Titik " + (i == 0 ? "A" : "B"), page.stage, 66, 66);
                ring.texture = disk;
                var line = Image("Garis penunjuk", ring.transform, 4, 25);
                line.rectTransform.anchoredPosition = new Vector2(0, -43);
                pins[i] = Image("Penanda", ring.transform, 57, 57);
                pins[i].texture = disk;
                letters[i] = Label(ring.transform, i == 0 ? "A" : "B", 32);
                ring.gameObject.SetActive(false);
            }

            thumbnail = Image("Foto detail", page.card, 216, 148);
            thumbnail.rectTransform.anchoredPosition = new Vector2(292, -28);
            thumbnail.raycastTarget = true;
            var button = thumbnail.gameObject.AddComponent<Button>();
            button.targetGraphic = thumbnail;
            button.onClick.AddListener(showPhoto);
            var label = Label(thumbnail.transform, "Lihat foto", 28);
            label.rectTransform.sizeDelta = new Vector2(216, 58);
            label.rectTransform.anchoredPosition = new Vector2(0, -101);
            label.color = new Color32(20, 65, 112, 255);
            label.raycastTarget = true;
            thumbnail.gameObject.SetActive(false);
            page.campus.TapModel = Tap;
        }

        // One small shared coverage mask keeps the rings round on both low and high density screens.
        static Texture2D CreateDisk()
        {
            var mask = new Texture2D(96, 96, TextureFormat.RGBA32, false);
            for (int y = 0; y < 96; y++)
                for (int x = 0; x < 96; x++)
                {
                    float edge = 47.5f - new Vector2(x - 47.5f, y - 47.5f).magnitude;
                    mask.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(edge)));
                }
            mask.Apply(false, true);
            return mask;
        }

        public void Dispose()
        {
            if (Application.isPlaying) Object.Destroy(disk);
            else Object.DestroyImmediate(disk);
        }

        static RawImage Image(string name, Transform parent, float w, float h)
        {
            var image = new GameObject(name, typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            image.transform.SetParent(parent, false);
            image.rectTransform.sizeDelta = new Vector2(w, h);
            image.raycastTarget = false;
            return image;
        }

        Text Label(Transform parent, string text, int size)
        {
            var label = Object.Instantiate(page.caption, parent, false);
            label.rectTransform.sizeDelta = new Vector2(64, 64);
            label.rectTransform.anchoredPosition = Vector2.zero;
            label.resizeTextForBestFit = false;
            label.fontSize = size;
            label.raycastTarget = false;
            label.text = text;
            return label;
        }

        public void Project(bool visible, bool scanning)
        {
            Rect area = page.stage.rect;
            Vector2 other = Vector2.positiveInfinity;
            for (int i = 0; i < pins.Length; i++)
            {
                var item = Entries[page.campus.Index, i];
                var ring = (RectTransform)pins[i].transform.parent;
                Vector2 point = default;
                bool show = visible && page.campus.ProjectDetail(item.Point, item.Normal, out point);
                point.y += 54;
                show &= point.x > area.xMin + 42 && point.x < area.xMax - 42 &&
                        point.y > area.yMin + 56 && point.y < area.yMax - (scanning ? 175 : 42) &&
                        (point - other).sqrMagnitude > 100 * 100;
                if (ring.gameObject.activeSelf != show) ring.gameObject.SetActive(show);
                if (!show) continue;
                ring.anchoredPosition = other = point;
                bool highlight = Selected && active == i;
                Color32 navy = new Color32(16, 47, 84, 255);
                pins[i].color = highlight ? new Color32(246, 183, 68, 255) : navy;
                letters[i].color = highlight ? navy : Color.white;
            }
        }

        void Tap(Vector2 screen)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(page.stage, screen, null, out var p)) return;
            int hit = -1;
            for (int i = 0; i < pins.Length; i++)
            {
                var ring = (RectTransform)pins[i].transform.parent;
                if (ring.gameObject.activeInHierarchy && (ring.anchoredPosition - p).sqrMagnitude <= 50 * 50)
                    hit = i;
            }
            if (hit < 0 && !Selected) return;
            active = Selected && hit == active ? -1 : hit;
            building = page.campus.Index;
            page.RefreshModelText();
        }

        public void Clear() => active = -1;

        public void HidePhoto()
        {
            thumbnail.gameObject.SetActive(false);
            page.body.rectTransform.sizeDelta = bodySize;
            page.body.rectTransform.anchoredPosition = bodyPosition;
        }

        public bool Show(string name)
        {
            if (!Selected)
            {
                HidePhoto();
                return false;
            }
            var item = Entries[building, active];
            page.kicker.text = name.ToUpperInvariant() + "    /    DETAIL " + (active == 0 ? "A" : "B");
            page.title.text = item.Title;
            page.body.text = item.Story;
            page.body.rectTransform.sizeDelta = new Vector2(548, 202);
            page.body.rectTransform.anchoredPosition = new Vector2(-126, -58);
            var photo = page.photos[item.Photo];
            thumbnail.texture = photo;
            float ratio = 216f * photo.height / (148f * photo.width);
            float w = Mathf.Min(1, ratio), h = Mathf.Min(1, 1 / ratio);
            thumbnail.uvRect = new Rect((1 - w) / 2, (1 - h) / 2, w, h);
            thumbnail.gameObject.SetActive(true);
            return true;
        }
    }
}
