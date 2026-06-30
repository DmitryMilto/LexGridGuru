using Client.View.GradientImages;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

namespace Client.Editor.View.GradientImages
{
    [CustomEditor(typeof(RadialGradientWithCenter))]
    public class RadialGradientWithCenterEditor : ImageEditor
    {
        private SerializedProperty _cornersColor;
        private SerializedProperty _centerColor;
        private SerializedProperty _circlePos;

        protected override void OnEnable()
        {
            base.OnEnable();
            _cornersColor = serializedObject.FindProperty("_cornersColor");
            _centerColor = serializedObject.FindProperty("m_Color");
            _circlePos = serializedObject.FindProperty("_circlePos");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            EditorGUILayout.PropertyField(_cornersColor);
            EditorGUILayout.PropertyField(_centerColor, new GUIContent("Center Color"));
            EditorGUILayout.PropertyField(_circlePos);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
