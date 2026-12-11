using UnityEngine;
using UnityEngine.UI;

namespace Willowhaven.MainMenu
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class MenuPrologueRope : MaskableGraphic
    {
        public Texture2D weave;

        Vector2 hook, bend, grip;
        public override Texture mainTexture => weave ? weave : base.mainTexture;

        public void SetShape(Vector2 bannerHook, Vector2 slack, Vector2 hand, float opacity)
        {
            hook = new Vector2(bannerHook.x, -bannerHook.y);
            bend = new Vector2(slack.x, -slack.y);
            grip = new Vector2(hand.x, -hand.y);
            var tint = color;
            tint.a = opacity;
            color = tint;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (color.a <= 0)
                return;

            const int segments = 18;
            const float halfWidth = 3.4f;
            const float weavePeriod = 20;
            Vector2 previous = hook;
            float distance = 0;
            for (int i = 0; i <= segments; i++)
            {
                float t = i/(float)segments;
                Vector2 a = Vector2.Lerp(hook, bend, t);
                Vector2 b = Vector2.Lerp(bend, grip, t);
                Vector2 point = Vector2.Lerp(a, b, t);
                Vector2 tangent = b - a;
                Vector2 normal = new Vector2(-tangent.y, tangent.x).normalized * halfWidth;
                distance += Vector2.Distance(previous, point);
                previous = point;
                float v = distance / weavePeriod;
                mesh.AddVert(point - normal, color, new Vector2(0, v));
                mesh.AddVert(point + normal, color, new Vector2(1, v));
                if (i == 0)
                    continue;
                int edge = 2*i;
                mesh.AddTriangle(edge-2, edge-1, edge);
                mesh.AddTriangle(edge, edge-1, edge+1);
            }
        }
    }
}
