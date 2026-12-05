using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem.UI;
#endif

namespace GTAKhan
{
    /// <summary>
    /// Builds all Stage 1 UI from code so no prefabs or manual Canvas wiring are needed.
    /// Fonts: drop a .ttf into Assets/Resources/Fonts named KhanUI.ttf / KhanTitle.ttf to override the defaults.
    /// </summary>
    public static class UIFactory
    {
        public static readonly Color Accent = new Color(1f, 0.70f, 0.16f, 1f);
        public static readonly Color PanelColor = new Color(0.04f, 0.05f, 0.07f, 0.94f);
        public static readonly Color ButtonNormal = new Color(0.07f, 0.08f, 0.11f, 0.86f);
        public static readonly Color TextDim = new Color(1f, 1f, 1f, 0.65f);

        static Font bodyFont, titleFont;
        static Sprite rounded, soft;
        static Texture2D softTex;

        // ------------------------------------------------------------------ fonts
        public static Font BodyFont { get { if (bodyFont == null) bodyFont = LoadFont("Fonts/KhanUI"); return bodyFont; } }
        public static Font TitleFont { get { if (titleFont == null) titleFont = LoadFont("Fonts/KhanTitle"); return titleFont; } }

        static Font LoadFont(string resourcePath)
        {
            Font f = Resources.Load<Font>(resourcePath);
            if (f != null) return f;
            try { f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { f = null; }
            if (f == null) { try { f = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { f = null; } }
            if (f == null) f = Font.CreateDynamicFontFromOSFont("Arial", 32);
            return f;
        }

        // ------------------------------------------------------------------ generated sprites
        public static Sprite Rounded
        {
            get
            {
                if (rounded == null) rounded = MakeRounded(64, 22f);
                return rounded;
            }
        }

        public static Texture2D SoftTexture
        {
            get
            {
                if (softTex == null)
                {
                    int s = 128;
                    softTex = new Texture2D(s, s, TextureFormat.RGBA32, true);
                    softTex.wrapMode = TextureWrapMode.Clamp;
                    Color32[] px = new Color32[s * s];
                    for (int y = 0; y < s; y++)
                        for (int x = 0; x < s; x++)
                        {
                            float dx = (x + 0.5f) / s * 2f - 1f, dy = (y + 0.5f) / s * 2f - 1f;
                            float d = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                            byte a = (byte)(Mathf.Pow(d, 2f) * 255f);
                            px[y * s + x] = new Color32(255, 255, 255, a);
                        }
                    softTex.SetPixels32(px);
                    softTex.Apply(true);
                }
                return softTex;
            }
        }

        public static Sprite SoftSprite
        {
            get
            {
                if (soft == null)
                    soft = Sprite.Create(SoftTexture, new Rect(0, 0, SoftTexture.width, SoftTexture.height), new Vector2(0.5f, 0.5f), 100f);
                return soft;
            }
        }

        static Sprite MakeRounded(int size, float radius)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Color32[] px = new Color32[size * size];
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float qx = Mathf.Abs(x + 0.5f - half) - (half - radius);
                    float qy = Mathf.Abs(y + 0.5f - half) - (half - radius);
                    float ox = Mathf.Max(qx, 0f), oy = Mathf.Max(qy, 0f);
                    float dist = Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(qx, qy), 0f) - radius;
                    byte a = (byte)(Mathf.Clamp01(0.5f - dist) * 255f);
                    px[y * size + x] = new Color32(255, 255, 255, a);
                }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
        }

        // ------------------------------------------------------------------ basic building blocks
        public static Canvas CreateCanvas(string name, int sortingOrder)
        {
            GameObject go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas c = go.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = sortingOrder;
            CanvasScaler s = go.GetComponent<CanvasScaler>();
            s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            s.referenceResolution = new Vector2(1920f, 1080f);
            s.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            s.matchWidthOrHeight = 0.5f;
            return c;
        }

        public static RectTransform Rect(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        public static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;
        }

        public static void Anchor(RectTransform r, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            r.anchorMin = anchor;
            r.anchorMax = anchor;
            r.pivot = pivot;
            r.anchoredPosition = pos;
            r.sizeDelta = size;
        }

