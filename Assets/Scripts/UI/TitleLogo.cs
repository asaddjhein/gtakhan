using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace GTAKhan
{
    /// <summary>
    /// The GTA KHAN title: a chrome-gradient text face, stacked dark-bronze layers for 3D depth,
    /// an outline, a pulsing glow and a sweeping shine. Built entirely from UI, no assets.
    /// Drop a bold display font at Assets/Resources/Fonts/KhanTitle.ttf for a stronger look.
    /// </summary>
    public class TitleLogo : MonoBehaviour
    {
        CanvasGroup group;
        UIGradient gradient;
        Image glow;

        public RectTransform Root { get { return (RectTransform)transform; } }

        public static TitleLogo Create(Transform parent, string text, int fontSize, int depth)
        {
            RectTransform root = UIFactory.Rect("TitleLogo", parent);
            float w = fontSize * 7f, h = fontSize * 1.5f;
            root.sizeDelta = new Vector2(w, h);

            TitleLogo logo = root.gameObject.AddComponent<TitleLogo>();
            logo.group = root.gameObject.AddComponent<CanvasGroup>();
            logo.group.interactable = false;
            logo.group.blocksRaycasts = false;

            Vector2 mid = new Vector2(0.5f, 0.5f);
            float k = fontSize / 220f;

            logo.glow = UIFactory.Img(root, "Glow", new Color(1f, 0.55f, 0.1f, 0.22f), UIFactory.SoftSprite);
            UIFactory.Anchor(logo.glow.rectTransform, mid, mid, Vector2.zero, new Vector2(w * 1.05f, h * 2.4f));

            for (int i = depth; i >= 1; i--)
            {
                Color layer = Color.Lerp(new Color(0.34f, 0.16f, 0.03f), new Color(0.07f, 0.03f, 0.01f), i / (float)depth);
                Text l = UIFactory.Label(root, "Depth" + i, text, fontSize, layer, TextAnchor.MiddleCenter, FontStyle.Bold, true);
                UIFactory.Anchor(l.rectTransform, mid, mid, new Vector2(i * 0.9f * k, -i * 1.3f * k), new Vector2(w, h));
            }

            Text main = UIFactory.Label(root, "Face", text, fontSize, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold, true);
            UIFactory.Anchor(main.rectTransform, mid, mid, Vector2.zero, new Vector2(w, h));
            logo.gradient = main.gameObject.AddComponent<UIGradient>();
            logo.gradient.gradient = Chrome();
            Outline o = main.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0.12f, 0.05f, 0f, 0.9f);
            o.effectDistance = new Vector2(3f * k, -3f * k);

            logo.StartCoroutine(logo.Pulse());
            return logo;
        }

        static Gradient Chrome()
        {
            Gradient g = new Gradient();
            g.SetKeys(
                new GradientColorKey[]
                {
                    new GradientColorKey(new Color(1.00f, 0.82f, 0.38f), 0.00f),
                    new GradientColorKey(new Color(0.80f, 0.46f, 0.10f), 0.40f),
                    new GradientColorKey(new Color(0.20f, 0.12f, 0.07f), 0.49f),
                    new GradientColorKey(new Color(0.96f, 0.98f, 1.00f), 0.53f),
                    new GradientColorKey(new Color(0.62f, 0.70f, 0.82f), 1.00f)
                },
                new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return g;
        }

        public void SetAlpha(float a) { group.alpha = a; }

        IEnumerator Pulse()
        {
            while (true)
            {
                glow.color = new Color(1f, 0.55f, 0.1f, 0.2f + 0.08f * Mathf.Sin(Time.unscaledTime * 2.2f));
                yield return null;
            }
        }

        /// <summary>Slam-in animation: scales down from 1.6x while fading up, then a shine sweep.</summary>
        public IEnumerator Reveal(float duration)
        {
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                float k = t / duration;
                float e = 1f - Mathf.Pow(1f - k, 3f);
                Root.localScale = Vector3.one * Mathf.Lerp(1.6f, 1f, e);
                group.alpha = Mathf.Clamp01(k * 4f);
                yield return null;
            }
            Root.localScale = Vector3.one;
            group.alpha = 1f;
            yield return Shine(1.4f);
        }

        public IEnumerator Shine(float duration)
        {
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                gradient.SetShine(Mathf.Lerp(-0.25f, 1.25f, t / duration));
                yield return null;
            }
            gradient.SetShine(-1f);
        }

        /// <summary>Repeats the shine sweep forever (used by the main menu logo).</summary>
        public void StartShineLoop(float interval)
        {
            StartCoroutine(ShineLoop(interval));
        }

        IEnumerator ShineLoop(float interval)
        {
            while (true)
            {
                yield return new WaitForSecondsRealtime(interval);
                yield return Shine(1.4f);
            }
        }
    }
}
