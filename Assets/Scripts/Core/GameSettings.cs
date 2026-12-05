using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace GTAKhan
{
    public enum GameLanguage { English = 0, Urdu = 1 }
    public enum GraphicsPreset { Low = 0, Medium = 1, High = 2 }

    /// <summary>
    /// All user settings, stored in PlayerPrefs. Anything that listens for changes
    /// (AudioManager, FPS counter) subscribes to <see cref="Changed"/>.
    /// </summary>
    public static class GameSettings
    {
        public static event Action Changed;

        const string P = "gtakhan.";
        static int nativeW, nativeH;

        static float GetF(string k, float d) { return PlayerPrefs.GetFloat(P + k, d); }
        static int GetI(string k, int d) { return PlayerPrefs.GetInt(P + k, d); }
        static bool GetB(string k, bool d) { return PlayerPrefs.GetInt(P + k, d ? 1 : 0) == 1; }
        static void SetF(string k, float v) { PlayerPrefs.SetFloat(P + k, v); if (Changed != null) Changed(); }
        static void SetI(string k, int v) { PlayerPrefs.SetInt(P + k, v); if (Changed != null) Changed(); }
        static void SetB(string k, bool v) { SetI(k, v ? 1 : 0); }

        // ---- Audio ----
        public static float MasterVolume { get { return GetF("master", 1f); } set { SetF("master", Mathf.Clamp01(value)); } }
        public static float MusicVolume { get { return GetF("music", 0.7f); } set { SetF("music", Mathf.Clamp01(value)); } }
        public static float SfxVolume { get { return GetF("sfx", 0.9f); } set { SetF("sfx", Mathf.Clamp01(value)); } }
        public static float VoiceVolume { get { return GetF("voice", 1f); } set { SetF("voice", Mathf.Clamp01(value)); } }

        // ---- Subtitles / language ----
        public static bool SubtitlesEnabled { get { return GetB("subs", true); } set { SetB("subs", value); } }
        /// <summary>0 = small, 1 = medium, 2 = large.</summary>
        public static int SubtitleSize { get { return GetI("subsize", 1); } set { SetI("subsize", Mathf.Clamp(value, 0, 2)); } }
        public static GameLanguage Language { get { return (GameLanguage)GetI("lang", 0); } set { SetI("lang", (int)value); } }

        // ---- Graphics ----
        public static GraphicsPreset Graphics { get { return (GraphicsPreset)GetI("gfx", 1); } set { SetI("gfx", (int)value); } }
        public static int TargetFps { get { return GetI("fps", 30); } set { SetI("fps", value >= 60 ? 60 : 30); } }
        /// <summary>0.5 - 1.0. Renders the 3D world at a lower resolution on weak phones.</summary>
        public static float ResolutionScale { get { return GetF("resscale", 1f); } set { SetF("resscale", Mathf.Clamp(value, 0.5f, 1f)); } }
        public static bool Shadows { get { return GetB("shadows", true); } set { SetB("shadows", value); } }
        public static bool ShowFps { get { return GetB("showfps", false); } set { SetB("showfps", value); } }

        /// <summary>First launch: pick sensible defaults from the phone's RAM.</summary>
        public static void EnsureDefaults()
        {
            if (PlayerPrefs.HasKey(P + "init")) return;
            int ram = SystemInfo.systemMemorySize; // MB
            GraphicsPreset preset = ram < 3500 ? GraphicsPreset.Low : (ram < 6500 ? GraphicsPreset.Medium : GraphicsPreset.High);
            PlayerPrefs.SetInt(P + "gfx", (int)preset);
            PlayerPrefs.SetInt(P + "fps", preset == GraphicsPreset.High ? 60 : 30);
            PlayerPrefs.SetInt(P + "shadows", preset == GraphicsPreset.Low ? 0 : 1);
            PlayerPrefs.SetFloat(P + "resscale", preset == GraphicsPreset.Low ? 0.75f : 1f);
            PlayerPrefs.SetInt(P + "init", 1);
            PlayerPrefs.Save();
        }

        public static void ApplyAll()
        {
            ApplyGraphics();
        }

        public static void ApplyGraphics()
        {
            int levels = QualitySettings.names.Length;
            int level;
            switch (Graphics)
            {
                case GraphicsPreset.Low: level = 0; break;
                case GraphicsPreset.Medium: level = Mathf.Clamp(levels / 2 - 1, 0, levels - 1); break;
                default: level = Mathf.Clamp(levels - 3, 0, levels - 1); break;
            }
            QualitySettings.SetQualityLevel(level, true);
            QualitySettings.vSyncCount = 0;
            QualitySettings.antiAliasing = Graphics == GraphicsPreset.High ? 2 : 0;
            QualitySettings.shadowDistance = Graphics == GraphicsPreset.High ? 220f : (Graphics == GraphicsPreset.Medium ? 150f : 90f);
            QualitySettings.shadows = Shadows
                ? (Graphics == GraphicsPreset.Low ? ShadowQuality.HardOnly : ShadowQuality.All)
                : ShadowQuality.Disable;
            Application.targetFrameRate = TargetFps;
            ApplyResolution();
        }

        public static void ApplyResolution()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (nativeW == 0)
            {
                int a = Display.main.systemWidth, b = Display.main.systemHeight;
                nativeW = Mathf.Max(a, b);
                nativeH = Mathf.Min(a, b);
            }
            int w = Mathf.RoundToInt(nativeW * ResolutionScale);
            int h = Mathf.RoundToInt(nativeH * ResolutionScale);
            if (Screen.width != w || Screen.height != h) Screen.SetResolution(w, h, true);
#endif
        }

        public static void Save() { PlayerPrefs.Save(); }
    }
}
