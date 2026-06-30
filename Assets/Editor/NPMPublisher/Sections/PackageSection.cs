using System;
using System.Collections.Generic;
using Editor.NPMPublisher.Models;
using UnityEditor;
using UnityEngine;

namespace Editor.NPMPublisher.Sections
{
    public abstract class PackageSection
    {
        public static void OnGui(PackageViewModel model, Action<PackageViewModel> onPackAction,
            Action<PackageViewModel> onPublishAction, Action<PackageViewModel> onPackAndPublishAction,
            List<PackageViewModel> allPackages)
        {
            PackageInfoSection.Draw(model);
            
            DependenciesSection.Draw(model, allPackages);

            ChangesSection.Draw(model);

            DrawNewVersion(model);

            DrawActions(model, onPackAction, onPublishAction, onPackAndPublishAction);

            ChangelogSection.Draw(model);
        }

        private static void DrawNewVersion(PackageViewModel model)
        {
            EditorGUILayout.BeginHorizontal("helpBox");
            EditorGUILayout.LabelField("New version:", GUILayout.Width(100));
            model.NewVersion.Major = EditorGUILayout.IntField(model.NewVersion.Major, GUILayout.Width(40));
            model.NewVersion.Minor = EditorGUILayout.IntField(model.NewVersion.Minor, GUILayout.Width(40));
            model.NewVersion.Patch = EditorGUILayout.IntField(model.NewVersion.Patch, GUILayout.Width(40));
            model.NewVersion.Postfix = EditorGUILayout.TextField(model.NewVersion.Postfix, GUILayout.Width(100));
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(10);
        }

        private static void DrawActions(PackageViewModel model, Action<PackageViewModel> onPackAction,
            Action<PackageViewModel> onPublishAction, Action<PackageViewModel> onPackAndPublishAction)
        {
            GUILayout.Space(10);

            var sectionBoxStyle = new GUIStyle(EditorStyles.helpBox)
            {
                padding = new RectOffset(10, 10, 10, 10)
            };

            var sectionTitleStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 13,
                alignment = TextAnchor.MiddleCenter
            };

            EditorGUILayout.BeginVertical(sectionBoxStyle);
            EditorGUILayout.LabelField("🛠 Actions", sectionTitleStyle);
            GUILayout.Space(5);
            
            DrawReverseDependencies(model);
            ProcessButtonsOnGui(model, onPackAction, onPublishAction, onPackAndPublishAction);

            EditorGUILayout.EndVertical();
        }
        
        private static void DrawReverseDependencies(PackageViewModel model)
        {
            EditorGUILayout.BeginHorizontal("helpBox");
            
            var subSectionStyle = new GUIStyle(EditorStyles.helpBox)
            {
                padding = new RectOffset(10, 10, 6, 6)
            };

            var subTitleStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 12,
                alignment = TextAnchor.MiddleCenter
            };

            EditorGUILayout.BeginVertical(subSectionStyle);

            EditorGUILayout.LabelField("Update dependent packages", subTitleStyle);
            if (model.ReverseDependencies.Count == 0)
            {
                EditorGUILayout.LabelField("No dependent packages found.");
            }
            else
            {
                var index = 1;
                foreach (var dep in model.ReverseDependencies)
                {
                    var isSelected = model.SelectedReverseDependencies[dep];

                    var depBoxStyle = new GUIStyle(EditorStyles.helpBox)
                    {
                        padding = new RectOffset(8, 8, 4, 4),
                        margin = new RectOffset(0, 0, 4, 4)
                    };

                    if (isSelected)
                    {
                        GUI.backgroundColor = new Color(0.85f, 1f, 0.85f); // светло-зелёный фон
                    }

                    EditorGUILayout.BeginVertical(depBoxStyle);
                    EditorGUILayout.BeginHorizontal();

                    model.SelectedReverseDependencies[dep] = EditorGUILayout.ToggleLeft(
                        $"{index}. {dep.InfoModel.displayName}",
                        isSelected,
                        GUILayout.Width(250)
                    );

                    if (model.SelectedReverseDependencies[dep])
                    {
                        var versionStyle = new GUIStyle(EditorStyles.label)
                        {
                            normal = { textColor = new Color(0.2f, 0.6f, 0.2f) },
                            fontStyle = FontStyle.Bold
                        };
                        var currentVersion = dep.InfoModel.version;
                        var newVersion = BumpPatchVersion(currentVersion);
                        EditorGUILayout.LabelField($"{dep.InfoModel.version} → {newVersion}", versionStyle);
                    }
                    else
                    {
                        EditorGUILayout.LabelField($"Current: {dep.InfoModel.version}", EditorStyles.miniLabel);
                    }

                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.EndVertical();

                    GUI.backgroundColor = Color.white;
                    index++;
                }
            }
            EditorGUILayout.EndVertical();
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(10);
        }

        private static void ProcessButtonsOnGui(PackageViewModel model, Action<PackageViewModel> onPackAction,
            Action<PackageViewModel> onPublishAction, Action<PackageViewModel> onPackAndPublishAction)
        {
            var boxStyle = new GUIStyle(EditorStyles.helpBox)
            {
                padding = new RectOffset(10, 10, 10, 10)
            };

            EditorGUILayout.BeginVertical(boxStyle);
    
            GUILayout.Space(5);

            EditorGUILayout.BeginHorizontal();

            var buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fixedHeight = 32,
                fixedWidth = 120,
                fontSize = 11,
            };

            if(GUILayout.Button("Pack & Publish", buttonStyle))
            {
                onPackAndPublishAction?.Invoke(model);
            }
            //TODO: Pack section with deps separate from publish section (publish section with check box all tgz files)
            /*
            if (GUILayout.Button("Pack", buttonStyle))
            {
                onPackAction?.Invoke(model);
            }

            if (GUILayout.Button("Publish", buttonStyle))
            {
                onPublishAction?.Invoke(model);
            }*/

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();
        }
                
        private static string BumpPatchVersion(string version)
        {
            if (string.IsNullOrEmpty(version)) return "0.0.1";

            var parts = version.Split('.');
            if (parts.Length != 3) return version;

            return int.TryParse(parts[2], out var patch) ? $"{parts[0]}.{parts[1]}.{patch + 1}" : version;
        }

    }
}