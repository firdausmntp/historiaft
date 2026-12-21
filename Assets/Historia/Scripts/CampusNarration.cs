using UnityEngine;
using UnityEngine.UI;

namespace Historia
{
    internal sealed class CampusNarration
    {
        const string Preference = "HistoriaFT.narasiOtomatis";
        public static bool Automatic
        {
            get => PlayerPrefs.GetInt(Preference, 1) != 0;
            set
            {
                PlayerPrefs.SetInt(Preference, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        readonly HistoriaPage page;
        readonly AudioSource source;
        readonly Button control;
        readonly Text label;
        readonly RectTransform progress;
        readonly bool[] heard;
        int current = -1, lastSecond = -1;
        bool paused, playing;

        public CampusNarration(HistoriaPage owner)
        {
            page = owner;
            heard = new bool[page.narration.Length];
            source = page.gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            source.loop = false;
            control = Object.Instantiate(page.more, page.card, false);
            control.name = "Pemandu audio";
            control.onClick = new Button.ButtonClickedEvent();
            control.onClick.AddListener(Toggle);
            label = control.GetComponentInChildren<Text>(true);
            Place(page.more, 205);
            Place(control, -205);

            var bar = new GameObject("Posisi narasi", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            bar.color = new Color32(209, 132, 23, 255);
            bar.raycastTarget = false;
            progress = bar.rectTransform;
            progress.SetParent(control.transform, false);
            progress.pivot = new Vector2(0, .5f);
            progress.anchoredPosition = new Vector2(-129, -28);
            progress.sizeDelta = new Vector2(0, 4);
        }

        static void Place(Button button, int x)
        {
            var rect = (RectTransform)button.transform;
            rect.anchoredPosition = new Vector2(x, -345);
            rect.sizeDelta = new Vector2(390, 84);
            button.GetComponentInChildren<Text>(true).rectTransform.sizeDelta = new Vector2(386, 72);
        }

        public void Select(int index)
        {
            if (current == index) return;
            source.Stop();
            current = index;
            source.clip = page.narration[index];
            playing = paused = false;
            UpdateLabel();
        }

        public void Tick(bool scanning, bool ready)
        {
            bool available = source.clip && (!scanning || page.campus.HasMarker || heard[current]);
            if (control.gameObject.activeSelf != available) control.gameObject.SetActive(available);
            if (!available) return;
            if (ready && !heard[current] && Automatic) Toggle();
            if (!playing) return;
            if (!source.isPlaying && !AudioListener.pause)
            {
                playing = false;
                UpdateLabel();
                return;
            }
            progress.sizeDelta = new Vector2(258 * source.time / source.clip.length, 4);
            if (Mathf.FloorToInt(source.time) != lastSecond) UpdateLabel();
        }

        void Toggle()
        {
            if (!source.clip) return;
            if (playing)
            {
                source.Pause();
                paused = true;
                playing = false;
            }
            else
            {
                if (paused) source.UnPause();
                else source.Play();
                heard[current] = true;
                playing = true;
                paused = false;
            }
            UpdateLabel();
        }

        void UpdateLabel()
        {
            if (playing)
            {
                lastSecond = Mathf.FloorToInt(source.time);
                label.text = $"Jeda   {lastSecond / 60}:{lastSecond % 60:00}";
            }
            else if (paused) label.text = "Lanjutkan narasi";
            else
            {
                progress.sizeDelta = new Vector2(0, 4);
                label.text = heard[current] ? "Ulangi narasi" : "Putar narasi";
            }
        }

        public void Fullscreen(bool expanded)
        {
            // Preserve access to pause while the story card is hidden.
            var rect = (RectTransform)control.transform;
            rect.SetParent(expanded ? page.stage : page.card, false);
            rect.anchorMin = rect.anchorMax = expanded ? new Vector2(.5f, 0) : new Vector2(.5f, .5f);
            rect.anchoredPosition = expanded ? new Vector2(0, 58) : new Vector2(-205, -345);
            control.image.color = expanded ? Color.white : Color.clear;
        }
    }
}
