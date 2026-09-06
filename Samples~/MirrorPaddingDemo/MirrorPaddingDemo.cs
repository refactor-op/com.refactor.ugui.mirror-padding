using UnityEngine;
using UnityEngine.UI;
using MirrorPaddingEffect = Refactor.Ugui.MirrorPadding.MirrorPadding;

namespace Refactor.Ugui.MirrorPadding.Demo
{
    [DisallowMultipleComponent]
    public sealed class MirrorPaddingDemo : MonoBehaviour
    {
        private Texture2D _texture;
        private Sprite _sprite;
        private MirrorPaddingEffect _padding;

        private void Start()
        {
            var canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var imageObject = new GameObject(
                "Mirrored Image",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image),
                typeof(MirrorPaddingEffect));
            imageObject.transform.SetParent(canvasObject.transform, false);
            var rect = (RectTransform)imageObject.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(180f, 180f);

            _texture = BuildTexture();
            _sprite = Sprite.Create(
                _texture,
                new Rect(0f, 0f, _texture.width, _texture.height),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect);

            var image = imageObject.GetComponent<Image>();
            image.sprite = _sprite;
            image.type = Image.Type.Simple;
            image.useSpriteMesh = false;

            _padding = imageObject.GetComponent<MirrorPaddingEffect>();
            _padding.Padding = new Vector2(60f, 60f);
            _padding.MaxPaddingRatio = 0.5f;
        }

        private void OnGUI()
        {
            GUILayout.BeginVertical(GUI.skin.box, GUILayout.Width(420f));
            GUILayout.Label("Refactor.Ugui.MirrorPadding 0.1.0");
            if (_padding != null)
            {
                var padding = _padding.Padding;
                GUILayout.Label($"Horizontal padding: {padding.x:F0}");
                padding.x = GUILayout.HorizontalSlider(padding.x, 0f, 120f);
                GUILayout.Label($"Vertical padding: {padding.y:F0}");
                padding.y = GUILayout.HorizontalSlider(padding.y, 0f, 120f);
                _padding.Padding = padding;

                GUILayout.Label($"Maximum ratio: {_padding.MaxPaddingRatio:F2}");
                _padding.MaxPaddingRatio = GUILayout.HorizontalSlider(_padding.MaxPaddingRatio, 0f, 1f);
            }

            GUILayout.EndVertical();
        }

        private void OnDestroy()
        {
            if (_sprite != null)
                Destroy(_sprite);
            if (_texture != null)
                Destroy(_texture);
        }

        private static Texture2D BuildTexture()
        {
            const int size = 8;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };

            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var color = new Color(0.15f, 0.2f, 0.25f, 1f);
                if (x == 0) color = Color.red;
                else if (x == size - 1) color = Color.green;
                else if (y == 0) color = Color.blue;
                else if (y == size - 1) color = Color.yellow;
                texture.SetPixel(x, y, color);
            }

            texture.Apply(false, false);
            return texture;
        }
    }
}
