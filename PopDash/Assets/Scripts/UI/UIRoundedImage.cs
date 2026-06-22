using UnityEngine;
using UnityEngine.UI;

namespace PopDash
{
    /// <summary>
    /// Image with a rounded-rect mesh so corners stay pill-shaped at any aspect ratio.
    /// </summary>
    public class UIRoundedImage : Image
    {
        [SerializeField, Range(0f, 0.5f)] private float radiusRatio = 0.5f;
        [SerializeField, Range(3, 16)] private int cornerSegments = 8;
        [SerializeField] private float cornerRadiusPixels = -1f;

        public float RadiusRatio
        {
            get => radiusRatio;
            set
            {
                radiusRatio = Mathf.Clamp(value, 0f, 0.5f);
                SetVerticesDirty();
            }
        }

        public float CornerRadiusPixels
        {
            get => cornerRadiusPixels;
            set
            {
                cornerRadiusPixels = value;
                SetVerticesDirty();
            }
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();

            var rect = GetPixelAdjustedRect();
            if (rect.width <= 0.001f || rect.height <= 0.001f)
                return;

            var radius = cornerRadiusPixels > 0f
                ? cornerRadiusPixels
                : Mathf.Min(rect.width, rect.height) * radiusRatio;
            radius = Mathf.Min(radius, rect.width * 0.5f, rect.height * 0.5f);

            if (radius <= 0.001f)
            {
                AddQuad(vh, rect.xMin, rect.yMin, rect.xMax, rect.yMax, rect);
                return;
            }

            var uv = sprite != null
                ? UnityEngine.Sprites.DataUtility.GetInnerUV(sprite)
                : new Vector4(0f, 0f, 1f, 1f);

            var left = rect.xMin;
            var right = rect.xMax;
            var bottom = rect.yMin;
            var top = rect.yMax;

            AddQuad(vh, left + radius, bottom + radius, right - radius, top - radius, rect, uv);

            AddQuad(vh, left + radius, bottom, right - radius, bottom + radius, rect, uv);
            AddQuad(vh, left + radius, top - radius, right - radius, top, rect, uv);
            AddQuad(vh, left, bottom + radius, left + radius, top - radius, rect, uv);
            AddQuad(vh, right - radius, bottom + radius, right, top - radius, rect, uv);

            AddCornerArc(vh, left + radius, bottom + radius, radius, 180f, 270f, rect, uv);
            AddCornerArc(vh, right - radius, bottom + radius, radius, 270f, 360f, rect, uv);
            AddCornerArc(vh, right - radius, top - radius, radius, 0f, 90f, rect, uv);
            AddCornerArc(vh, left + radius, top - radius, radius, 90f, 180f, rect, uv);
        }

        private void AddCornerArc(VertexHelper vh, float cx, float cy, float radius,
            float startDeg, float endDeg, Rect rect, Vector4 uv)
        {
            var startIndex = vh.currentVertCount;
            vh.AddVert(new Vector3(cx, cy, 0f), color, MapUv(cx, cy, rect, uv));

            var steps = Mathf.Max(3, cornerSegments);
            for (var i = 0; i <= steps; i++)
            {
                var t = i / (float)steps;
                var angle = Mathf.Lerp(startDeg, endDeg, t) * Mathf.Deg2Rad;
                var x = cx + Mathf.Cos(angle) * radius;
                var y = cy + Mathf.Sin(angle) * radius;
                vh.AddVert(new Vector3(x, y, 0f), color, MapUv(x, y, rect, uv));
            }

            for (var i = 0; i < steps; i++)
                vh.AddTriangle(startIndex, startIndex + 1 + i, startIndex + 2 + i);
        }

        private void AddQuad(VertexHelper vh, float xMin, float yMin, float xMax, float yMax, Rect rect, Vector4? uvOverride = null)
        {
            if (xMax <= xMin || yMax <= yMin)
                return;

            var uv = uvOverride ?? (sprite != null
                ? UnityEngine.Sprites.DataUtility.GetInnerUV(sprite)
                : new Vector4(0f, 0f, 1f, 1f));

            var start = vh.currentVertCount;
            vh.AddVert(new Vector3(xMin, yMin, 0f), color, MapUv(xMin, yMin, rect, uv));
            vh.AddVert(new Vector3(xMin, yMax, 0f), color, MapUv(xMin, yMax, rect, uv));
            vh.AddVert(new Vector3(xMax, yMax, 0f), color, MapUv(xMax, yMax, rect, uv));
            vh.AddVert(new Vector3(xMax, yMin, 0f), color, MapUv(xMax, yMin, rect, uv));
            vh.AddTriangle(start, start + 1, start + 2);
            vh.AddTriangle(start, start + 2, start + 3);
        }

        private static Vector2 MapUv(float x, float y, Rect rect, Vector4 uv)
        {
            var u = Mathf.InverseLerp(rect.xMin, rect.xMax, x);
            var v = Mathf.InverseLerp(rect.yMin, rect.yMax, y);
            return new Vector2(Mathf.Lerp(uv.x, uv.z, u), Mathf.Lerp(uv.y, uv.w, v));
        }
    }
}
