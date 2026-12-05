using System;
using UnityEngine;
using UnityEngine.UI;

namespace GTAKhan
{
    /// <summary>
    /// Main menu: a living dusk street behind KHAN and his car, with CONTINUE / NEW GAME / MISSIONS /
    /// SETTINGS / QUIT. Add to one empty GameObject in the "MainMenu" scene (the Setup menu does it).
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        // Camera framing (tweak these to re-compose the background shot).
        static readonly Vector3 CamBase = new Vector3(-9f, 1.5f, 50f);
        static readonly Vector3 CamLook = new Vector3(-5.8f, 1.4f, 66f);

        Canvas canvas;
        Camera cam;
        GameObject modal;
        Button continueBtn;
        Text saveInfo;
        Transform[] traffic;
        float[] trafficSpeed;

        void Start()
        {
            UIFactory.EnsureEventSystem();
            BuildWorld();
            BuildUi();
            StartCoroutine(ProceduralAudio.MakeAsync("MenuTheme", () => ProceduralAudio.RenderMenuTheme(32f), clip =>
            {
                if (clip != null && AudioManager.Instance != null) AudioManager.Instance.PlayMusic(clip, 2f, true);
            }));
            ScreenFader.ClearIfIdle(0.8f);
        }

        // ------------------------------------------------------------------ world
        void BuildWorld()
        {
            GameObject camGo = new GameObject("MenuCamera");
            camGo.tag = "MainCamera";
            cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 600f;
            cam.fieldOfView = 48f;
            CityBackdrop.ApplyDusk(cam);
            CityBackdrop.CreateSun();
            CityBackdrop.Build(transform, 320f);
            CinematicFx.Smoke(transform, new Vector3(0f, 0.5f, 100f), 40f, 4f, new Color(0.95f, 0.65f, 0.45f, 0.35f));

            GameObject car = CarFactory.Create("KhanCar", new Color(0.04f, 0.04f, 0.05f), true, true);
            car.transform.SetParent(transform, false);
            car.transform.position = new Vector3(-3.2f, 0f, 66f);
            foreach (Light l in car.GetComponentsInChildren<Light>()) l.intensity = 2.5f;

            GameObject khan = KhanModel.Create();
            khan.transform.SetParent(transform, false);
            khan.transform.position = new Vector3(-5.3f, 0f, 64f);
            khan.transform.rotation = Quaternion.Euler(0f, 25f, 0f);

            Color[] paints = { new Color(0.75f, 0.75f, 0.78f), new Color(0.65f, 0.12f, 0.12f), new Color(0.12f, 0.25f, 0.45f) };
            traffic = new Transform[paints.Length];
            trafficSpeed = new float[paints.Length];
            for (int i = 0; i < paints.Length; i++)
            {
                GameObject c = CarFactory.Create("Traffic" + i, paints[i], false, false);
                c.transform.SetParent(transform, false);
                c.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                c.transform.position = new Vector3(3.2f, 0f, 90f + i * 70f);
                traffic[i] = c.transform;
                trafficSpeed[i] = 9f + i * 2f;
            }
        }

        void Update()
        {
            float t = Time.unscaledTime, dt = Time.unscaledDeltaTime;
            Vector3 pos = CamBase + new Vector3(Mathf.Sin(t * 0.2f) * 0.8f, Mathf.Sin(t * 0.13f) * 0.15f, Mathf.Sin(t * 0.1f) * 2f);
            cam.transform.position = pos + CinematicFx.Shake(t, 0.03f, 0.5f);
            cam.transform.rotation = Quaternion.LookRotation(CamLook - pos);

            for (int i = 0; i < traffic.Length; i++)
            {
                Vector3 p = traffic[i].position;
                p.z -= trafficSpeed[i] * dt;
                if (p.z < -80f) p.z += 400f;
                traffic[i].position = p;
            }

            if (InputCompat.BackPressed())
            {
                if (modal != null) CloseModal();
                else ShowConfirm("QUIT GAME?", "Do you want to exit GTA KHAN?", "QUIT", Quit);
            }
        }

