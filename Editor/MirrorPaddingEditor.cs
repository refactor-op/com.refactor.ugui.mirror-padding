using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using MirrorPaddingEffect = Refactor.Ugui.MirrorPadding.MirrorPadding;

namespace Refactor.Ugui.MirrorPadding.Editor
{
    [CustomEditor(typeof(MirrorPaddingEffect))]
    [CanEditMultipleObjects]
    internal sealed class MirrorPaddingEditor : UnityEditor.Editor
    {
        private SerializedProperty _padding;
        private SerializedProperty _maxPaddingRatio;

        private void OnEnable()
        {
            _padding = serializedObject.FindProperty("padding");
            _maxPaddingRatio = serializedObject.FindProperty("maxPaddingRatio");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.PropertyField(_padding);
            EditorGUILayout.PropertyField(_maxPaddingRatio);
            serializedObject.ApplyModifiedProperties();

            foreach (var item in targets)
            {
                var image = ((MirrorPaddingEffect)item).GetComponent<Image>();
                if (image != null && image.type == Image.Type.Simple && !image.useSpriteMesh)
                    continue;

                EditorGUILayout.HelpBox(
                    "Mirror Padding supports only a Simple Image with Use Sprite Mesh disabled. " +
                    "This component leaves other Image mesh topologies unchanged.",
                    MessageType.Warning);
                break;
            }
        }
    }
}
