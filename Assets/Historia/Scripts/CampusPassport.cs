using UnityEngine;
using UnityEngine.UI;

namespace Historia
{
    // Marker order is shared with the scan scene. A two-target export only counts
    // Aula and Dekanat, even on a device that previously ran the full project.
    internal sealed class CampusPassport
    {
        static readonly string[] Names = { "Aula", "Dekanat", "CoE", "Letter U" };
        const string Visits = "HistoriaFT.paspor.v1";
        readonly HistoriaPage page;
        readonly Texture2D[] seals;
        readonly Text[] labels;
        readonly RectTransform underline;

        public static int Count(int total)
        {
            int mask = PlayerPrefs.GetInt(Visits), count = 0;
            for (int i = 0; i < total; i++)
                if ((mask & (1 << i)) != 0) count++;
            return count;
        }

        public static bool Collect(int index, int total)
        {
            if (index < 0 || index >= total) return false;
            int mask = PlayerPrefs.GetInt(Visits);
            if ((mask & (1 << index)) != 0) return false;
            PlayerPrefs.SetInt(Visits, mask | (1 << index));
            PlayerPrefs.Save();
            return true;
        }

        public CampusPassport(HistoriaPage owner, System.Action<int> choose)
        {
            page = owner;
            int total = page.markers.Length;
            seals = new Texture2D[total];
            labels = new Text[total];
            page.title.text = "Paspor kampus";
            page.title.rectTransform.anchoredPosition = new Vector2(0, 217);
            page.title.rectTransform.sizeDelta = new Vector2(800, 106);
            page.body.rectTransform.anchoredPosition = new Vector2(0, -108);
            page.body.rectTransform.sizeDelta = new Vector2(800, 126);
            page.body.text = "Pilih gedung. Cetak fotonya atau buka di layar lain, lalu pindai untuk mendapat stempel.";
            page.more.gameObject.SetActive(true);
            RefreshSetting();
            page.kicker.text = $"PANDUAN AR    /    {Count(total)} DARI {total} STEMPEL";
            int mask = PlayerPrefs.GetInt(Visits);
            for (int i = 0; i < total; i++)
            {
                int index = i;
                bool visited = (mask & (1 << i)) != 0;
                float width = 800f / total;
                var button = Object.Instantiate(page.more, page.card, false);
                button.name = "Paspor " + Names[i];
                button.onClick = new Button.ButtonClickedEvent();
                button.onClick.AddListener(() => choose(index));
                var rect = (RectTransform)button.transform;
                rect.anchoredPosition = new Vector2(width * (i + .5f) - 400, 64);
                rect.sizeDelta = new Vector2(width - 10, 170);
                var image = new GameObject("Stempel", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
                image.transform.SetParent(rect, false);
                image.rectTransform.anchoredPosition = new Vector2(0, 24);
                image.rectTransform.sizeDelta = new Vector2(110, 110);
                image.raycastTarget = false;
                seals[i] = Seal(i, visited);
                image.texture = seals[i];
                var label = labels[i] = button.GetComponentInChildren<Text>();
                label.text = Names[i];
                label.rectTransform.anchoredPosition = new Vector2(0, -56);
                label.rectTransform.sizeDelta = new Vector2(width - 12, 51);
            }
            var line = new GameObject("Marker dipilih", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            line.raycastTarget = false;
            line.color = new Color32(224, 147, 36, 255);
            underline = line.rectTransform;
            underline.SetParent(page.card, false);
            underline.sizeDelta = new Vector2(132, 6);
        }

        public void Select(int index)
        {
            for (int i = 0; i < labels.Length; i++)
                labels[i].color = i == index ? new Color32(16, 47, 84, 255) : new Color32(84, 99, 111, 255);
            underline.anchoredPosition = new Vector2(800f / labels.Length * (index + .5f) - 400, -24);
        }

        public void RefreshSetting()
        {
            page.more.GetComponentInChildren<Text>().text = CampusNarration.Automatic
                ? "Narasi otomatis aktif   ·   Matikan" : "Narasi otomatis mati   ·   Aktifkan";
        }

        // Small architectural ink stamps. Draw once when the passport opens.
        static Texture2D Seal(int building, bool visited)
        {
            const int size = 160;
            var ink = visited ? new Color32(16, 68, 78, 255) : new Color32(128, 141, 149, 255);
            var paper = visited ? new Color32(233, 246, 240, 255) : new Color32(246, 247, 247, 255);
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = x - 79.5f, dy = y - 79.5f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                if (r > 77) continue;
                bool rim = visited ? r > 72 || (r > 65 && r < 68)
                    : r > 74 && Mathf.Cos(20 * Mathf.Atan2(dy, dx)) > -.3f;
                pixels[y * size + x] = rim ? ink : paper;
            }
            void Stroke(int x, int y, int u, int v, int weight = 2)
            {
                int len = Mathf.Max(Mathf.Abs(x - u), Mathf.Abs(y - v));
                for (int j = 0; j <= len; j++)
                {
                    int a = x + (u - x) * j / len, b = y + (v - y) * j / len;
                    for (int yy = b - weight; yy <= b + weight; yy++)
                    for (int xx = a - weight; xx <= a + weight; xx++) pixels[yy * size + xx] = ink;
                }
            }
            Stroke(36, 53, 124, 53);
            switch (building)
            {
                case 0:
                    Stroke(30, 86, 55, 112); Stroke(55, 112, 105, 112); Stroke(105, 112, 130, 86);
                    Stroke(30, 86, 130, 86);
                    for (int x = 44; x <= 116; x += 18) Stroke(x, 53, x, 85);
                    break;
                case 1:
                    Stroke(48, 53, 48, 119); Stroke(48, 119, 112, 119); Stroke(112, 119, 112, 53);
                    Stroke(94, 53, 94, 119);
                    for (int y = 65; y <= 105; y += 13)
                    { Stroke(58, y, 67, y); Stroke(76, y, 84, y); }
                    break;
                case 2:
                    Stroke(37, 53, 37, 92); Stroke(33, 92, 72, 92); Stroke(69, 92, 69, 53);
                    Stroke(81, 53, 81, 111); Stroke(81, 111, 122, 111); Stroke(122, 111, 122, 53);
                    Stroke(46, 77, 60, 77);
                    for (int y = 67; y <= 99; y += 15) Stroke(91, y, 111, y);
                    break;
                default:
                    Stroke(36, 53, 36, 108); Stroke(36, 108, 60, 108); Stroke(60, 108, 60, 76);
                    Stroke(60, 76, 100, 76); Stroke(100, 76, 100, 108); Stroke(100, 108, 124, 108);
                    Stroke(124, 108, 124, 53);
                    break;
            }
            if (visited)
            {
                ink = new Color32(163, 87, 12, 255);
                Stroke(68, 38, 77, 30, 3); Stroke(77, 30, 94, 44, 3);
            }
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, true);
            texture.SetPixels32(pixels);
            texture.Apply(true, true);
            return texture;
        }

        public void Dispose()
        {
            foreach (var seal in seals)
                if (Application.isPlaying) Object.Destroy(seal);
                else Object.DestroyImmediate(seal);
        }
    }
}
