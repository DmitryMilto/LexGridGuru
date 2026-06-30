using Client.UI.Buttons;
using ClientMigration.Scripts.UI.Elements;
using UnityEditor;
using UnityEditor.UI;

namespace Client.Editor
{
#if UNITY_EDITOR
	[CustomEditor(typeof(ButtonWithBadge), true)]
	[CanEditMultipleObjects]
	public class BadgeButtonEditor : ButtonEditor
	{
		 
		private SerializedProperty _badgeWithTextProperty;
		private SerializedProperty _backgroundImageProperty;
		private SerializedProperty _frameImageProperty;


		protected override void OnEnable()
		{
			base.OnEnable();
			_badgeWithTextProperty = serializedObject.FindProperty("_badgeWithText");
			_backgroundImageProperty = serializedObject.FindProperty("_backgroundImage");
			_frameImageProperty = serializedObject.FindProperty("_frameImage");
		}

		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();
			EditorGUILayout.Space();
			serializedObject.Update(); ;
			EditorGUILayout.PropertyField(_badgeWithTextProperty);
			EditorGUILayout.PropertyField(_backgroundImageProperty);
			EditorGUILayout.PropertyField(_frameImageProperty);

			serializedObject.ApplyModifiedProperties();
		}
	}
#endif

}
