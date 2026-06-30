using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Editor.NPMPublisher.Models;
using UnityEditor;
using UnityEngine;

namespace Editor.NPMPublisher.Sections
{
    public static class ChangelogSection
    {
        public static void Draw(PackageViewModel package)
        {
            var changelog = package.Changelog;
            var foldoutStyle = new GUIStyle(EditorStyles.foldout)
            {
                fontStyle = FontStyle.Bold
            };
            var outerBoxStyle = new GUIStyle(GUI.skin.box)
            {
                margin = new RectOffset(4, 4, 4, 8),
                padding = new RectOffset(6, 6, 6, 6)
            };
            EditorGUILayout.BeginVertical(outerBoxStyle);
            package.Changelog.Expanded = EditorGUILayout.Foldout(package.Changelog.Expanded, "Changelog", true,
                foldoutStyle);
            if (package.Changelog.Expanded)
            {
                changelog.Init();
                if (!string.IsNullOrEmpty(changelog.loadedText))
                {
                    var style = GUI.skin.textArea;
                    var height = style.CalcHeight(new GUIContent(changelog.loadedText),
                        EditorGUIUtility.currentViewWidth - 40);

                    changelog.scroll = EditorGUILayout.BeginScrollView(changelog.scroll,
                        GUILayout.Height(Mathf.Min(height + 10, 300)));
                    EditorGUILayout.SelectableLabel(changelog.loadedText, style, GUILayout.ExpandHeight(true));
                    EditorGUILayout.EndScrollView();
                }

                changelog.list.DoLayoutList();
            }
            
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(10);
        }

        public static void Save(PackageViewModel package)
        {
            var changelog = package.Changelog;
            var valid = changelog.changes
                .Where(c => !string.IsNullOrWhiteSpace(c.Description))
                .ToList();

            if (valid.Count == 0)
            {
                Debug.LogWarning("No valid changes to save to changelog.");
                return;
            }

            package.InfoModel._upm = new UpmInfo
            {
                changelog = AppendUpmChangelog(valid)
            };

            AppendVersion(changelog.Path, string.Join(".", package.NewVersion), valid);
            changelog.loadedText = File.ReadAllText(changelog.Path);
            changelog.changes.Clear();
                    
            AssetDatabase.Refresh();
        }

        private static void AppendVersion(string path, string version, List<Change> changes)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"## [{version}] - {DateTime.UtcNow:yyyy-MM-dd}");

            var grouped = changes
                .GroupBy(c => c.Type)
                .OrderBy(g => g.Key);

            foreach (var group in grouped)
            {
                sb.AppendLine($"\n### {group.Key}");
                foreach (var change in group)
                    sb.AppendLine($"- {change.Description}");
            }

            sb.AppendLine();

            var old = File.Exists(path) ? File.ReadAllText(path) : "";
            File.WriteAllText(path, sb + old);
        }

        private static string AppendUpmChangelog(List<Change> changes)
        {
            var sb = new StringBuilder();
            var grouped = changes
                .GroupBy(c => c.Type)
                .OrderBy(g => g.Key);

            foreach (var group in grouped)
            {
                sb.AppendLine($"\n### {group.Key}");
                foreach (var change in group)
                    sb.AppendLine($"- {change.Description}");
            }

            return sb.ToString();
        }
    }
}
