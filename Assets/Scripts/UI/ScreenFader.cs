using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace GTAKhan
{
    /// <summary>
    /// Black overlay that survives scene loads. It starts fully black so the first scene never flashes.
    /// Use ScreenFader.LoadScene(name) for every scene change.
    /// </summary>
    public class ScreenFader : MonoBehaviour
    {
        public static ScreenFader Instance { get; private set; }

        CanvasGroup group;
        Text loadingLabel;
        bool loading;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(this); return; }
            Instance = this;

            Canvas canvas = UIFactory.CreateCanvas("FaderCanvas", 5000);
            canvas.transform.SetParent(transform, false);
            group = canvas.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 1f;
            group.blocksRaycasts = true;

            Image black = UIFactory.Img(canvas.transform, "Black", Color.black);
            UIFactory.Stretch(black.rectTransform);

            loadingLabel = UIFactory.Label(canvas.transform, "Loading", "LOADING...", 34, new Color(1f, 1f, 1f, 0.7f), TextAnchor.LowerRight, FontStyle.Bold);
            UIFactory.Stretch(loadingLabel.rectTransform);
            loadingLabel.rectTransform.offsetMin = new Vector2(60, 50);
            loadingLabel.rectTransform.offsetMax = new Vector2(-70, -50);
            loadingLabel.gameObject.SetActive(false);
        }

        public float Alpha { get { return group.alpha; } }

        public IEnumerator Fade(float to, float duration)
        {
            float from = group.alpha;
            if (to > 0.01f) group.blocksRaycasts = true;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                group.alpha = Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / duration));
                yield return null;
            }
            group.alpha = to;
            group.blocksRaycasts = to > 0.01f;
        }

        /// <summary>Fades in if the screen is still black and nothing is loading (handy when testing one scene directly).</summary>
        public static void ClearIfIdle(float duration)
        {
            if (Instance == null || Instance.loading || Instance.group.alpha < 0.01f) return;
            Instance.StartCoroutine(Instance.Fade(0f, duration));
        }

        public static void LoadScene(string sceneName, float fade = 0.6f)
        {
            if (Instance == null || Instance.loading) return;
            Instance.StartCoroutine(Instance.LoadRoutine(sceneName, fade));
        }

        IEnumerator LoadRoutine(string sceneName, float fade)
        {
            loading = true;
            yield return Fade(1f, fade);
            loadingLabel.gameObject.SetActive(true);
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            while (op != null && !op.isDone) yield return null;
            yield return null;
            loadingLabel.gameObject.SetActive(false);
            loading = false;
            yield return Fade(0f, fade);
        }
    }
}
