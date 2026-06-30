using Client.View.GradientImages;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

namespace Client.Editor.View.GradientImages
{
    [CustomEditor(typeof(RadialGradientImage))]
    public class RadialGradientImageEditor : ImageEditor
    {
        private SerializedProperty _cornersColor;
        private SerializedProperty _centerColor;
        private SerializedProperty _pivotOffset;
        private SerializedProperty _cornersSize;

        protected override void OnEnable()
        {
            base.OnEnable();
            _cornersColor = serializedObject.FindProperty("_cornersColor");
            _centerColor = serializedObject.FindProperty("m_Color");
            _pivotOffset = serializedObject.FindProperty("_pivotOffset");
            _cornersSize = serializedObject.FindProperty("_cornersSize");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            EditorGUILayout.PropertyField(_cornersColor);
            EditorGUILayout.PropertyField(_centerColor, new GUIContent("Center Color"));
            EditorGUILayout.PropertyField(_cornersSize);
            EditorGUILayout.PropertyField(_pivotOffset);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
