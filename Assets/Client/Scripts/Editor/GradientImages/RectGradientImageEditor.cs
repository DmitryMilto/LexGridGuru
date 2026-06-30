using Client.View.GradientImages;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

namespace Client.Editor.View.GradientImages
{
    [CustomEditor(typeof(RectGradientImage))]
    public class RectGradientImageEditor : ImageEditor
    {
        private SerializedProperty _top, _bottom, _left, _right;


        protected override void OnEnable()
        {
            base.OnEnable();
            _bottom = serializedObject.FindProperty("_bottom");
            _top = serializedObject.FindProperty("m_Color");
            _left = serializedObject.FindProperty("_left");
            _right = serializedObject.FindProperty("_right");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            EditorGUILayout.PropertyField(_bottom);
            EditorGUILayout.PropertyField(_top, new GUIContent("Top"));
            EditorGUILayout.PropertyField(_left);
            EditorGUILayout.PropertyField(_right);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
