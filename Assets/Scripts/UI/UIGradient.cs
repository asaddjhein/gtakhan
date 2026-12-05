using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GTAKhan
{
    /// <summary>
    /// Vertical colour gradient on any UI Text/Image, plus an optional diagonal "shine" band
    /// that can be swept across it. This is what gives the GTA KHAN title its metallic look.
    /// </summary>
    public class UIGradient : BaseMeshEffect
    {
        public Gradient gradient = new Gradient();
        float shine = -1f;
        public float shineWidth = 0.1f;

        public void SetShine(float value)
        {
            shine = value;
            if (graphic != null) graphic.SetVerticesDirty();
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh.currentVertCount == 0) return;

            List<UIVertex> verts = new List<UIVertex>();
            vh.GetUIVertexStream(verts);

            float minY = float.MaxValue, maxY = float.MinValue, minX = float.MaxValue, maxX = float.MinValue;
            for (int i = 0; i < verts.Count; i++)
            {
                Vector3 p = verts[i].position;
                if (p.y < minY) minY = p.y;
                if (p.y > maxY) maxY = p.y;
                if (p.x < minX) minX = p.x;
                if (p.x > maxX) maxX = p.x;
            }
            float h = Mathf.Max(0.0001f, maxY - minY);
            float w = Mathf.Max(0.0001f, maxX - minX);

            for (int i = 0; i < verts.Count; i++)
            {
                UIVertex v = verts[i];
                float ty = (v.position.y - minY) / h;
                Color c = gradient.Evaluate(ty);
                if (shine > -0.5f)
                {
                    float tx = (v.position.x - minX) / w;
                    float d = Mathf.Abs(tx - ty * 0.2f - shine);
                    float b = Mathf.Clamp01(1f - d / shineWidth);
                    c = Color.Lerp(c, Color.white, b * b * 0.9f);
                }
                c.a *= v.color.a / 255f;
                v.color = c;
                verts[i] = v;
            }

            vh.Clear();
            vh.AddUIVertexTriangleStream(verts);
        }
    }
}
