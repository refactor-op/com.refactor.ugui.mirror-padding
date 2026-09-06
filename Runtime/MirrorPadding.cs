using UnityEngine;
using UnityEngine.UI;

namespace Refactor.Ugui.MirrorPadding
{
    /// <summary>Adds mirrored edge padding to a Simple uGUI Image.</summary>
    /// <remarks>
    /// Requires <see cref="Image.Type.Simple"/> with Use Sprite Mesh disabled. Other Image types are
    /// left unchanged because they generate different mesh topology.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Image))]
    // Continue uGUI's built-in Effects order: Shadow 80, Outline 81, Position As UV1 82.
    [AddComponentMenu("UI/Effects/Mirror Padding", 83)]
    public sealed class MirrorPadding : BaseMeshEffect
    {
        [SerializeField, Tooltip("Reflected extent added to each side, in local units.")]
        private Vector2 padding;

        [SerializeField, Range(0f, 1f)]
        [Tooltip("Caps each side at this fraction of the Image rect; 0.5 at most doubles its full size.")]
        private float maxPaddingRatio = 0.5f;

        /// <summary>Gets or sets symmetric reflected padding: X on left and right, Y on bottom and top, in local units.</summary>
        public Vector2 Padding
        {
            get => padding;
            set
            {
                var next = value.NonNegative();
                if (padding == next)
                    return;

                padding = next;
                graphic.SetVerticesDirty();
            }
        }

        /// <summary>Gets or sets each side's limit as a clamped 0–1 fraction of the corresponding Image axis.</summary>
        public float MaxPaddingRatio
        {
            get => maxPaddingRatio;
            set
            {
                var next = Mathf.Clamp01(value);
                if (maxPaddingRatio == next)
                    return;

                maxPaddingRatio = next;
                graphic.SetVerticesDirty();
            }
        }

        /// <inheritdoc/>
        public override void ModifyMesh(VertexHelper vertices)
        {
            var image = graphic as Image;
            if (!IsActive() || image == null || image.type != Image.Type.Simple ||
                image.useSpriteMesh || image.overrideSprite == null || vertices.currentVertCount != 4)
                return;

            var bottomLeft = default(UIVertex);
            var topLeft = default(UIVertex);
            var topRight = default(UIVertex);
            var bottomRight = default(UIVertex);
            vertices.PopulateUIVertex(ref bottomLeft, 0);
            vertices.PopulateUIVertex(ref topLeft, 1);
            vertices.PopulateUIVertex(ref topRight, 2);
            vertices.PopulateUIVertex(ref bottomRight, 3);

            var width = bottomRight.position.x - bottomLeft.position.x;
            var height = topLeft.position.y - bottomLeft.position.y;
            if (width <= 0f || height <= 0f)
                return;

            var paddingX = Mathf.Min(padding.x, width * maxPaddingRatio);
            var paddingY = Mathf.Min(padding.y, height * maxPaddingRatio);
            if (paddingX <= 0f && paddingY <= 0f)
                return;

            var xMin = bottomLeft.position.x;
            var xMax = bottomRight.position.x;
            var yMin = bottomLeft.position.y;
            var yMax = topLeft.position.y;
            var uMin = bottomLeft.uv0.x;
            var uMax = bottomRight.uv0.x;
            var vMin = bottomLeft.uv0.y;
            var vMax = topLeft.uv0.y;
            var stripU = (uMax - uMin) * paddingX / width;
            var stripV = (vMax - vMin) * paddingY / height;

            if (paddingX > 0f)
            {
                AddQuad(vertices, bottomLeft, topLeft, topRight, bottomRight,
                    xMin - paddingX, yMin, xMin, yMax,
                    uMin + stripU, vMin, uMin, vMax);
                AddQuad(vertices, bottomLeft, topLeft, topRight, bottomRight,
                    xMax, yMin, xMax + paddingX, yMax,
                    uMax, vMin, uMax - stripU, vMax);
            }

            if (paddingY > 0f)
            {
                AddQuad(vertices, bottomLeft, topLeft, topRight, bottomRight,
                    xMin, yMin - paddingY, xMax, yMin,
                    uMin, vMin + stripV, uMax, vMin);
                AddQuad(vertices, bottomLeft, topLeft, topRight, bottomRight,
                    xMin, yMax, xMax, yMax + paddingY,
                    uMin, vMax, uMax, vMax - stripV);
            }

            if (paddingX <= 0f || paddingY <= 0f)
                return;

            AddQuad(vertices, bottomLeft, topLeft, topRight, bottomRight,
                xMin - paddingX, yMin - paddingY, xMin, yMin,
                uMin + stripU, vMin + stripV, uMin, vMin);
            AddQuad(vertices, bottomLeft, topLeft, topRight, bottomRight,
                xMax, yMin - paddingY, xMax + paddingX, yMin,
                uMax, vMin + stripV, uMax - stripU, vMin);
            AddQuad(vertices, bottomLeft, topLeft, topRight, bottomRight,
                xMin - paddingX, yMax, xMin, yMax + paddingY,
                uMin + stripU, vMax, uMin, vMax - stripV);
            AddQuad(vertices, bottomLeft, topLeft, topRight, bottomRight,
                xMax, yMax, xMax + paddingX, yMax + paddingY,
                uMax, vMax, uMax - stripU, vMax - stripV);
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            padding = padding.NonNegative();
            maxPaddingRatio = Mathf.Clamp01(maxPaddingRatio);
            base.OnValidate();
        }
#endif

        private static void AddQuad(
            VertexHelper vertices,
            in UIVertex bottomLeft,
            in UIVertex topLeft,
            in UIVertex topRight,
            in UIVertex bottomRight,
            float xMin,
            float yMin,
            float xMax,
            float yMax,
            float uMin,
            float vMin,
            float uMax,
            float vMax)
        {
            var start = vertices.currentVertCount;
            vertices.AddVert(bottomLeft.WithPositionAndUv(xMin, yMin, uMin, vMin));
            vertices.AddVert(topLeft.WithPositionAndUv(xMin, yMax, uMin, vMax));
            vertices.AddVert(topRight.WithPositionAndUv(xMax, yMax, uMax, vMax));
            vertices.AddVert(bottomRight.WithPositionAndUv(xMax, yMin, uMax, vMin));
            vertices.AddTriangle(start, start + 1, start + 2);
            vertices.AddTriangle(start + 2, start + 3, start);
        }
    }

    internal static class MirrorPaddingExtensions
    {
        internal static UIVertex WithPositionAndUv(this UIVertex vertex, float x, float y, float u, float v)
        {
            vertex.position = new Vector3(x, y, vertex.position.z);
            vertex.uv0 = new Vector4(u, v, vertex.uv0.z, vertex.uv0.w);
            return vertex;
        }

        internal static Vector2 NonNegative(this Vector2 value) => new(NonNegative(value.x), NonNegative(value.y));
        internal static float NonNegative(this float value) => Mathf.Max(0f, value);
    }
}
