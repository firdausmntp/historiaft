using UnityEngine;
using UnityEngine.UI;

namespace Historia
{
    // The submenus reuse the home card, retaining its safe-area layout in both orientations.
    public sealed class HistoriaMenu : MonoBehaviour
    {
        public Button quiz;
        public string team;
        public string course;
        public string[] members;

        enum View { Home, About, Team, Question, Feedback, Score }
        View view;
        HistoriaPage page;
        string homeKicker, homeTitle, homeBody;
        static readonly string[] Prompts = {
            "Pada 2021, warga FT berkumpul di aula untuk meluncurkan buku sejarah fakultas. Ketuk miniatur untuk melihat tugunya.",
            "Dari balik kaca biru terlihat tangga Dekanat. Putar gedung untuk melihat deretan jendela di sisi kirinya.",
            "Sejak 2013, kampus Cilegon menjadi rumah CoE Industri Petrokimia. Temukan namanya di sisi gedung putih.",
            "Mengapa disebut Letter U? Miringkan miniatur sampai kamu bisa melihat bentuk atapnya dari atas."
        };

        public void ShowBuilding(int index)
        {
            homeKicker = $"FT UNTIRTA    /    CILEGON    /    0{index + 1}";
            homeBody = Prompts[index];
            if (view != View.Home) return;
            page.kicker.text = homeKicker;
            page.body.text = homeBody;
        }
        int question, score, homeBuilding;
        Vector2 titleSize, bodySize, titlePosition, bodyPosition;

        static readonly (int Building, string Prompt, string A, string B, bool IsA, string Detail)[] Questions = {
            (0, "Apa yang diluncurkan saat Dies Natalis ke-37 di aula FT?", "Buku sejarah FT", "Gedung CoE", true,
                "Pada 29 November 2021, FT meluncurkan buku perdana Sejarah Fakultas Teknik Untirta di aula kampus Cilegon."),
            (1, "Kapan Gedung Dekanat FT diresmikan?", "2015", "2017", false,
                "Pembangunan tahap awal selesai pada 2015. Menristekdikti meresmikan gedung ini pada 20 Maret 2017."),
            (2, "Industri apa yang menjadi fokus pendidikan dan riset CoE di Cilegon?", "Petrokimia", "Tekstil", true,
                "CoE Industri Petrokimia pindah ke kampus Cilegon pada 2013. Pembangunan gedungnya selesai pada 2014."),
            (3, "Di mana staf FT berlatih Word dan Excel pada Januari 2020?", "Aula", "Lab Letter U", false,
                "Pelatihan berlangsung pada 30 Januari 2020 di laboratorium komputer Gedung Letter U.")
        };

        public void Bind(HistoriaPage owner)
        {
            page = owner;
            homeTitle = page.title.text.Replace("#1A619F", "#94500E");
            page.title.text = homeTitle;
            page.campus.TapModel = _ => { if (view == View.Home) page.Explore(false); };
            titleSize = page.title.rectTransform.sizeDelta;
            titlePosition = page.title.rectTransform.anchoredPosition;
            bodySize = page.body.rectTransform.sizeDelta;
            bodyPosition = page.body.rectTransform.anchoredPosition;
            quiz.onClick.AddListener(StartQuiz);
            page.headerAction.onClick.AddListener(() => {
                if (view == View.Home) About(); else Back();
            });
            page.primary.onClick.AddListener(() => Choose(true));
            page.secondary.onClick.AddListener(() => Choose(false));
            page.more.onClick.AddListener(() => {
                if (view == View.Home) page.Explore(false);
                else if (view == View.About) Application.OpenURL("https://ft.untirta.ac.id/");
                else Back();
            });
        }

        void Card(View next, string label, string heading, string description, string left, string right)
        {
            view = next;
            bool home = next == View.Home;
            bool teamPage = next == View.Team;
            page.title.rectTransform.sizeDelta = teamPage ? new Vector2(800, 100) : titleSize;
            page.title.rectTransform.anchoredPosition = teamPage ? new Vector2(0, 210) : titlePosition;
            page.body.rectTransform.sizeDelta = teamPage ? new Vector2(800, 292) : bodySize;
            page.body.rectTransform.anchoredPosition = teamPage ? new Vector2(0, -7) : bodyPosition;
            page.kicker.text = label;
            page.title.text = heading;
            page.body.text = description;
            page.leftLabel.text = left;
            page.rightLabel.text = right;
            page.headerAction.GetComponentInChildren<Text>().text = home ? "Tentang" : "Menu utama";
            quiz.gameObject.SetActive(home);
            page.switcher.gameObject.SetActive(home || next == View.About || teamPage);
            page.more.gameObject.SetActive(home || next == View.About);
            page.more.GetComponentInChildren<Text>(true).text =
                home ? "Jelajahi 3D tanpa kamera" : "Buka situs FT Untirta";
        }

        void About()
        {
            Card(View.About, course, "HISTORIA FT",
                "Jelajahi sejarah Fakultas Teknik Untirta di Cilegon lewat tur, foto arsip, dan empat miniatur 3D. Arahkan kamera ke foto marker untuk melihat gedung dalam AR.",
                "Tim penyusun", "Panduan AR");
        }

        void Choose(bool left)
        {
            switch (view)
            {
                case View.Home:
                    page.Open(left ? HistoriaPage.Page.TurSejarah : HistoriaPage.Page.PindaiMarker);
                    break;
                case View.About:
                    if (left)
                        Card(View.Team, course, team, string.Join("\n", members), "Tentang", "Mulai kuis");
                    else page.Open(HistoriaPage.Page.PindaiMarker);
                    break;
                case View.Team:
                    if (left) About(); else StartQuiz();
                    break;
                case View.Question:
                    var q = Questions[question];
                    bool correct = q.IsA == left;
                    if (correct) score++;
                    Card(View.Feedback, $"KUIS    /    {question + 1} DARI {Questions.Length}",
                        correct ? "Tepat!" : "Belum tepat", q.Detail,
                        question + 1 == Questions.Length ? "Lihat skor" : "Soal berikutnya", "Menu utama");
                    break;
                case View.Feedback:
                    if (!left) Back();
                    else if (++question < Questions.Length) Ask();
                    else Card(View.Score, "KUIS SEJARAH FT", $"{score} dari {Questions.Length}",
                        score == Questions.Length ? "Semua jawaban benar! Buka Pindai Marker untuk menjelajahi kampus dalam AR." :
                        "Buka Tur Sejarah untuk menelusuri lagi kisah tiap gedung, lalu coba kembali.",
                        "Ulangi kuis", "Tur Sejarah");
                    break;
                case View.Score:
                    if (left) StartQuiz(); else page.Open(HistoriaPage.Page.TurSejarah);
                    break;
            }
        }

        void StartQuiz()
        {
            if (view != View.Score) homeBuilding = page.campus.Index;
            score = question = 0;
            Ask();
        }

        void Ask()
        {
            var q = Questions[question];
            page.campus.Show(q.Building);
            Card(View.Question, $"KUIS SEJARAH FT    /    {question + 1} DARI {Questions.Length}",
                q.Prompt, "Pilih satu jawaban untuk melihat penjelasannya.", q.A, q.B);
        }

        public void Back()
        {
            if (view == View.Home) return;
            if (view == View.Question || view == View.Feedback || view == View.Score)
                page.campus.Show(homeBuilding);
            Card(View.Home, homeKicker, homeTitle, homeBody, "Mulai Tur", "Pindai Marker");
        }
    }
}
