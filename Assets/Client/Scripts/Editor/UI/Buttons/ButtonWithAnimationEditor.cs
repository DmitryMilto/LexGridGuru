using Client.UI.Buttons;
using UnityEditor;
using UnityEditor.UI;

namespace Client.Editor.UI.Buttons
{
	#if UNITY_EDITOR
			[CustomEditor(typeof(ButtonWithAnimation), true)]
		[CanEditMultipleObjects]
	public class ButtonWithAnimationEditor : ButtonEditor
	{
		private SerializedProperty _rectTransformProperty;
		private SerializedProperty _canvasGroupProperty;
		private SerializedProperty _textButtonProperty;
		private SerializedProperty _backgroundImageProperty;

		protected override void OnEnable()
		{
			base.OnEnable();
			_rectTransformProperty = serializedObject.FindProperty("_rectTransform");
			_canvasGroupProperty = serializedObject.FindProperty("_canvasGroup");
			_textButtonProperty = serializedObject.FindProperty("_textButton");
			_backgroundImageProperty = serializedObject.FindProperty("_backgroundImage");
		}

		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();
			EditorGUILayout.Space();
			serializedObject.Update();
			EditorGUILayout.PropertyField(_rectTransformProperty);
			EditorGUILayout.PropertyField(_canvasGroupProperty);
			EditorGUILayout.PropertyField(_textButtonProperty);
			EditorGUILayout.PropertyField(_backgroundImageProperty);

			serializedObject.ApplyModifiedProperties();
		}
	}
#endif

}