        // ------------------------------------------------------------------ main ui
        void BuildUi()
        {
            canvas = UIFactory.CreateCanvas("MenuCanvas", 100);
            canvas.transform.SetParent(transform, false);

            Image side = UIFactory.Img(canvas.transform, "SidePanel", new Color(0f, 0f, 0f, 0.5f));
            side.rectTransform.anchorMin = new Vector2(0f, 0f);
            side.rectTransform.anchorMax = new Vector2(0.4f, 1f);
            side.rectTransform.offsetMin = Vector2.zero;
            side.rectTransform.offsetMax = Vector2.zero;
            CinematicFx.Vignette(canvas.transform);

            TitleLogo logo = TitleLogo.Create(canvas.transform, GameConstants.GameTitle, 110, 6);
            UIFactory.Anchor(logo.Root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -40f), logo.Root.sizeDelta);
            logo.StartShineLoop(5f);
            UISlideIn slide = logo.gameObject.AddComponent<UISlideIn>();
            slide.fromOffset = new Vector2(-200f, 0f);

            Text tag = UIFactory.Label(canvas.transform, "Tagline", GameConstants.Tagline, 25, UIFactory.Accent, TextAnchor.MiddleLeft, FontStyle.Bold);
            UIFactory.Anchor(tag.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60f, -225f), new Vector2(700f, 44f));

            RectTransform col = UIFactory.Rect("Buttons", canvas.transform);
            UIFactory.Anchor(col, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(60f, -70f), new Vector2(560f, 520f));
            VerticalLayoutGroup v = col.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = 14f;
            v.childAlignment = TextAnchor.UpperLeft;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;

            continueBtn = AddButton(col, "CONTINUE", OnContinue);
            AddButton(col, "NEW GAME", OnNewGame);
            AddButton(col, "MISSIONS", OpenMissions);
            AddButton(col, "SETTINGS", OpenSettings);
            AddButton(col, "QUIT", () => ShowConfirm("QUIT GAME?", "Do you want to exit GTA KHAN?", "QUIT", Quit));

            saveInfo = UIFactory.Label(canvas.transform, "SaveInfo", "", 24, UIFactory.TextDim, TextAnchor.MiddleLeft);
            UIFactory.Anchor(saveInfo.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(60f, 70f), new Vector2(700f, 40f));

            Text build = UIFactory.Label(canvas.transform, "Build", GameConstants.BuildLabel, 22, UIFactory.TextDim, TextAnchor.LowerRight);
            UIFactory.Anchor(build.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-30f, 20f), new Vector2(700f, 36f));

            RefreshSaveState();
        }

        Button AddButton(Transform parent, string label, UnityEngine.Events.UnityAction action)
        {
            Button b = UIFactory.MakeButton(parent, label, new Vector2(560f, 84f), action, 36);
            UIFactory.Layout(b.gameObject, 560f, 84f);
            return b;
        }

        void RefreshSaveState()
        {
            bool has = SaveSystem.HasSave();
            continueBtn.interactable = has;
            if (has)
            {
                SaveData d = SaveSystem.Load();
                if (d != null)
                {
                    TimeSpan ts = TimeSpan.FromSeconds(d.playTimeSeconds);
                    saveInfo.text = "SAVED GAME  |  $" + d.money.ToString("N0") + "  |  " + (int)ts.TotalHours + "h " + ts.Minutes + "m played";
                    return;
                }
            }
            saveInfo.text = "NO SAVED GAME";
        }

        // ------------------------------------------------------------------ actions
        void OnContinue()
        {
            if (SaveSystem.Load() == null) SaveSystem.NewGame();
            StartGame();
        }

        void OnNewGame()
        {
            if (SaveSystem.HasSave())
                ShowConfirm("START NEW GAME?", "This erases your current progress.", "ERASE & START", () => { SaveSystem.NewGame(); StartGame(); });
            else
            {
                SaveSystem.NewGame();
                StartGame();
            }
        }

        void StartGame()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.StopMusic(0.6f);
            ScreenFader.LoadScene(GameConstants.SceneCity);
        }

        void Quit()
        {
            GameSettings.Save();
            SaveSystem.Save();
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        // ------------------------------------------------------------------ modal panels
        RectTransform OpenModal(string title, Vector2 size)
        {
            CloseModal();
            modal = UIFactory.Rect("Modal", canvas.transform).gameObject;
            UIFactory.Stretch((RectTransform)modal.transform);
            Image dim = modal.AddComponent<Image>();
            dim.color = new Color(0f, 0f, 0f, 0.7f);
            dim.raycastTarget = true; // swallow clicks behind the panel

            Image panel = UIFactory.Img(modal.transform, "Panel", UIFactory.PanelColor, UIFactory.Rounded, true);
            UIFactory.Anchor(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size);

            Text t = UIFactory.Label(panel.transform, "Title", title, 44, UIFactory.Accent, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.Anchor(t.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -24f), new Vector2(size.x - 80f, 70f));

            RectTransform content = UIFactory.Rect("Content", panel.transform);
            content.anchorMin = Vector2.zero;
            content.anchorMax = Vector2.one;
            content.offsetMin = new Vector2(40f, 130f);
            content.offsetMax = new Vector2(-40f, -110f);
            return content;
        }

        Button ModalButton(Transform panel, string label, UnityEngine.Events.UnityAction action, float x)
        {
            Button b = UIFactory.MakeButton(panel, label, new Vector2(320f, 76f), action, 32);
            UIFactory.Anchor((RectTransform)b.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(x, 28f), new Vector2(320f, 76f));
            return b;
        }

        void CloseModal()
        {
            if (modal != null) Destroy(modal);
            modal = null;
            GameSettings.Save();
        }

        void OpenSettings()
        {
            RectTransform content = OpenModal("SETTINGS", new Vector2(1100f, 800f));
            ModalButton(content.parent, "BACK", CloseModal, 0f);
            RectTransform list = UIFactory.MakeScroll(content);
            SettingsPanel.Build(list, () =>
                ShowConfirm("DELETE SAVE?", "Your saved game will be permanently deleted.", "DELETE", () =>
                {
                    SaveSystem.Delete();
                    CloseModal();
                    RefreshSaveState();
                }));
        }

        void OpenMissions()
        {
            RectTransform content = OpenModal("MISSIONS", new Vector2(1100f, 800f));
            ModalButton(content.parent, "BACK", CloseModal, 0f);
            SaveData save = SaveSystem.HasSave() ? SaveSystem.Load() : null;

            RectTransform list = UIFactory.MakeScroll(content);
            for (int i = 0; i < MissionCatalog.All.Length; i++)
            {
                MissionInfo m = MissionCatalog.All[i];
                string status = MissionCatalog.StatusOf(save, i);

                RectTransform row = UIFactory.Rect("Mission", list);
                UIFactory.Layout(row.gameObject, -1f, 118f);
                Image bg = UIFactory.Img(row, "Bg", status == "CURRENT" ? new Color(1f, 0.70f, 0.16f, 0.16f) : new Color(1f, 1f, 1f, 0.06f), UIFactory.Rounded, true);
                UIFactory.Stretch(bg.rectTransform);

                Color tc = status == "LOCKED" ? UIFactory.TextDim : Color.white;
                Text title = UIFactory.Label(row, "Title", (i + 1) + ".  " + m.title, 32, tc, TextAnchor.UpperLeft, FontStyle.Bold);
                title.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                title.rectTransform.anchorMax = new Vector2(0.72f, 1f);
                title.rectTransform.offsetMin = new Vector2(24f, 0f);
                title.rectTransform.offsetMax = new Vector2(0f, -8f);

                Text brief = UIFactory.Label(row, "Brief", m.brief, 24, UIFactory.TextDim, TextAnchor.UpperLeft);
                brief.rectTransform.anchorMin = new Vector2(0f, 0f);
                brief.rectTransform.anchorMax = new Vector2(0.72f, 0.55f);
                brief.rectTransform.offsetMin = new Vector2(24f, 8f);
                brief.rectTransform.offsetMax = Vector2.zero;

                Color sc = status == "DONE" ? new Color(0.3f, 0.85f, 0.4f) : (status == "CURRENT" ? UIFactory.Accent : UIFactory.TextDim);
                Text st = UIFactory.Label(row, "Status", status + "\n$" + m.reward.ToString("N0"), 28, sc, TextAnchor.MiddleRight, FontStyle.Bold);
                st.rectTransform.anchorMin = new Vector2(0.72f, 0f);
                st.rectTransform.anchorMax = new Vector2(1f, 1f);
                st.rectTransform.offsetMin = Vector2.zero;
                st.rectTransform.offsetMax = new Vector2(-20f, 0f);
            }
        }

        void ShowConfirm(string title, string message, string yesLabel, Action onYes)
        {
            RectTransform content = OpenModal(title, new Vector2(900f, 460f));
            Text msg = UIFactory.Label(content, "Msg", message, 34, Color.white, TextAnchor.MiddleCenter);
            UIFactory.Stretch(msg.rectTransform);
            ModalButton(content.parent, "CANCEL", CloseModal, -180f);
            ModalButton(content.parent, yesLabel, () => { CloseModal(); onYes(); }, 180f);
        }
    }
}
