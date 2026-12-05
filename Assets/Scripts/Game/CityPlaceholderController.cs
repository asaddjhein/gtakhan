using System;
using UnityEngine;
using UnityEngine.UI;

namespace GTAKhan
{
    /// <summary>
    /// Stage 1 test scene named "City". It proves the whole flow works on a phone: New Game / Continue,
    /// scene loading, saving and loading. The playable open world replaces this scene's content in Stage 2.
    /// </summary>
    public class CityPlaceholderController : MonoBehaviour
    {
        static readonly Vector3 Center = new Vector3(-4.5f, 1.3f, 60f);

        Camera cam;
        Text info;
        Text toast;
        float toastUntil;
        float infoTimer;

        void Start()
        {
            UIFactory.EnsureEventSystem();
            SaveSystem.GetOrCreate();
            if (AudioManager.Instance != null) AudioManager.Instance.StopMusic(0.3f);

            GameObject camGo = new GameObject("CityCamera");
            camGo.tag = "MainCamera";
            cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 600f;
            cam.fieldOfView = 55f;
            CityBackdrop.ApplyDusk(cam);
            CityBackdrop.CreateSun();
            CityBackdrop.Build(transform, 320f);

            GameObject car = CarFactory.Create("KhanCar", new Color(0.04f, 0.04f, 0.05f), true, true);
            car.transform.SetParent(transform, false);
            car.transform.position = new Vector3(-3.2f, 0f, 60f);
            foreach (Light l in car.GetComponentsInChildren<Light>()) l.intensity = 2.5f;

            GameObject khan = KhanModel.Create();
            khan.transform.SetParent(transform, false);
            khan.transform.position = new Vector3(-6.2f, 0.3f, 58f);

            BuildUi();
            Refresh();
            ScreenFader.ClearIfIdle(0.8f);
        }

        void BuildUi()
        {
            Canvas canvas = UIFactory.CreateCanvas("CityCanvas", 100);
            canvas.transform.SetParent(transform, false);

            Image panel = UIFactory.Img(canvas.transform, "InfoPanel", new Color(0f, 0f, 0f, 0.55f), UIFactory.Rounded, true);
            UIFactory.Anchor(panel.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(30f, -30f), new Vector2(620f, 250f));
            info = UIFactory.Label(panel.transform, "Info", "", 30, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold);
            UIFactory.Stretch(info.rectTransform);
            info.rectTransform.offsetMin = new Vector2(24f, 10f);
            info.rectTransform.offsetMax = new Vector2(-24f, -10f);

            Text title = UIFactory.Label(canvas.transform, "Title", "STAGE 1 TEST CITY  -  the open world is built here in Stage 2", 28, UIFactory.Accent, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(1300f, 50f));
            title.rectTransform.anchoredPosition += new Vector2(160f, 0f);

            Button add = UIFactory.MakeButton(canvas.transform, "+$1,000 (TEST)", new Vector2(340f, 80f), AddMoney, 30);
            UIFactory.Anchor((RectTransform)add.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(30f, 30f), new Vector2(340f, 80f));
            Button save = UIFactory.MakeButton(canvas.transform, "SAVE NOW", new Vector2(300f, 80f), SaveNow, 30);
            UIFactory.Anchor((RectTransform)save.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(390f, 30f), new Vector2(300f, 80f));
            Button menu = UIFactory.MakeButton(canvas.transform, "MAIN MENU", new Vector2(300f, 80f), GoMenu, 30);
            UIFactory.Anchor((RectTransform)menu.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-30f, 30f), new Vector2(300f, 80f));

            toast = UIFactory.Label(canvas.transform, "Toast", "", 34, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.Anchor(toast.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 140f), new Vector2(900f, 60f));
        }

        void Update()
        {
            float t = Time.time * 0.12f;
            Vector3 pos = Center + new Vector3(Mathf.Sin(t) * 9f, 1.4f, Mathf.Cos(t) * 9f);
            cam.transform.position = pos;
            cam.transform.rotation = Quaternion.LookRotation(Center - pos);

            infoTimer -= Time.unscaledDeltaTime;
            if (infoTimer <= 0f) { Refresh(); infoTimer = 0.5f; }
            if (toast.text.Length > 0 && Time.unscaledTime > toastUntil) toast.text = "";

            if (InputCompat.BackPressed()) GoMenu();
        }

        void Refresh()
        {
            SaveData d = SaveSystem.Current;
            if (d == null) return;
            TimeSpan ts = TimeSpan.FromSeconds(d.playTimeSeconds);
            info.text = d.playerName + "\nMoney: $" + d.money.ToString("N0") +
                        "\nMission: " + (d.currentMissionIndex + 1) + " / " + MissionCatalog.All.Length +
                        "\nPlay time: " + (int)ts.TotalMinutes + "m " + ts.Seconds + "s";
        }

        void AddMoney()
        {
            SaveSystem.Current.money += 1000;
            Refresh();
        }

        void SaveNow()
        {
            SaveSystem.Save();
            toast.text = "GAME SAVED";
            toastUntil = Time.unscaledTime + 1.5f;
        }

        void GoMenu()
        {
            SaveSystem.Save();
            ScreenFader.LoadScene(GameConstants.SceneMenu);
        }
    }
}
