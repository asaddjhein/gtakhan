using UnityEngine;

namespace GTAKhan
{
    /// <summary>
    /// Stage 1 placeholder body for KHAN built from primitives (charcoal kurta, shalwar, pakol cap, beard,
    /// maroon shawl). Faces +Z, feet at y = 0, about 2.05 m tall.
    /// The real rigged character with walk/run/jump/drive animations replaces this in Stage 3.
    /// </summary>
    public static class KhanModel
    {
        public static GameObject Create()
        {
            GameObject root = new GameObject("KHAN");
            Material kurta = KhanMaterials.Lit(new Color(0.10f, 0.11f, 0.14f), 0.25f, 0f);
            Material shalwar = KhanMaterials.Lit(new Color(0.14f, 0.14f, 0.16f), 0.2f, 0f);
            Material skin = KhanMaterials.Lit(new Color(0.62f, 0.44f, 0.32f), 0.3f, 0f);
            Material dark = KhanMaterials.Lit(new Color(0.04f, 0.03f, 0.03f), 0.1f, 0f);
            Material cap = KhanMaterials.Lit(new Color(0.55f, 0.45f, 0.32f), 0.1f, 0f);
            Material shawl = KhanMaterials.Lit(new Color(0.42f, 0.08f, 0.08f), 0.15f, 0f);

            for (int s = -1; s <= 1; s += 2)
            {
                Part(root, "Leg", PrimitiveType.Cylinder, new Vector3(s * 0.13f, 0.48f, 0f), new Vector3(0.26f, 0.48f, 0.26f), Quaternion.identity, shalwar);
                Part(root, "Shoe", PrimitiveType.Cube, new Vector3(s * 0.13f, 0.05f, 0.05f), new Vector3(0.22f, 0.10f, 0.34f), Quaternion.identity, dark);
                Part(root, "Arm", PrimitiveType.Capsule, new Vector3(s * 0.43f, 1.40f, 0f), new Vector3(0.14f, 0.34f, 0.14f), Quaternion.Euler(0f, 0f, -s * 8f), kurta);
                Part(root, "Hand", PrimitiveType.Sphere, new Vector3(s * 0.48f, 1.03f, 0f), new Vector3(0.12f, 0.12f, 0.12f), Quaternion.identity, skin);
            }
            Part(root, "Kurta", PrimitiveType.Capsule, new Vector3(0f, 1.25f, 0f), new Vector3(0.72f, 0.62f, 0.42f), Quaternion.identity, kurta);
            Part(root, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.90f, 0f), new Vector3(0.26f, 0.30f, 0.28f), Quaternion.identity, skin);
            Part(root, "Beard", PrimitiveType.Sphere, new Vector3(0f, 1.80f, 0.07f), new Vector3(0.24f, 0.20f, 0.20f), Quaternion.identity, dark);
            Part(root, "Pakol", PrimitiveType.Sphere, new Vector3(0f, 2.04f, 0f), new Vector3(0.34f, 0.13f, 0.34f), Quaternion.identity, cap);
            Part(root, "ShawlTop", PrimitiveType.Cube, new Vector3(0f, 1.78f, -0.02f), new Vector3(0.86f, 0.12f, 0.50f), Quaternion.Euler(0f, 0f, -8f), shawl);
            Part(root, "ShawlBack", PrimitiveType.Cube, new Vector3(0.2f, 1.35f, -0.24f), new Vector3(0.50f, 0.70f, 0.06f), Quaternion.Euler(0f, 0f, -6f), shawl);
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
