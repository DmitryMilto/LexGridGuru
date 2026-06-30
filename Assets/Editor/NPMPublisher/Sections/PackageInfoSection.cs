using System;
using System.Collections.Generic;
using Editor.NPMPublisher.Models;
using UnityEditor;
using UnityEngine;

namespace Editor.NPMPublisher.Sections
{
    public abstract class PackageInfoSection
    {
        public static void Draw(PackageViewModel packageViewModel)
        {
            DrawGroup(packageViewModel,"Basic Info", DrawBasicGroup, true);
            DrawGroup(packageViewModel,"Unity & URLs", DrawUrlsGroup);
            DrawGroup(packageViewModel,"Keywords", DrawKeywordsGroup);
            DrawGroup(packageViewModel,"Author", DrawAuthorGroup);
            
            DrawServerVersions(packageViewModel);
        }
        
        private static void DrawGroup(PackageViewModel model, string label, Action<PackageViewModel> drawAction, 
            bool isOpened = false)
        {
            EditorGUILayout.BeginVertical("helpBox");

            model.FoldoutStates.TryAdd(label, isOpened);
            model.FoldoutStates[label] = EditorGUILayout.Foldout(model.FoldoutStates[label], label, 
                true);
            if (model.FoldoutStates[label])
            {
                EditorGUI.indentLevel++;
                drawAction.Invoke(model);
                EditorGUI.indentLevel--;
            }
            
            EditorGUILayout.EndVertical();

            GUILayout.Space(10);
        }

        private static void DrawBasicGroup(PackageViewModel model)
        {
            DrawField(model,"Package Name", ref model.InfoModel.name, "name", false);
            DrawField(model,"Version", ref model.InfoModel.version, "version", false);
            DrawField(model,"Display Name", ref model.InfoModel.displayName, "displayName", false);
            DrawField(model,"Description", ref model.InfoModel.description, "description", true);
        }

        private static void DrawUrlsGroup(PackageViewModel model)
        {
            DrawField(model,"Unity Version", ref model.InfoModel.unity, "unity");
            DrawField(model,"Unity Release", ref model.InfoModel.unityRelease, "unityRelease");
            DrawField(model,"Documentation URL", ref model.InfoModel.documentationUrl, "documentationUrl");
            DrawField(model,"Changelog URL", ref model.InfoModel.changelogUrl, "changelogUrl");
            DrawField(model,"Licenses URL", ref model.InfoModel.licensesUrl, "licensesUrl");
        }

        private static void DrawKeywordsGroup(PackageViewModel model)
        {
            model.InfoModel.keywords ??= Array.Empty<string>();

            for (var i = 0; i < model.InfoModel.keywords.Length; i++)
            {
                model.InfoModel.keywords[i] = EditorGUILayout.TextField($"Keyword {i + 1}", model.InfoModel.keywords[i]);
            }

            if (GUILayout.Button("Add Keyword"))
            {
                var list = new List<string>(model.InfoModel.keywords) { "" };
                model.InfoModel.keywords = list.ToArray();
            }

            if (model.InfoModel.keywords.Length > 0 && GUILayout.Button("Remove Last Keyword"))
            {
                var list = new List<string>(model.InfoModel.keywords);
                list.RemoveAt(list.Count - 1);
                model.InfoModel.keywords = list.ToArray();
            }
        }

        private static void DrawAuthorGroup(PackageViewModel model)
        {
            model.InfoModel.author ??= new PackageAuthor();

            DrawField(model,"Author Name", ref model.InfoModel.author.name, "author.name");
            DrawField(model,"Author Email", ref model.InfoModel.author.email, "author.email");
            DrawField(model,"Author URL", ref model.InfoModel.author.url, "author.url");
        }
        
        private static void DrawField(PackageViewModel model, string label, ref string value, string key, bool isEditable = true)
        {
            EditorGUILayout.BeginHorizontal();
            if (isEditable)
            {
                GUI.enabled = IsEditable(model, key);
                value = EditorGUILayout.TextField(label, value);
                GUI.enabled = true;

                if (GUILayout.Button(IsEditable(model, key) ? "Lock" : "Change", GUILayout.Width(60)))
                {
                    ToggleEditable(model, key);
                }
            }
            else
            {
                EditorGUILayout.LabelField(label, value);
            }
            EditorGUILayout.EndHorizontal();
        }
        
        private static bool IsEditable(PackageViewModel model, string key)
        {
            model.FieldsStates.TryAdd(key, false);
            return model.FieldsStates[key];
        }

        private static void ToggleEditable(PackageViewModel model, string key)
        {
            model.FieldsStates[key] = !IsEditable(model ,key);
        }
        
        private static void DrawServerVersions(PackageViewModel model)
        {
            EditorGUILayout.BeginVertical("helpBox");

            EditorGUILayout.LabelField("Server versions:", EditorStyles.wordWrappedLabel);

            foreach (var serverVersion in model.ServerVersions)
            {
                EditorGUILayout.LabelField(serverVersion.ToString(), EditorStyles.wordWrappedLabel);
            }
            EditorGUILayout.EndVertical();
            
            EditorGUILayout.Space(10);
        }
    }
}