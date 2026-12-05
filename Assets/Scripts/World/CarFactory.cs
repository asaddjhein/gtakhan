using UnityEngine;

namespace GTAKhan
{
    /// <summary>
    /// Builds a stylised car from primitives (body, cabin, wheels, lights). Front faces +Z.
    /// Stage 1 only needs cars for the intro and background traffic; the real drivable vehicle with
    /// physics and a proper model arrives in Stage 4.
    /// </summary>
    public static class CarFactory
    {
        public static GameObject Create(string name, Color paint, bool luxury, bool headlightsOn)
        {
            GameObject root = new GameObject(name);
            float len = luxury ? 5.0f : 4.3f;
            float wid = luxury ? 2.0f : 1.8f;

            Material paintMat = KhanMaterials.Lit(paint, luxury ? 0.9f : 0.55f, luxury ? 0.7f : 0.25f);
            Material glass = KhanMaterials.Lit(new Color(0.03f, 0.04f, 0.06f), 0.95f, 0.8f);
            Material rubber = KhanMaterials.Lit(new Color(0.02f, 0.02f, 0.02f), 0.2f, 0f);
            Material head = KhanMaterials.Unlit(new Color(1f, 0.95f, 0.8f));
            Material tail = KhanMaterials.Unlit(new Color(0.9f, 0.05f, 0.05f));

            Part(root, "Body", PrimitiveType.Cube, new Vector3(0f, 0.62f, 0f), new Vector3(wid, 0.62f, len), Quaternion.identity, paintMat);
            Part(root, "Cabin", PrimitiveType.Cube, new Vector3(0f, 1.12f, -len * 0.06f), new Vector3(wid * 0.86f, 0.5f, len * 0.5f), Quaternion.identity, glass);
            Part(root, "Roof", PrimitiveType.Cube, new Vector3(0f, 1.38f, -len * 0.06f), new Vector3(wid * 0.84f, 0.06f, len * 0.46f), Quaternion.identity, paintMat);

            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    Part(root, "Wheel", PrimitiveType.Cylinder,
                        new Vector3(sx * (wid * 0.5f - 0.08f), 0.36f, sz * len * 0.31f),
                        new Vector3(0.72f, 0.14f, 0.72f), Quaternion.Euler(0f, 0f, 90f), rubber);

            for (int sx = -1; sx <= 1; sx += 2)
            {
                Part(root, "HeadLamp", PrimitiveType.Cube, new Vector3(sx * wid * 0.33f, 0.68f, len * 0.5f + 0.01f), new Vector3(0.4f, 0.14f, 0.06f), Quaternion.identity, head);
                Part(root, "TailLamp", PrimitiveType.Cube, new Vector3(sx * wid * 0.34f, 0.7f, -len * 0.5f - 0.01f), new Vector3(0.4f, 0.12f, 0.06f), Quaternion.identity, tail);
            }

            if (headlightsOn)
            {
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    GameObject l = new GameObject("Headlight");
                    l.transform.SetParent(root.transform, false);
                    l.transform.localPosition = new Vector3(sx * wid * 0.33f, 0.68f, len * 0.5f);
                    l.transform.localRotation = Quaternion.Euler(4f, 0f, 0f);
                    Light light = l.AddComponent<Light>();
                    light.type = LightType.Spot;
                    light.range = 26f;
                    light.spotAngle = 55f;
                    light.color = new Color(1f, 0.93f, 0.78f);
                    light.intensity = 0f; // the intro ramps this up
                    light.shadows = LightShadows.None;
                }
            }
            return root;
        }

        static void Part(GameObject root, string name, PrimitiveType type, Vector3 pos, Vector3 scale, Quaternion rot, Material mat)
        {
            GameObject p = GameObject.CreatePrimitive(type);
            p.name = name;
            Object.Destroy(p.GetComponent<Collider>());
            p.transform.SetParent(root.transform, false);
            p.transform.localPosition = pos;
            p.transform.localRotation = rot;
            p.transform.localScale = scale;
            p.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }
    }
}
