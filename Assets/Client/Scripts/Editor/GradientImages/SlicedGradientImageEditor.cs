using Client.View.GradientImages;
using UnityEditor;
using UnityEditor.UI;

namespace Client.Editor.View.GradientImages
{
    [CustomEditor(typeof(SlicedGradientImage))]
    public class SlicedGradientImageEditor: ImageEditor
    {
        private SerializedProperty _slices;


        protected override void OnEnable()
        {
            base.OnEnable();
            _slices = serializedObject.FindProperty("_slices");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            EditorGUILayout.PropertyField(_slices);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
