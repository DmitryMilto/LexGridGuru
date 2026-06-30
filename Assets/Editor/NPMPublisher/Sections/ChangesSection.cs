using System.IO;
using Editor.NPMPublisher.Models;
using UnityEditor;
using UnityEngine;

namespace Editor.NPMPublisher.Sections
{
    public abstract class ChangesSection
    {
        public static void Draw(PackageViewModel viewModel)
        {
            var packagePath = viewModel.Path.Replace("\\", "/"); // путь к модулю, напр. "Assets/Modules/Module1"
            if (!Directory.Exists(packagePath))
            {
                EditorGUILayout.HelpBox("Directory not found.", MessageType.Warning);
                return;
            }

            EditorGUILayout.BeginVertical("helpBox");
            
            var hasChanges = viewModel.GitChanges.Changes.Count > 0;

            GUI.contentColor = hasChanges ? Color.yellow : Color.gray;
            viewModel.GitChanges.Expanded = EditorGUILayout.Foldout(viewModel.GitChanges.Expanded, $"Changes {viewModel.InfoModel.displayName} ({viewModel.GitChanges.Changes.Count})", true);
            GUI.contentColor = Color.white;

            if (viewModel.GitChanges.Expanded && hasChanges)
            {
                EditorGUI.indentLevel++;
                foreach (var change in viewModel.GitChanges.Changes)
                {
                    EditorGUILayout.BeginHorizontal();

                    GUI.contentColor = GetColorByType(change.Type);
                    GUILayout.Label($"[{change.Type}]", GUILayout.Width(70));

                    GUI.contentColor = Color.white;
                    GUILayout.Label(change.Path);

                    EditorGUILayout.EndHorizontal();
                }
                EditorGUI.indentLevel--;
            }
            
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(10);
        }
        
        private static Color GetColorByType(string type) => type switch
        {
            "Added" => Color.green,
            "Modified" => Color.yellow,
            "Deleted" => Color.red,
            "Renamed" => Color.cyan,
            "Untracked" => Color.gray,
            _ => Color.white
        };
    }
}