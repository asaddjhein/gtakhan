using System.Collections.Generic;
using UnityEngine;

namespace GTAKhan
{
    /// <summary>
    /// Builds the dusk-lit Pakistani street used by the intro, the main menu and the Stage 1 test city:
    /// asphalt road, sidewalks, sandstone/terracotta buildings with lit windows, rooftop water tanks,
    /// bright shop signboards, street lamps and a domed mosque with minarets at the end of the road.
    /// Everything is generated from code, so no art assets are required in Stage 1.
    /// The road runs along +Z. Lane for traffic heading +Z is x = -3.2 (cars drive on the left in Pakistan).
    /// </summary>
    public static class CityBackdrop
    {
        public const float RoadHalfWidth = 7f;
        public const float SidewalkWidth = 4f;
        public const float SidewalkHeight = 0.3f;
        public const float RoadStartZ = -90f;

        static readonly Color[] Tints =
        {
            new Color(0.82f, 0.66f, 0.46f), // sandstone
            new Color(0.90f, 0.84f, 0.70f), // cream
            new Color(0.72f, 0.38f, 0.26f), // terracotta
            new Color(0.35f, 0.55f, 0.55f), // faded teal
            new Color(0.85f, 0.68f, 0.25f), // mustard
            new Color(0.60f, 0.60f, 0.62f)  // concrete
        };

        static readonly Color[] SignColors =
        {
            new Color(0.95f, 0.15f, 0.15f), new Color(0.10f, 0.75f, 0.35f),
            new Color(1.00f, 0.80f, 0.10f), new Color(0.10f, 0.75f, 0.95f),
            new Color(0.95f, 0.35f, 0.80f)
        };

        static Texture2D[] windowTex;
        static Material[] buildingMats;

        public static Color FogColor { get { return new Color(0.80f, 0.45f, 0.27f); } }

