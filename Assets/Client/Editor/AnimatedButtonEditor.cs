using ClientMigration.Scripts.UI.Elements;
using UnityEditor;
using UnityEditor.UI;

namespace Client.Editor
{
#if UNITY_EDITOR
	[CustomEditor(typeof(AnimatedButton), true)]
	[CanEditMultipleObjects]
	public class AnimatedButtonEditor : ButtonEditor
	{
		private SerializedProperty _rectTransformProperty;
		private SerializedProperty _canvasGroupProperty;

		protected override void OnEnable()
		{
			base.OnEnable();
			_rectTransformProperty = serializedObject.FindProperty("_rectTransform");
			_canvasGroupProperty = serializedObject.FindProperty("_canvasGroup");
		}

		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();
			EditorGUILayout.Space();
			serializedObject.Update();
			EditorGUILayout.PropertyField(_rectTransformProperty);
			EditorGUILayout.PropertyField(_canvasGroupProperty);

			serializedObject.ApplyModifiedProperties();
		}
	}
#endif

}
