using ClientMigration.Scripts.UI.Elements.Settings;
using UnityEditor;
using UnityEditor.UI;

namespace Client.Editor
{
#if UNITY_EDITOR
	[CustomEditor(typeof(FontSetButton), true)]
	[CanEditMultipleObjects]
	public class FontSetButtonEditor : ButtonEditor
	{
		private SerializedProperty _imageProperty;
		private SerializedProperty _textProperty;

		protected override void OnEnable()
		{
			base.OnEnable();
			_imageProperty = serializedObject.FindProperty("_background");
			_textProperty = serializedObject.FindProperty("_text");
		}

		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();
			EditorGUILayout.Space();
			serializedObject.Update();
			EditorGUILayout.PropertyField(_imageProperty);
			EditorGUILayout.PropertyField(_textProperty);

			serializedObject.ApplyModifiedProperties();
		}
	}
#endif
}