        /// <summary>Dusk fog, ambient light and camera background. Call once per scene.</summary>
        public static void ApplyDusk(Camera cam)
        {
            Color fog = FogColor;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.0022f;
            RenderSettings.fogColor = fog;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.34f, 0.30f, 0.48f);
            RenderSettings.ambientEquatorColor = new Color(0.50f, 0.34f, 0.30f);
            RenderSettings.ambientGroundColor = new Color(0.14f, 0.11f, 0.10f);
            RenderSettings.skybox = null;
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = fog;
            }
        }

        public static Light CreateSun()
        {
            GameObject go = new GameObject("Sun");
            Light l = go.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = new Color(1f, 0.68f, 0.40f);
            l.intensity = 1.25f;
            go.transform.rotation = Quaternion.Euler(12f, 215f, 0f);
            if (!GameSettings.Shadows) l.shadows = LightShadows.None;
            else l.shadows = GameSettings.Graphics == GraphicsPreset.High ? LightShadows.Soft : LightShadows.Hard;
            return l;
        }

        public static GameObject Build(Transform parent, float length, int seed = 7)
        {
            EnsureAssets();
            GameObject root = new GameObject("CityBackdrop");
            root.transform.SetParent(parent, false);
            System.Random rng = new System.Random(seed);

            float z0 = RoadStartZ, z1 = length + 45f;
            float zc = (z0 + z1) * 0.5f, zl = z1 - z0;
            float inner = RoadHalfWidth + SidewalkWidth;

            Material ground = KhanMaterials.Lit(new Color(0.20f, 0.17f, 0.14f), 0.05f, 0f);
            Material asphalt = KhanMaterials.Lit(new Color(0.09f, 0.09f, 0.10f), 0.35f, 0f);
            Material kerb = KhanMaterials.Lit(new Color(0.46f, 0.44f, 0.42f), 0.1f, 0f);
            Material paint = KhanMaterials.Unlit(new Color(0.9f, 0.85f, 0.6f));

            Box(root.transform, "Ground", new Vector3(0f, -0.5f, zc + 30f), new Vector3(420f, 1f, zl + 120f), ground);
            Box(root.transform, "Road", new Vector3(0f, -0.03f, zc), new Vector3(RoadHalfWidth * 2f, 0.1f, zl), asphalt);
            for (int s = -1; s <= 1; s += 2)
                Box(root.transform, "Sidewalk", new Vector3(s * (RoadHalfWidth + SidewalkWidth * 0.5f), SidewalkHeight * 0.5f, zc),
                    new Vector3(SidewalkWidth, SidewalkHeight, zl), kerb);
            for (float z = z0 + 4f; z < z1 - 4f; z += 9f)
                Box(root.transform, "Dash", new Vector3(0f, 0.03f, z), new Vector3(0.25f, 0.02f, 4f), paint);

            // ---- buildings along both sides
            Material tank = KhanMaterials.Lit(new Color(0.05f, 0.05f, 0.06f), 0.4f, 0.2f);
            for (int side = -1; side <= 1; side += 2)
            {
                float z = z0 + 5f;
                while (z < z1 - 12f)
                {
                    float w = Rand(rng, 11f, 19f);
                    float d = Rand(rng, 12f, 20f);
                    float h = Rand(rng, 9f, 36f);
                    int tint = rng.Next(Tints.Length);
                    int variant = rng.Next(3);

                    GameObject b = new GameObject("Building");
                    b.transform.SetParent(root.transform, false);
                    b.transform.localPosition = new Vector3(side * (inner + d * 0.5f), 0f, z + w * 0.5f);
                    b.AddComponent<MeshFilter>().sharedMesh = BuildingMesh(d, h, w);
                    MeshRenderer mr = b.AddComponent<MeshRenderer>();
                    mr.sharedMaterial = buildingMats[variant * Tints.Length + tint];

                    if (rng.NextDouble() < 0.65)
                    {
                        Color sc = SignColors[rng.Next(SignColors.Length)];
                        Box(b.transform, "Sign", new Vector3(-side * (d * 0.5f + 0.15f), 3.6f, 0f),
                            new Vector3(0.3f, 1.4f, w * 0.7f), KhanMaterials.Unlit(sc));
                    }
                    if (rng.NextDouble() < 0.8)
                    {
                        Box(b.transform, "WaterTank", new Vector3(Rand(rng, -d * 0.3f, d * 0.3f), h + 0.8f, Rand(rng, -w * 0.3f, w * 0.3f)),
                            new Vector3(1.6f, 0.8f, 1.6f), tank, PrimitiveType.Cylinder);
                    }
                    z += w + (rng.NextDouble() < 0.25 ? Rand(rng, 2.5f, 4f) : 0.4f);
                }
            }

            // ---- street lamps
            Material pole = KhanMaterials.Lit(new Color(0.12f, 0.12f, 0.13f), 0.3f, 0.3f);
            Material lampHead = KhanMaterials.Unlit(new Color(1f, 0.85f, 0.55f));
            for (int side = -1; side <= 1; side += 2)
            {
                for (float z = z0 + 10f; z < z1 - 10f; z += 26f)
                {
                    float x = side * (RoadHalfWidth + 0.8f);
                    Box(root.transform, "LampPole", new Vector3(x, SidewalkHeight + 2.6f, z), new Vector3(0.18f, 2.6f, 0.18f), pole, PrimitiveType.Cylinder);
                    Box(root.transform, "LampHead", new Vector3(x - side * 0.9f, 5.7f, z), new Vector3(0.6f, 0.14f, 0.6f), lampHead);
                    CinematicFx.Glow(root.transform, new Vector3(x - side * 0.9f, 5.6f, z), 5f, new Color(1f, 0.72f, 0.38f, 0.7f));
                }
            }

            BuildMosque(root.transform, z1);
            return root;
        }

        static void BuildMosque(Transform root, float z1)
        {
            Material wall = KhanMaterials.Lit(new Color(0.88f, 0.84f, 0.74f), 0.15f, 0f);
            Material dome = KhanMaterials.Lit(new Color(0.12f, 0.52f, 0.42f), 0.7f, 0.4f);
            float cz = z1 + 14f;
            Box(root, "MosqueBase", new Vector3(0f, 5f, cz), new Vector3(34f, 10f, 28f), wall);
            Box(root, "MosqueDome", new Vector3(0f, 12f, cz), new Vector3(20f, 14f, 20f), dome, PrimitiveType.Sphere);
            Box(root, "DomeFinial", new Vector3(0f, 19.5f, cz), new Vector3(0.5f, 1.8f, 0.5f), KhanMaterials.Unlit(new Color(1f, 0.85f, 0.4f)), PrimitiveType.Cylinder);
            Box(root, "MosqueEntrance", new Vector3(0f, 3.2f, z1 - 0.1f), new Vector3(7f, 6.4f, 0.3f), KhanMaterials.Unlit(new Color(1f, 0.75f, 0.35f)));
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = 0; sz < 2; sz++)
                {
                    float mz = z1 + 4f + sz * 20f;
                    Box(root, "Minaret", new Vector3(sx * 18f, 14f, mz), new Vector3(2.2f, 14f, 2.2f), wall, PrimitiveType.Cylinder);
                    Box(root, "MinaretTop", new Vector3(sx * 18f, 28.8f, mz), new Vector3(3.2f, 3.2f, 3.2f), dome, PrimitiveType.Sphere);
                    CinematicFx.Glow(root, new Vector3(sx * 18f, 31f, mz), 14f, new Color(0.2f, 1f, 0.55f, 0.8f));
                }
            Material hills = KhanMaterials.Unlit(new Color(0.30f, 0.22f, 0.30f));
            Box(root, "HillA", new Vector3(-150f, -10f, z1 + 140f), new Vector3(320f, 120f, 200f), hills, PrimitiveType.Sphere);
            Box(root, "HillB", new Vector3(130f, -15f, z1 + 160f), new Vector3(300f, 100f, 200f), hills, PrimitiveType.Sphere);
        }

        // ------------------------------------------------------------------ helpers
        static float Rand(System.Random r, float a, float b) { return a + (float)r.NextDouble() * (b - a); }

        static GameObject Box(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat, PrimitiveType type = PrimitiveType.Cube)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        static void EnsureAssets()
        {
            if (buildingMats != null && buildingMats[0] != null && windowTex[0] != null) return;
            windowTex = new Texture2D[3];
            buildingMats = new Material[3 * Tints.Length];
            for (int v = 0; v < 3; v++)
            {
                windowTex[v] = MakeWindowTexture(100 + v * 17);
                for (int t = 0; t < Tints.Length; t++)
                    buildingMats[v * Tints.Length + t] = KhanMaterials.Building(windowTex[v], Tints[t]);
            }
        }

        /// <summary>128x128 texture = 4x4 window cells. Alpha channel marks lit windows (used as the self-illumination mask).</summary>
        static Texture2D MakeWindowTexture(int seed)
        {
            const int S = 128, C = 32;
            System.Random r = new System.Random(seed);
            bool[,] lit = new bool[4, 4];
            for (int a = 0; a < 4; a++) for (int b = 0; b < 4; b++) lit[a, b] = r.NextDouble() < 0.38;

            Texture2D t = new Texture2D(S, S, TextureFormat.RGBA32, true);
            t.wrapMode = TextureWrapMode.Repeat;
            t.filterMode = FilterMode.Bilinear;
            Color32[] px = new Color32[S * S];
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    int lx = x % C, ly = y % C;
                    bool win = lx >= 9 && lx < 23 && ly >= 8 && ly < 22;
                    bool frame = lx >= 8 && lx < 24 && ly >= 7 && ly < 23 && !win;
                    Color32 c;
                    if (win) c = lit[x / C, y / C] ? new Color32(255, 208, 120, 255) : new Color32(36, 46, 66, 0);
                    else if (frame) c = new Color32(120, 110, 100, 0);
                    else if (ly < 2) c = new Color32(215, 215, 215, 0);
                    else c = new Color32(255, 255, 255, 0);
                    px[y * S + x] = c;
                }
            t.SetPixels32(px);
            t.Apply(true);
            return t;
        }

        /// <summary>Box without a bottom face. UVs are in world units so windows stay square on every building size.</summary>
        static Mesh BuildingMesh(float sx, float h, float sz)
        {
            float hx = sx * 0.5f, hz = sz * 0.5f, tile = 12.8f;
            List<Vector3> v = new List<Vector3>();
            List<Vector3> n = new List<Vector3>();
            List<Vector2> uv = new List<Vector2>();
            List<int> t = new List<int>();

            Quad(v, n, uv, t, new Vector3(-hx, 0, hz), new Vector3(hx, 0, hz), new Vector3(hx, h, hz), new Vector3(-hx, h, hz), Vector3.forward, sx / tile, h / tile);
            Quad(v, n, uv, t, new Vector3(hx, 0, -hz), new Vector3(-hx, 0, -hz), new Vector3(-hx, h, -hz), new Vector3(hx, h, -hz), Vector3.back, sx / tile, h / tile);
            Quad(v, n, uv, t, new Vector3(hx, 0, hz), new Vector3(hx, 0, -hz), new Vector3(hx, h, -hz), new Vector3(hx, h, hz), Vector3.right, sz / tile, h / tile);
            Quad(v, n, uv, t, new Vector3(-hx, 0, -hz), new Vector3(-hx, 0, hz), new Vector3(-hx, h, hz), new Vector3(-hx, h, -hz), Vector3.left, sz / tile, h / tile);
            // roof: all UVs sit in the plain-wall corner of the texture
            int i = v.Count;
            Quad(v, n, uv, t, new Vector3(-hx, h, hz), new Vector3(hx, h, hz), new Vector3(hx, h, -hz), new Vector3(-hx, h, -hz), Vector3.up, 0f, 0f);
            for (int k = i; k < i + 4; k++) uv[k] = new Vector2(0.01f, 0.01f);

            Mesh m = new Mesh();
            m.name = "BuildingMesh";
            m.SetVertices(v);
            m.SetNormals(n);
            m.SetUVs(0, uv);
            m.SetTriangles(t, 0);
            m.RecalculateBounds();
            return m;
        }

        static void Quad(List<Vector3> v, List<Vector3> n, List<Vector2> uv, List<int> t,
            Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal, float uw, float uh)
        {
            int i = v.Count;
            v.Add(a); v.Add(b); v.Add(c); v.Add(d);
            for (int k = 0; k < 4; k++) n.Add(normal);
            uv.Add(new Vector2(0f, 0f)); uv.Add(new Vector2(uw, 0f)); uv.Add(new Vector2(uw, uh)); uv.Add(new Vector2(0f, uh));
            // Unity front faces are clockwise; pick the winding whose geometric normal matches the intended one.
            if (Vector3.Dot(Vector3.Cross(c - a, b - a), normal) >= 0f)
            { t.Add(i); t.Add(i + 2); t.Add(i + 1); t.Add(i); t.Add(i + 3); t.Add(i + 2); }
            else
            { t.Add(i); t.Add(i + 1); t.Add(i + 2); t.Add(i); t.Add(i + 2); t.Add(i + 3); }
        }
    }
}
