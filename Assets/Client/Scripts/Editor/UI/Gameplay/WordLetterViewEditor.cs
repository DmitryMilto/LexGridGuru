using Client.Scripts.Gameplay;
using UnityEditor;

namespace Client.Editor.UI.Gameplay
{
	[CustomEditor(typeof(WordLetterView))]
	[CanEditMultipleObjects]
	public class WordLetterViewEditor : UnityEditor.Editor
	{
		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			DrawDefaultInspector();
			serializedObject.ApplyModifiedProperties();

			EditorGUILayout.Space();
			EditorGUILayout.LabelField("Runtime State", EditorStyles.boldLabel);

			if (targets.Length > 1)
			{
				EditorGUILayout.HelpBox("Runtime values are shown for a single selected object only.", MessageType.Info);
				return;
			}

			var wordLetterView = (WordLetterView)target;

			using (new EditorGUI.DisabledScope(true))
			{
				EditorGUILayout.IntField(nameof(WordLetterView.IndexInWord), wordLetterView.IndexInWord);
				EditorGUILayout.IntField(nameof(WordLetterView.Index), wordLetterView.Index);
				EditorGUILayout.IntField(nameof(WordLetterView.ProgressId), wordLetterView.ProgressId);
				EditorGUILayout.TextField(nameof(WordLetterView.Symbol), FormatChar(wordLetterView.Symbol));
				EditorGUILayout.Toggle(nameof(WordLetterView.IsEmpty), wordLetterView.IsEmpty);
				EditorGUILayout.Toggle(nameof(WordLetterView.IsComplete), wordLetterView.IsComplete);
				EditorGUILayout.Toggle(nameof(WordLetterView.IsSpecialSymbol), wordLetterView.IsSpecialSymbol);
			}
		}

		public override bool RequiresConstantRepaint() => EditorApplication.isPlaying;

		private static string FormatChar(char value)
		{
			if (value == '\0')
				return "<empty>";

			if (char.IsWhiteSpace(value))
				return $"<whitespace> ({(int)value})";

			return $"{value} ({(int)value})";
		}
	}
}
