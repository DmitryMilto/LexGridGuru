using Client.UI.Tabs;
using UnityEditor;
using UnityEditor.UI;

namespace Client.Editor
{
    /// <summary>
    ///   <para>Custom Editor for the Button Component.</para>
    /// </summary>
    [CustomEditor(typeof(TabButton), true)]
    [CanEditMultipleObjects]
    public class TabButtonEditor : ButtonEditor
    {
        private SerializedProperty m_ButtonTitleProperty;
        private SerializedProperty m_ButtonIconProperty;
        private SerializedProperty m_ButtonBadgeProperty;

        private SerializedProperty m_NormalTextColorProperty;
        private SerializedProperty m_PressedTextColorProperty;
        private SerializedProperty m_HighlightedTextColorProperty;
        private SerializedProperty m_DisabledTextColorProperty;

        private SerializedProperty m_NormalIconColorProperty;
        private SerializedProperty m_PressedIconColorProperty;
        private SerializedProperty m_HighlightedIconColorProperty;
        private SerializedProperty m_DisabledIconColorProperty;
    
        private SerializedProperty m_EnableIconProperty;


        protected override void OnEnable()
        {
            base.OnEnable();
            this.m_ButtonTitleProperty = this.serializedObject.FindProperty("_buttonTitle");
            this.m_ButtonIconProperty = this.serializedObject.FindProperty("_icon");
            this.m_ButtonBadgeProperty = this.serializedObject.FindProperty("_badge");
        
            this.m_NormalTextColorProperty = this.serializedObject.FindProperty("_normalTextColor");
            this.m_PressedTextColorProperty = this.serializedObject.FindProperty("_pressedTextColor");
            this.m_HighlightedTextColorProperty = this.serializedObject.FindProperty("_highlightedTextColor");
            this.m_DisabledTextColorProperty = this.serializedObject.FindProperty("_disabledTextColor");

            this.m_NormalIconColorProperty = this.serializedObject.FindProperty("_normalIconColor");
            this.m_HighlightedIconColorProperty = this.serializedObject.FindProperty("_highlightedIconColor");
            this.m_PressedIconColorProperty = this.serializedObject.FindProperty("_pressedIconColor");
            this.m_DisabledIconColorProperty = this.serializedObject.FindProperty("_disabledIconColor");
        
            this.m_EnableIconProperty = this.serializedObject.FindProperty("_enableImage");
        }

        /// <summary>
        ///   <para>See Editor.OnInspectorGUI.</para>
        /// </summary>
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            EditorGUILayout.Space();
            this.serializedObject.Update();
            EditorGUILayout.PropertyField(this.m_ButtonTitleProperty);
            EditorGUILayout.PropertyField(this.m_ButtonIconProperty);
            EditorGUILayout.PropertyField(this.m_ButtonBadgeProperty);
        
            EditorGUILayout.PropertyField(this.m_NormalTextColorProperty);
            EditorGUILayout.PropertyField(this.m_PressedTextColorProperty);
            EditorGUILayout.PropertyField(this.m_HighlightedTextColorProperty);
            EditorGUILayout.PropertyField(this.m_DisabledTextColorProperty);

            EditorGUILayout.PropertyField(this.m_NormalIconColorProperty);
            EditorGUILayout.PropertyField(this.m_PressedIconColorProperty);
            EditorGUILayout.PropertyField(this.m_HighlightedIconColorProperty);
            EditorGUILayout.PropertyField(this.m_DisabledIconColorProperty);
        
            EditorGUILayout.PropertyField(this.m_EnableIconProperty);
        
            this.serializedObject.ApplyModifiedProperties();
        }
    }
}