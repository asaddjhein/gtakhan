using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace GTAKhan
{
    /// <summary>
    /// The GTA KHAN cinematic intro (~34 s): dusk aerial over Roshanabad, car chase down the main road,
    /// KHAN's hero shot, then the title slam with tagline. Subtitles follow the player's settings.
    /// Add this component to one empty GameObject in the "Intro" scene (the Setup menu does it for you).
    /// </summary>
    public class IntroController : MonoBehaviour
    {
        const float Length = 320f;     // road length
        const float Duration = 34f;
        const float HitTime = 27f;     // moment of the title slam (matches the music cue)

        sealed class SubLine
        {
            public readonly float start, end;
            public readonly string text;
            public SubLine(float s, float e, string t) { start = s; end = e; text = t; }
        }

        static readonly SubLine[] Lines =
        {
            new SubLine(1.0f, 5.5f, "Roshanabad. A city that never sleeps... and never forgives."),
            new SubLine(9.0f, 13.5f, "Everyone here is running from something."),
            new SubLine(14.0f, 17.0f, "Or toward something."),
            new SubLine(18.5f, 22.5f, "They call me Khan."),
            new SubLine(23.0f, 26.5f, "And this is my city.")
        };

        Camera cam;
        GameObject heroCar, hero;
        Light[] headlights;
        Transform[] traffic;
        float[] trafficSpeed;

        Text subtitle, tagline, caption;
        CanvasGroup subtitleGroup;
        Image flash;
        TitleLogo logo;

        float t0;
        bool started, skipped, finished;

        float Elapsed { get { return Time.unscaledTime - t0; } }

        void Start() { StartCoroutine(Run()); }

        IEnumerator Run()
        {
            UIFactory.EnsureEventSystem();
            BuildWorld();
            BuildUi();

            // The theme is synthesised on a worker thread while the screen is still black.
            AudioClip theme = null;
            yield return ProceduralAudio.MakeAsync("IntroTheme", () => ProceduralAudio.RenderIntroTheme(Duration, HitTime), c => theme = c);

            if (AudioManager.Instance != null && theme != null) AudioManager.Instance.PlayMusic(theme, 0.4f, false);
            t0 = Time.unscaledTime;
            started = true;
            if (ScreenFader.Instance != null) StartCoroutine(ScreenFader.Instance.Fade(0f, 1.6f));

            yield return Timeline();
            Finish();
        }

        // ------------------------------------------------------------------ world
        void BuildWorld()
        {
            GameObject camGo = new GameObject("IntroCamera");
            camGo.tag = "MainCamera";
            cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 600f;
            cam.fieldOfView = 55f;
            cam.transform.position = new Vector3(-4f, 26f, -50f);
            cam.transform.rotation = Quaternion.LookRotation(new Vector3(0f, 7f, 330f) - cam.transform.position);

            CityBackdrop.ApplyDusk(cam);
            CityBackdrop.CreateSun();
            CityBackdrop.Build(transform, Length);
            CinematicFx.Smoke(transform, new Vector3(0f, 0.5f, 120f), 40f, 4f, new Color(0.95f, 0.65f, 0.45f, 0.35f));
            CinematicFx.Smoke(transform, new Vector3(0f, 0.5f, 240f), 40f, 4f, new Color(0.95f, 0.65f, 0.45f, 0.35f));

            heroCar = CarFactory.Create("KhanCar", new Color(0.04f, 0.04f, 0.05f), true, true);
            heroCar.transform.SetParent(transform, false);
            headlights = heroCar.GetComponentsInChildren<Light>();
            heroCar.SetActive(false);

            hero = KhanModel.Create();
            hero.transform.SetParent(transform, false);
            hero.transform.position = new Vector3(-8.4f, CityBackdrop.SidewalkHeight, 148f);

            Color[] paints =
            {
                new Color(0.75f, 0.75f, 0.78f), new Color(0.65f, 0.12f, 0.12f), new Color(0.90f, 0.90f, 0.92f),
                new Color(0.12f, 0.25f, 0.45f), new Color(0.85f, 0.68f, 0.20f), new Color(0.30f, 0.32f, 0.30f)
            };
            traffic = new Transform[paints.Length];
            trafficSpeed = new float[paints.Length];
            for (int i = 0; i < paints.Length; i++)
            {
                GameObject c = CarFactory.Create("Traffic" + i, paints[i], false, false);
                c.transform.SetParent(transform, false);
                c.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                c.transform.position = new Vector3(3.2f, 0f, 90f + i * 48f);
                traffic[i] = c.transform;
                trafficSpeed[i] = 11f + (i % 3) * 2.5f;
            }
        }

        // ------------------------------------------------------------------ ui
        void BuildUi()
        {
            Canvas canvas = UIFactory.CreateCanvas("IntroCanvas", 100);
            canvas.transform.SetParent(transform, false);

            CinematicFx.Vignette(canvas.transform);
            Bar(canvas.transform, true);
            Bar(canvas.transform, false);

            caption = UIFactory.Label(canvas.transform, "Caption", GameConstants.CityName, 36, new Color(1f, 1f, 1f, 0f), TextAnchor.MiddleLeft, FontStyle.Bold);
            UIFactory.Anchor(caption.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(80f, 150f), new Vector2(900f, 60f));

            // Subtitles
            RectTransform box = UIFactory.Rect("SubtitleBox", canvas.transform);
            UIFactory.Anchor(box, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 140f), new Vector2(1500f, 130f));
            subtitleGroup = box.gameObject.AddComponent<CanvasGroup>();
            subtitleGroup.alpha = 0f;
            subtitleGroup.blocksRaycasts = false;
            Image bg = UIFactory.Img(box, "Bg", new Color(0f, 0f, 0f, 0.55f), UIFactory.Rounded, true);
            UIFactory.Stretch(bg.rectTransform);
            subtitle = UIFactory.Label(box, "Text", "", 38, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.Stretch(subtitle.rectTransform);
            subtitle.rectTransform.offsetMin = new Vector2(30f, 10f);
            subtitle.rectTransform.offsetMax = new Vector2(-30f, -10f);

            // Title + tagline (hidden until the slam)
            logo = TitleLogo.Create(canvas.transform, GameConstants.GameTitle, 220, 12);
            UIFactory.Anchor(logo.Root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 50f), logo.Root.sizeDelta);
            logo.SetAlpha(0f);

            tagline = UIFactory.Label(canvas.transform, "Tagline", GameConstants.Tagline, 50, new Color(1f, 0.70f, 0.16f, 0f), TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.Anchor(tagline.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -190f), new Vector2(1700f, 90f));
            Shadow sh = tagline.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.8f);
            sh.effectDistance = new Vector2(3f, -3f);

            flash = UIFactory.Img(canvas.transform, "Flash", new Color(1f, 1f, 1f, 0f));
            UIFactory.Stretch(flash.rectTransform);

            Button skip = UIFactory.MakeButton(canvas.transform, "SKIP", new Vector2(220f, 78f), () => { skipped = true; }, 32);
            UIFactory.Anchor((RectTransform)skip.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, -30f), new Vector2(220f, 78f));
        }

        static void Bar(Transform parent, bool top)
        {
            Image img = UIFactory.Img(parent, top ? "BarTop" : "BarBottom", Color.black);
            RectTransform r = img.rectTransform;
            r.anchorMin = new Vector2(0f, top ? 1f : 0f);
            r.anchorMax = new Vector2(1f, top ? 1f : 0f);
            r.pivot = new Vector2(0.5f, top ? 1f : 0f);
            r.anchoredPosition = Vector2.zero;
            r.sizeDelta = new Vector2(0f, 110f);
        }

        // ------------------------------------------------------------------ update
        void Update()
        {
            if (!started) return;
            float dt = Time.unscaledDeltaTime;

            for (int i = 0; i < traffic.Length; i++)
            {
                Vector3 p = traffic[i].position;
                p.z -= trafficSpeed[i] * dt;
                if (p.z < -80f) p.z += Length + 80f;
                traffic[i].position = p;
            }

            if (hero != null) hero.transform.localScale = new Vector3(1f, 1f + 0.006f * Mathf.Sin(Time.unscaledTime * 1.6f), 1f);

            UpdateSubtitle(dt);

            float e = Elapsed;
            float a = Mathf.Clamp01(Mathf.Min((e - 0.5f) / 1f, (4.5f - e) / 1f));
            caption.color = new Color(1f, 1f, 1f, a * 0.85f);

            if (InputCompat.BackPressed()) skipped = true;
        }

        void UpdateSubtitle(float dt)
        {
            string text = null;
            if (GameSettings.SubtitlesEnabled && !skipped)
            {
                float e = Elapsed;
                for (int i = 0; i < Lines.Length; i++)
                    if (e >= Lines[i].start && e <= Lines[i].end) { text = Lines[i].text; break; }
            }
            if (text != null && subtitle.text != text) subtitle.text = text;
            int[] sizes = { 30, 38, 48 };
            subtitle.fontSize = sizes[Mathf.Clamp(GameSettings.SubtitleSize, 0, 2)];
            subtitleGroup.alpha = Mathf.MoveTowards(subtitleGroup.alpha, text != null ? 1f : 0f, dt * 6f);
        }

        // ------------------------------------------------------------------ timeline
        IEnumerator Timeline()
        {
            yield return Shot(0f, 8.5f, ShotAerial);
            if (skipped) yield break;

            heroCar.SetActive(true);
            yield return Shot(8.5f, 17.5f, ShotChase);
            if (skipped) yield break;

            heroCar.transform.position = new Vector3(-3.4f, 0f, 146f);
            heroCar.transform.rotation = Quaternion.identity;
            foreach (Light l in headlights) l.intensity = 2.5f;
            yield return Shot(17.5f, HitTime, ShotHero);
            if (skipped) yield break;

            StartCoroutine(TitleSequence());
            yield return Shot(HitTime, Duration - 0.7f, ShotFinale);
        }

        IEnumerator Shot(float start, float end, Action<float> frame)
        {
            while (!skipped)
            {
                float e = Elapsed;
                if (e >= end) break;
                frame(Mathf.Clamp01((e - start) / (end - start)));
                yield return null;
            }
        }

        static float Smooth(float x) { x = Mathf.Clamp01(x); return x * x * (3f - 2f * x); }

        void SetCam(Vector3 pos, Vector3 look, float fov, float shake)
        {
            cam.transform.position = pos + CinematicFx.Shake(Time.unscaledTime, shake, 0.7f);
            cam.transform.rotation = Quaternion.LookRotation(look - pos);
            cam.fieldOfView = fov;
        }

        // Shot 1: slow descent over the road, mosque on the horizon.
        void ShotAerial(float k)
        {
            float s = Smooth(k);
            SetCam(Vector3.Lerp(new Vector3(-4f, 26f, -50f), new Vector3(-4f, 8f, 60f), s),
                   new Vector3(0f, 8f, 330f), Mathf.Lerp(55f, 46f, s), 0.05f);
        }

        // Shot 2: tracking the black car down the left lane, oncoming traffic whips past on the right.
        void ShotChase(float k)
        {
            float carZ = 60f + (Elapsed - 8.5f) * 20f;
            Vector3 car = new Vector3(-3.2f, 0f, carZ);
            heroCar.transform.position = car;
            heroCar.transform.rotation = Quaternion.identity;
            float lights = Mathf.Clamp01(k * 3f) * 3f;
            foreach (Light l in headlights) l.intensity = lights;

            Vector3 pos = car + new Vector3(-4.5f, Mathf.Lerp(1.2f, 0.9f, k), Mathf.Lerp(-9f, -5f, k));
            SetCam(pos, car + new Vector3(0f, 0.9f, 4f), Mathf.Lerp(50f, 42f, k), 0.06f);
        }

        // Shot 3: KHAN on the sidewalk, camera pushes in over his shoulder and tilts up to the skyline.
        void ShotHero(float k)
        {
            Vector3 pos = Vector3.Lerp(new Vector3(-6.0f, 1.7f, 138f), new Vector3(-7.0f, 1.8f, 142.5f), Smooth(k));
            Vector3 look = Vector3.Lerp(new Vector3(-8.4f, 1.6f, 148f), new Vector3(0f, 9f, 330f), Smooth((k - 0.35f) / 0.65f));
            SetCam(pos, look, Mathf.Lerp(38f, 52f, Smooth(k)), 0.03f);
        }

        // Shot 4: wide skyline behind the title.
        void ShotFinale(float k)
        {
            Vector3 pos = Vector3.Lerp(new Vector3(-6f, 18f, 40f), new Vector3(-6f, 13f, 70f), Smooth(k));
            SetCam(pos, new Vector3(0f, 16f, 360f), 50f, 0.04f);
        }

        IEnumerator TitleSequence()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(ProceduralAudio.Boom, 1f);
            flash.color = new Color(1f, 1f, 1f, 0.85f);
            StartCoroutine(UIFactory.FadeGraphic(flash, 0f, 0.7f));
            StartCoroutine(logo.Reveal(1.1f));

            yield return new WaitForSecondsRealtime(2.3f);
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySfx(ProceduralAudio.Whoosh, 0.7f);
            yield return UIFactory.FadeGraphic(tagline, 1f, 1f);
        }

        void Finish()
        {
            if (finished) return;
            finished = true;
            if (AudioManager.Instance != null) AudioManager.Instance.StopMusic(0.6f);
            ScreenFader.LoadScene(GameConstants.SceneMenu, 0.7f);
        }
    }
}
