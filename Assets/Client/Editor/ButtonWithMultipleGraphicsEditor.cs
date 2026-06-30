using Client.UI.Buttons;
using UnityEditor;
using UnityEditor.UI;

namespace Client.Editor
{
#if UNITY_EDITOR
	[CustomEditor(typeof(ButtonWithMultipleGraphics), true)]
	[CanEditMultipleObjects]
	public class ButtonWithMultipleGraphicsEditor : ButtonEditor
	{
		private SerializedProperty _graphicsProperty;
		protected override void OnEnable()
		{
			base.OnEnable();
			_graphicsProperty = serializedObject.FindProperty("Graphics");
		}

		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();
			EditorGUILayout.Space();
			serializedObject.Update();
			EditorGUILayout.PropertyField(_graphicsProperty);

			serializedObject.ApplyModifiedProperties();
		}
	}
#endif
}
