using System;
using UnityEngine;
using UnityEngine.UI;

namespace GTAKhan
{
    /// <summary>
    /// Fills a scroll-list content rect with every setting. Used by the main menu now and by the in-game
    /// pause menu in a later stage. All values are stored through GameSettings.
    /// </summary>
    public static class SettingsPanel
    {
        const float RowHeight = 84f;

        public static void Build(RectTransform content, Action onDeleteSave)
        {
            Header(content, "AUDIO");
            AddSlider(content, "Master volume", GameSettings.MasterVolume, v => GameSettings.MasterVolume = v);
            AddSlider(content, "Music", GameSettings.MusicVolume, v => GameSettings.MusicVolume = v);
            AddSlider(content, "Sound effects", GameSettings.SfxVolume, v => GameSettings.SfxVolume = v);
            AddSlider(content, "Voices", GameSettings.VoiceVolume, v => GameSettings.VoiceVolume = v);

            Header(content, "SUBTITLES");
            AddToggle(content, "Show subtitles", () => GameSettings.SubtitlesEnabled, v => GameSettings.SubtitlesEnabled = v);
            AddChoice(content, "Subtitle size", new[] { "SMALL", "MEDIUM", "LARGE" },
                () => GameSettings.SubtitleSize, i => GameSettings.SubtitleSize = i);

            Header(content, "GRAPHICS");
            AddChoice(content, "Quality", new[] { "LOW", "MEDIUM", "HIGH" },
                () => (int)GameSettings.Graphics,
                i => { GameSettings.Graphics = (GraphicsPreset)i; GameSettings.ApplyGraphics(); });
            AddChoice(content, "Frame rate", new[] { "30 FPS", "60 FPS" },
                () => GameSettings.TargetFps >= 60 ? 1 : 0,
                i => { GameSettings.TargetFps = i == 1 ? 60 : 30; GameSettings.ApplyGraphics(); });
            AddChoice(content, "Resolution", new[] { "50%", "75%", "100%" },
                () => GameSettings.ResolutionScale < 0.6f ? 0 : (GameSettings.ResolutionScale < 0.9f ? 1 : 2),
                i => { GameSettings.ResolutionScale = i == 0 ? 0.5f : (i == 1 ? 0.75f : 1f); GameSettings.ApplyResolution(); });
            AddToggle(content, "Shadows", () => GameSettings.Shadows, v => { GameSettings.Shadows = v; GameSettings.ApplyGraphics(); });
            AddToggle(content, "Show FPS counter", () => GameSettings.ShowFps, v => GameSettings.ShowFps = v);

            Header(content, "DATA");
            RectTransform row = Row(content, RowHeight);
            Text l = UIFactory.Label(row, "L", "Saved game", 30, Color.white, TextAnchor.MiddleLeft);
            UIFactory.Span(l.rectTransform, 0f, 0.38f);
            Button del = UIFactory.MakeButton(row, "DELETE SAVE", new Vector2(300f, 70f), () => { if (onDeleteSave != null) onDeleteSave(); }, 30);
            UIFactory.Span((RectTransform)del.transform, 0.40f, 1f);
        }

        // ------------------------------------------------------------------ row builders
        static RectTransform Row(RectTransform content, float height)
        {
            RectTransform row = UIFactory.Rect("Row", content);
            UIFactory.Layout(row.gameObject, -1f, height);
            return row;
        }

        static void Header(RectTransform content, string title)
        {
            RectTransform row = Row(content, 64f);
            Text t = UIFactory.Label(row, "Header", title, 30, UIFactory.Accent, TextAnchor.LowerLeft, FontStyle.Bold);
            UIFactory.Stretch(t.rectTransform);
        }

        static void AddSlider(RectTransform content, string label, float value, Action<float> set)
        {
            RectTransform row = Row(content, RowHeight);
            Text l = UIFactory.Label(row, "L", label, 30, Color.white, TextAnchor.MiddleLeft);
            UIFactory.Span(l.rectTransform, 0f, 0.38f);
            Text val = UIFactory.Label(row, "V", Mathf.RoundToInt(value * 100f) + "%", 28, UIFactory.TextDim, TextAnchor.MiddleRight);
            UIFactory.Span(val.rectTransform, 0.88f, 1f);
            Slider s = UIFactory.MakeSlider(row, value, v => { set(v); val.text = Mathf.RoundToInt(v * 100f) + "%"; });
            UIFactory.Span((RectTransform)s.transform, 0.40f, 0.86f);
        }

        static void AddToggle(RectTransform content, string label, Func<bool> get, Action<bool> set)
        {
            RectTransform row = Row(content, RowHeight);
            Text l = UIFactory.Label(row, "L", label, 30, Color.white, TextAnchor.MiddleLeft);
            UIFactory.Span(l.rectTransform, 0f, 0.38f);
            Button b = null;
            b = UIFactory.MakeButton(row, get() ? "ON" : "OFF", new Vector2(300f, 70f), () =>
            {
                bool n = !get();
                set(n);
                UIFactory.SetLabel(b, n ? "ON" : "OFF");
            }, 30);
            UIFactory.Span((RectTransform)b.transform, 0.40f, 1f);
        }

        static void AddChoice(RectTransform content, string label, string[] options, Func<int> get, Action<int> set)
        {
            RectTransform row = Row(content, RowHeight);
            Text l = UIFactory.Label(row, "L", label, 30, Color.white, TextAnchor.MiddleLeft);
            UIFactory.Span(l.rectTransform, 0f, 0.38f);
            Button b = null;
            b = UIFactory.MakeButton(row, options[Mathf.Clamp(get(), 0, options.Length - 1)], new Vector2(300f, 70f), () =>
            {
                int n = (get() + 1) % options.Length;
                set(n);
                UIFactory.SetLabel(b, options[n]);
            }, 30);
            UIFactory.Span((RectTransform)b.transform, 0.40f, 1f);
        }
    }
}