        /// <summary>Places a child inside a row by fractional x range (0..1) with a little vertical padding.</summary>
        public static void Span(RectTransform r, float x0, float x1)
        {
            r.anchorMin = new Vector2(x0, 0.06f);
            r.anchorMax = new Vector2(x1, 0.94f);
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;
        }

        public static LayoutElement Layout(GameObject go, float w, float h)
        {
            LayoutElement le = go.GetComponent<LayoutElement>();
            if (le == null) le = go.AddComponent<LayoutElement>();
            if (w >= 0f) le.preferredWidth = w;
            if (h >= 0f) le.preferredHeight = h;
            return le;
        }

        public static Image Img(Transform parent, string name, Color color, Sprite sprite = null, bool sliced = false)
        {
            RectTransform r = Rect(name, parent);
            Image img = r.gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
            }
            return img;
        }

        public static Text Label(Transform parent, string name, string text, int size, Color color,
            TextAnchor anchor = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Normal, bool title = false)
        {
            RectTransform r = Rect(name, parent);
            Text t = r.gameObject.AddComponent<Text>();
            t.font = title ? TitleFont : BodyFont;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = anchor;
            t.fontStyle = style;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        public static IEnumerator FadeGraphic(Graphic g, float toAlpha, float duration)
        {
            if (g == null) yield break;
            float from = g.color.a;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                if (g == null) yield break;
                Color c = g.color;
                c.a = Mathf.Lerp(from, toAlpha, t / duration);
                g.color = c;
                yield return null;
            }
            if (g != null)
            {
                Color c2 = g.color;
                c2.a = toAlpha;
                g.color = c2;
            }
        }

        // ------------------------------------------------------------------ controls
        public static Button MakeButton(Transform parent, string label, Vector2 size, UnityAction onClick, int fontSize = 34)
        {
            Image img = Img(parent, "Btn_" + label, Color.white, Rounded, true);
            img.raycastTarget = true;
            img.rectTransform.sizeDelta = size;
            Button btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            Navigation nav = new Navigation();
            nav.mode = Navigation.Mode.None;
            btn.navigation = nav;
            ColorBlock cb = btn.colors;
            cb.normalColor = ButtonNormal;
            cb.highlightedColor = new Color(0.95f, 0.66f, 0.14f, 0.95f);
            cb.pressedColor = new Color(0.75f, 0.48f, 0.06f, 1f);
            cb.selectedColor = ButtonNormal;
            cb.disabledColor = new Color(0.2f, 0.2f, 0.2f, 0.45f);
            cb.colorMultiplier = 1f;
            cb.fadeDuration = 0.08f;
            btn.colors = cb;

            Text t = Label(img.transform, "Label", label, fontSize, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(t.rectTransform);
            t.rectTransform.offsetMin = new Vector2(12, 4);
            t.rectTransform.offsetMax = new Vector2(-12, -4);
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 14;
            t.resizeTextMaxSize = fontSize;
            Shadow sh = t.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0, 0, 0, 0.6f);
            sh.effectDistance = new Vector2(2, -2);

            img.gameObject.AddComponent<UIButtonFx>();
            if (onClick != null) btn.onClick.AddListener(onClick);
            return btn;
        }

        public static void SetLabel(Button b, string text)
        {
            Text t = b.GetComponentInChildren<Text>();
            if (t != null) t.text = text;
        }

        public static Slider MakeSlider(Transform parent, float value, UnityAction<float> onChanged)
        {
            RectTransform root = Rect("Slider", parent);
            Slider slider = root.gameObject.AddComponent<Slider>();

            Image bg = Img(root, "Background", new Color(1f, 1f, 1f, 0.16f), Rounded, true);
            bg.rectTransform.anchorMin = new Vector2(0f, 0.38f);
            bg.rectTransform.anchorMax = new Vector2(1f, 0.62f);
            bg.rectTransform.offsetMin = Vector2.zero;
            bg.rectTransform.offsetMax = Vector2.zero;

            RectTransform fillArea = Rect("Fill Area", root);
            fillArea.anchorMin = new Vector2(0f, 0.38f);
            fillArea.anchorMax = new Vector2(1f, 0.62f);
            fillArea.offsetMin = new Vector2(10f, 0f);
            fillArea.offsetMax = new Vector2(-10f, 0f);
            Image fill = Img(fillArea, "Fill", Accent, Rounded, true);
            fill.rectTransform.anchorMin = Vector2.zero;
            fill.rectTransform.anchorMax = Vector2.one;
            fill.rectTransform.offsetMin = Vector2.zero;
            fill.rectTransform.offsetMax = Vector2.zero;

            RectTransform slideArea = Rect("Handle Slide Area", root);
            slideArea.anchorMin = new Vector2(0f, 0.1f);
            slideArea.anchorMax = new Vector2(1f, 0.9f);
            slideArea.offsetMin = new Vector2(20f, 0f);
            slideArea.offsetMax = new Vector2(-20f, 0f);
            Image handle = Img(slideArea, "Handle", Color.white, Rounded, true);
            handle.raycastTarget = true;
            handle.rectTransform.anchorMin = new Vector2(0f, 0f);
            handle.rectTransform.anchorMax = new Vector2(0f, 1f);
            handle.rectTransform.sizeDelta = new Vector2(38f, 0f);

            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.SetValueWithoutNotify(Mathf.Clamp01(value));
            if (onChanged != null) slider.onValueChanged.AddListener(onChanged);
            return slider;
        }

        /// <summary>Vertical scroll list. Returns the content rect; add children with a LayoutElement height.</summary>
        public static RectTransform MakeScroll(Transform parent)
        {
            RectTransform root = Rect("Scroll", parent);
            Stretch(root);
            Image hit = root.gameObject.AddComponent<Image>();
            hit.color = new Color(0, 0, 0, 0.01f);
            ScrollRect sr = root.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Elastic;
            sr.scrollSensitivity = 40f;

            RectTransform viewport = Rect("Viewport", root);
            Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();

            RectTransform content = Rect("Content", viewport);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = Vector2.zero;
            VerticalLayoutGroup v = content.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = 12f;
            v.padding = new RectOffset(6, 6, 6, 6);
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            ContentSizeFitter fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            sr.viewport = viewport;
            sr.content = content;
            return content;
        }

        public static void EnsureEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>() != null) return;
            GameObject go = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            go.AddComponent<InputSystemUIInputModule>();
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }
    }

    /// <summary>Press-scale feedback and click sound for every button made by UIFactory.</summary>
    public class UIButtonFx : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        Vector3 baseScale = Vector3.one;
        float target = 1f;

        void Awake() { baseScale = transform.localScale; }
        void OnEnable() { target = 1f; transform.localScale = baseScale; }

        public void OnPointerDown(PointerEventData e) { target = 0.95f; }
        public void OnPointerUp(PointerEventData e) { target = 1f; }
        public void OnPointerEnter(PointerEventData e) { target = 1.02f; }
        public void OnPointerExit(PointerEventData e) { target = 1f; }

        public void OnPointerClick(PointerEventData e)
        {
            Button b = GetComponent<Button>();
            if (b != null && b.interactable && AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        }

        void Update()
        {
            transform.localScale = Vector3.Lerp(transform.localScale, baseScale * target, 1f - Mathf.Exp(-18f * Time.unscaledDeltaTime));
        }
    }

    /// <summary>Slides a UI element in from an offset and fades it up. Uses the position it has when Start runs as the end position.</summary>
    public class UISlideIn : MonoBehaviour
    {
        public float delay = 0f;
        public float duration = 0.55f;
        public Vector2 fromOffset = new Vector2(-140f, 0f);

        IEnumerator Start()
        {
            RectTransform rt = (RectTransform)transform;
            CanvasGroup cg = GetComponent<CanvasGroup>();
            if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();
            Vector2 end = rt.anchoredPosition;
            cg.alpha = 0f;
            rt.anchoredPosition = end + fromOffset;
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                float k = 1f - Mathf.Pow(1f - t / duration, 3f);
                rt.anchoredPosition = Vector2.LerpUnclamped(end + fromOffset, end, k);
                cg.alpha = k;
                yield return null;
            }
            rt.anchoredPosition = end;
            cg.alpha = 1f;
        }
    }
}
