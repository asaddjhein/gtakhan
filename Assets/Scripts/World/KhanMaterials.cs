using System.Collections.Generic;
using UnityEngine;

namespace GTAKhan
{
    /// <summary>
    /// Creates and caches the materials used by the procedural world. Only shaders that need no shader
    /// keywords are used, so nothing is stripped from the Android build (the Setup menu also adds them
    /// to Graphics Settings > Always Included Shaders).
    /// </summary>
    public static class KhanMaterials
    {
        static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();

        public static Shader Find(params string[] names)
        {
            for (int i = 0; i < names.Length; i++)
            {
                Shader s = Shader.Find(names[i]);
                if (s != null) return s;
            }
            Debug.LogWarning("[Materials] None of these shaders were found: " + string.Join(", ", names));
            return Shader.Find("Standard");
        }

        static string Key(string kind, Color c, float a, float b)
        {
            return kind + "|" + c.r.ToString("F2") + "," + c.g.ToString("F2") + "," + c.b.ToString("F2") + "," + c.a.ToString("F2") + "|" + a.ToString("F2") + "|" + b.ToString("F2");
        }

        public static Material Lit(Color color, float smoothness = 0.3f, float metallic = 0f)
        {
            string key = Key("lit", color, smoothness, metallic);
            Material m;
            if (cache.TryGetValue(key, out m) && m != null) return m;
            m = new Material(Find("Standard"));
            m.color = color;
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
            cache[key] = m;
            return m;
        }

        public static Material Unlit(Color color)
        {
            string key = Key("unlit", color, 0, 0);
            Material m;
            if (cache.TryGetValue(key, out m) && m != null) return m;
            m = new Material(Find("Unlit/Color", "Legacy Shaders/Diffuse", "Standard"));
            m.color = color;
            cache[key] = m;
            return m;
        }

        /// <summary>Building facade: lit diffuse with self-illuminated windows (alpha of the texture = lit mask).</summary>
        public static Material Building(Texture2D tex, Color tint)
        {
            Material m = new Material(Find("Legacy Shaders/Self-Illumin/Diffuse", "Legacy Shaders/Diffuse", "Standard"));
            m.mainTexture = tex;
            m.color = tint;
            if (m.HasProperty("_Illum")) m.SetTexture("_Illum", tex);
            return m;
        }

        public static Material Textured(Texture2D tex, float smoothness)
        {
            Material m = new Material(Find("Standard"));
            m.mainTexture = tex;
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
            return m;
        }

        public static Material Additive(Texture tex, Color tint)
        {
            Material m = new Material(Find("Legacy Shaders/Particles/Additive", "Legacy Shaders/Particles/Alpha Blended", "Unlit/Color"));
            m.mainTexture = tex;
            if (m.HasProperty("_TintColor")) m.SetColor("_TintColor", tint);
            return m;
        }

        public static Material Alpha(Texture tex, Color tint)
        {
            Material m = new Material(Find("Legacy Shaders/Particles/Alpha Blended", "Legacy Shaders/Particles/Additive", "Unlit/Color"));
            m.mainTexture = tex;
            if (m.HasProperty("_TintColor")) m.SetColor("_TintColor", tint);
            return m;
        }
    }
}
