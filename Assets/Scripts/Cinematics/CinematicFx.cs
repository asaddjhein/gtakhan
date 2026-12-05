using UnityEngine;
using UnityEngine.UI;

namespace GTAKhan
{
    public static class CinematicFx
    {
        static Sprite vignetteSprite;

        /// <summary>Slow drifting ground smoke. Uses a generated soft texture, no assets.</summary>
        public static ParticleSystem Smoke(Transform parent, Vector3 localPos, float width, float rate, Color color)
        {
            GameObject go = new GameObject("Smoke");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = ps.main;
            main.loop = true;
            main.prewarm = true;
            main.duration = 5f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(7f, 10f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.1f, 0.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(4f, 8f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
            main.startColor = color;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 80;

            ParticleSystem.EmissionModule em = ps.emission;
            em.rateOverTime = rate;

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(width, 0.2f, width);

            ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
            col.enabled = true;
            Gradient g = new Gradient();
            g.SetKeys(
                new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new GradientAlphaKey[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.25f), new GradientAlphaKey(0f, 1f) });
            col.color = new ParticleSystem.MinMaxGradient(g);

            ParticleSystem.SizeOverLifetimeModule size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 1.5f));

            ParticleSystem.RotationOverLifetimeModule rot = ps.rotationOverLifetime;
            rot.enabled = true;
            rot.z = new ParticleSystem.MinMaxCurve(-0.3f, 0.3f);

            ParticleSystem.VelocityOverLifetimeModule vel = ps.velocityOverLifetime;
            vel.enabled = true;
            vel.space = ParticleSystemSimulationSpace.World;
            vel.x = new ParticleSystem.MinMaxCurve(0.35f);
            vel.y = new ParticleSystem.MinMaxCurve(0.15f);
            vel.z = new ParticleSystem.MinMaxCurve(0f);

            ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = KhanMaterials.Alpha(UIFactory.SoftTexture, new Color(0.5f, 0.5f, 0.5f, 0.5f));
            r.renderMode = ParticleSystemRenderMode.Billboard;
            ps.Play();
            return ps;
        }

        /// <summary>Camera-facing additive flare quad (used for headlights).</summary>
        public static GameObject Glow(Transform parent, Vector3 localPos, float size, Color tint)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(go.GetComponent<Collider>());
            go.name = "Glow";
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = Vector3.one * size;
            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = KhanMaterials.Additive(UIFactory.SoftTexture, tint);
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            go.AddComponent<GlowBillboard>();
            return go;
        }

        /// <summary>Smooth handheld-style offset in -amount..+amount per axis.</summary>
        public static Vector3 Shake(float time, float amount, float speed)
        {
            float x = Mathf.PerlinNoise(time * speed, 0.37f) - 0.5f;
            float y = Mathf.PerlinNoise(0.91f, time * speed) - 0.5f;
            float z = Mathf.PerlinNoise(time * speed, 5.3f) - 0.5f;
            return new Vector3(x, y, z) * (2f * amount);
        }

        /// <summary>Dark edge vignette image stretched over its parent.</summary>
        public static Image Vignette(Transform parent)
        {
            if (vignetteSprite == null)
            {
                int s = 256;
                Texture2D t = new Texture2D(s, s, TextureFormat.RGBA32, false);
                t.wrapMode = TextureWrapMode.Clamp;
                Color32[] px = new Color32[s * s];
                for (int y = 0; y < s; y++)
                    for (int x = 0; x < s; x++)
                    {
                        float dx = (x + 0.5f) / s * 2f - 1f, dy = (y + 0.5f) / s * 2f - 1f;
                        float d = Mathf.Sqrt(dx * dx + dy * dy) / 1.414f;
                        float a = Mathf.SmoothStep(0.45f, 1f, d) * 0.85f;
                        px[y * s + x] = new Color32(0, 0, 0, (byte)(a * 255f));
                    }
                t.SetPixels32(px);
                t.Apply();
                vignetteSprite = Sprite.Create(t, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100f);
            }
            Image img = UIFactory.Img(parent, "Vignette", Color.white, vignetteSprite);
            UIFactory.Stretch(img.rectTransform);
            return img;
        }
    }

    /// <summary>Keeps a quad facing the camera.</summary>
    public class GlowBillboard : MonoBehaviour
    {
        Camera cam;

        void LateUpdate()
        {
            if (cam == null) cam = Camera.main;
            if (cam != null) transform.rotation = cam.transform.rotation;
        }
    }
}
