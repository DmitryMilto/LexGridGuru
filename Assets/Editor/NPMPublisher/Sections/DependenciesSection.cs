using System;
using System.Collections.Generic;
using System.Linq;
using Editor.NPMPublisher.Models;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace Editor.NPMPublisher.Sections
{
    public abstract class DependenciesSection
    {
        private static bool _initialized;

        public static void Draw(PackageViewModel package, List<PackageViewModel> allPackages)
        {
            var info = package.InfoModel;
            var model = package.DependencyViewModel;
            
            if (!model.Initialized)
            {
                model.Dependencies ??= new List<Dependency>();

                if (info.dependencies is { Count: > 0 })
                {
                    model.Dependencies = info.dependencies.Select(d => new Dependency
                    {
                        Name = d.Key,
                        Version = d.Value
                    }).ToList();
                }
                
                model.List = new ReorderableList(model.Dependencies, typeof(Dependency), true, true, true, true)
                    {
                        drawHeaderCallback = rect => EditorGUI.LabelField(rect, "Dependencies"),
                        drawElementCallback = (rect, index, active, focused) =>
                        {
                            var element = model.Dependencies[index];
                            var half = rect.width / 2f;
                            rect.height = EditorGUIUtility.singleLineHeight;

                            var allNames = allPackages
                                .Select(p => p.InfoModel.name)
                                .Distinct()
                                .Where(name =>
                                    name != package.InfoModel.name &&
                                    !model.Dependencies
                                        .Where((_, i) => i != index)
                                        .Select(d => d.Name)
                                        .Contains(name))
                                .OrderBy(x => x)
                                .ToList();

                            allNames.Insert(0, "<Custom>");
                            var options = allNames.ToArray();

                            var selectedIndex = allNames.IndexOf(element.Name);
                            var isCustom = selectedIndex == -1;

                            if (isCustom)
                                selectedIndex = 0;

                            var popupIndex = EditorGUI.Popup(
                                new Rect(rect.x, rect.y, half - 5, EditorGUIUtility.singleLineHeight),
                                selectedIndex,
                                options
                            );

                            if (popupIndex == 0) // Custom package
                            {
                                if (!isCustom)
                                    element.Name = "";

                                element.Name = EditorGUI.TextField(
                                    new Rect(rect.x, rect.y + EditorGUIUtility.singleLineHeight + 2, half - 5, EditorGUIUtility.singleLineHeight),
                                    element.Name
                                );
                            }
                            else
                            {
                                element.Name = options[popupIndex];

                                var package = allPackages.FirstOrDefault(p => p.InfoModel.name == element.Name);
                                if (package is { ServerVersions: { Count: > 0 } })
                                {
                                    var versionStrings = package.ServerVersions.Select(v => v.ToString()).ToList();

                                    if (!versionStrings.Contains(element.Version))
                                    {
                                        element.Version = versionStrings.First();
                                    }
                                }
                            }

                            var versionRect = new Rect(rect.x + half + 5, rect.y, half - 5, EditorGUIUtility.singleLineHeight);
                            var matchedPackage = allPackages.FirstOrDefault(p => p.InfoModel.name == element.Name);

                            if (matchedPackage is { ServerVersions: { Count: > 0 } })
                            {
                                var versions = matchedPackage.ServerVersions
                                    .Select(v => v.ToString())
                                    .ToList();

                                var versionIndex = versions.IndexOf(element.Version);
                                if (versionIndex < 0) versionIndex = 0;

                                var selectedVersion = EditorGUI.Popup(versionRect, versionIndex, versions.ToArray());
                                element.Version = versions[selectedVersion];
                            }
                            else
                            {
                                element.Version = EditorGUI.TextField(versionRect, element.Version);
                            }
                        },
                        elementHeightCallback = index =>
                        {
                            var element = model.Dependencies[index];
                            var isCustom = allPackages.All(p => p.InfoModel.name != element.Name);
                            return isCustom
                                ? EditorGUIUtility.singleLineHeight * 2 + 4
                                : EditorGUIUtility.singleLineHeight + 4;
                        },
                        onAddCallback = _ =>
                        {
                            model.Dependencies.Add(new Dependency() { Name = "", Version = "" });
                        }
                    };

                model.Initialized = true;
            }

            model.List.DoLayoutList();
            
            EditorGUILayout.Space(10);
        }
    }
}