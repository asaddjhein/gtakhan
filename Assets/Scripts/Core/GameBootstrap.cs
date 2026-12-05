using UnityEngine;

namespace GTAKhan
{
    /// <summary>
    /// Runs automatically before the first scene loads (no scene setup needed).
    /// Applies saved settings and creates the persistent services object.
    /// </summary>
    public static class GameBootstrap
    {
        static bool done;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Init()
        {
            if (done) return;
            done = true;

            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Screen.orientation = ScreenOrientation.AutoRotation;
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;

            GameSettings.EnsureDefaults();
            GameSettings.ApplyAll();

            GameObject host = new GameObject("[GTA KHAN Services]");
            Object.DontDestroyOnLoad(host);
            host.AddComponent<AudioManager>();
            host.AddComponent<ScreenFader>();
            host.AddComponent<KhanServices>();
        }
    }

    /// <summary>Lives on the services object: FPS overlay and auto-save on Android pause/quit.</summary>
    public class KhanServices : MonoBehaviour
    {
        float accum, shown;
        int frames;
        GUIStyle style;

        void Update()
        {
            accum += Time.unscaledDeltaTime;
            frames++;
            if (accum >= 0.5f)
            {
                shown = frames / accum;
                accum = 0f;
                frames = 0;
            }
            // Count play time only while a save profile is loaded.
            if (SaveSystem.Current != null && UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == GameConstants.SceneCity)
                SaveSystem.Current.playTimeSeconds += Time.unscaledDeltaTime;
        }

        void OnGUI()
        {
            if (!GameSettings.ShowFps) return;
            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label);
                style.fontStyle = FontStyle.Bold;
                style.normal.textColor = Color.yellow;
            }
            style.fontSize = Mathf.Max(18, Screen.height / 30);
            GUI.Label(new Rect(20, 10, 400, style.fontSize * 2), shown.ToString("0") + " FPS", style);
        }

        void OnApplicationPause(bool paused) { if (paused) SaveSystem.Save(); }
        void OnApplicationQuit() { SaveSystem.Save(); }
    }
}
