using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Editor.NPMPublisher.Commands;
using Editor.NPMPublisher.Constants;
using Editor.NPMPublisher.Extensions;
using Editor.NPMPublisher.Models;
using Editor.NPMPublisher.Sections;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Editor.NPMPublisher.Windows
{
    public class PackagesPublisherWindow : EditorWindow
    {
        private readonly List<PackageViewModel> _modules = new();
        
        private Vector2 _scroll;
        
        private bool _isLoggedIn;
        private string _loginName;
        private int _selectedTab = 0;

        [MenuItem("Severex/NPM Publisher")]
        public static void ShowWindow()
        {
            GetWindow<PackagesPublisherWindow>("NPM Publisher");
        }

        private void OnGUI()
        {
            if (_isLoggedIn)
            {
                var outerBoxStyle = new GUIStyle(GUI.skin.box)
                {
                    margin = new RectOffset(4, 4, 4, 4),
                    padding = new RectOffset(4, 4, 4, 4)
                };
                var loginGuiStyle = new GUIStyle()
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontStyle = FontStyle.Bold,
                    normal =
                    {
                        textColor = Color.green
                    }
                };
                EditorGUILayout.BeginVertical(outerBoxStyle);

                EditorGUILayout.LabelField("Welcome back:", loginGuiStyle);

                GUILayout.Space(5);

                EditorGUILayout.LabelField(_loginName, loginGuiStyle);

                EditorGUILayout.EndVertical();

                if (GUILayout.Button("Load Modules"))
                {
                    LoadModules();
                }
                
                DrawModulesToolbar();
            }
            else
            {
                if(GUILayout.Button("Login"))
                {
                    CheckLogin().Forget();
                }
            }
        }

        private void DrawModulesToolbar()
        {
            if(_modules.Count == 0) return;
            
            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            var buttonWidth = 120f;
            var spacing = 5f;
            var windowWidth = position.width;
            var buttonsPerRow = Mathf.FloorToInt((windowWidth - spacing) / (buttonWidth + spacing));

            if (buttonsPerRow < 1) buttonsPerRow = 1;

            for (var i = 0; i < _modules.Count; i += buttonsPerRow)
            {
                EditorGUILayout.BeginHorizontal();
                for (var j = 0; j < buttonsPerRow; j++)
                {
                    var index = i + j;
                    if (index >= _modules.Count)
                        break;

                    var module = _modules[index];

                    var style = new GUIStyle(EditorStyles.toolbarButton);

                    if (index == _selectedTab)
                    {
                        style.normal.textColor = Color.white;
                    }

                    if (GUILayout.Button(module.InfoModel.displayName, style, GUILayout.Width(buttonWidth)))
                    {
                        _selectedTab = index;
                    }
                }
                EditorGUILayout.EndHorizontal();
            }

            GUILayout.Space(10);
            EditorGUILayout.HelpBox($"Info about module \"{_modules[_selectedTab].InfoModel.displayName}\"", MessageType.Info);

            PackageSection.OnGui(_modules[_selectedTab], PackPackage, PublishPackage, PackAndPublishPackage, _modules);

            EditorGUILayout.EndScrollView();
        }

        private void LoadModules()
        {
            _modules.Clear();

            if (!Directory.Exists(PublisherConstants.ModulesRootPath))
            {
                Debug.LogWarning($"Directory not found: {PublisherConstants.ModulesRootPath}");
                return;
            }

            foreach (var directoryPath in Directory.GetDirectories(PublisherConstants.ModulesRootPath))
            {
                var packageJsonPath = Path.Combine(directoryPath, PublisherConstants.PackageJsonFileName);
                if (File.Exists(packageJsonPath))
                {
                    try
                    {
                        var model = GetModelByPath(packageJsonPath, directoryPath);
                        _modules.Add(model);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError($"Failed to read {packageJsonPath}: {ex.Message}");
                    }
                }
            }

            foreach (var module in _modules)
            {
                module.LoadReverseDependencies(_modules);
            }
        }

        private PackageViewModel GetModelByPath(string path, string directoryPath)
        {
            var json = File.ReadAllText(path);
            var info = JsonConvert.DeserializeObject<PackageInfoModel>(json);
            var model = new PackageViewModel(info)
            {
                Path = directoryPath,
            };

            return model;
        }

        private void PackAndPublishPackage(PackageViewModel model)
        {
            PackAndPublishPackageAsync(model).Forget();
        }

        private async UniTask PackAndPublishPackageAsync(PackageViewModel model)
        {
            if (model.SelectedReverseDependencies.Values.Any(v => !v))
            {
                await PackPackageAsync(model, true);
                await PublishPackageAsync(model, true);
            }
            else
            {
                await PackPackageWithDependecies(model);
                await PublishPackageWithDependecies(model);
            }
            LoadModules();
        }

        private void PackPackage(PackageViewModel model)
        {
            if (model.SelectedReverseDependencies.Values.Any(v => !v))
            {
                PackPackageAsync(model, true).Forget();
            }
            else
            {
                PackPackageWithDependecies(model).Forget();
            }
        }

        private async UniTask PackPackageWithDependecies(PackageViewModel model)
        {
            try
            {
                await PackPackageAsync(model);

                foreach (var dep in model.SelectedReverseDependencies.ToList())
                {
                    if (!dep.Value) continue;

                    dep.Key.NewVersion.BumpPatch();

                    var dependency = dep.Key.DependencyViewModel.Dependencies
                        .FirstOrDefault(d => d.Name == model.InfoModel.name);

                    if (dependency != null)
                    {
                        dependency.Version = model.InfoModel.version;
                    }
                    else
                    {
                        dep.Key.DependencyViewModel.Dependencies.Add(new Dependency
                        {
                            Name = model.InfoModel.name,
                            Version = model.InfoModel.version
                        });
                    }
                    
                    var changelogPath = Path.Combine(dep.Key.Path, "CHANGELOG.md");
                    var changelogEntry = $"### Changed\n- Updated dependency: `{model.InfoModel.name}` → `{model.InfoModel.version}`\n";
                    if (File.Exists(changelogPath))
                    {
                        var existing = await File.ReadAllTextAsync(changelogPath);
                        await File.WriteAllTextAsync(changelogPath, changelogEntry + "\n" + existing);
                    }
                    else
                    {
                        await File.WriteAllTextAsync(changelogPath, $"# Changelog\n\n{changelogEntry}");
                    }
                    
                    await PackPackageAsync(dep.Key);
                }

                EditorUtility.DisplayDialog("Success", "Cascade packing completed.", "OK");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Packing] Pack with deps error: {ex}");
                throw;
            }
        }

        private async UniTask PackPackageAsync(PackageViewModel model, bool isSinglePack = false)
        {
            try
            {
                if (!model.ValidateNewVersion())
                {
                    EditorUtility.DisplayDialog("Version issue",
                        $"Version {model.NewVersion} already exists on server. Please choose another version.",
                        "Ok");
                    throw new VersionNotFoundException($"Version {model.NewVersion} already exists on server");
                }
                
                model.SaveDependencies();
                SavePackageInfo(model);

                EditorUtility.DisplayProgressBar("Pack package", $"Packing {model.InfoModel.name}. Version {model.InfoModel.version}", 0.5f);

                var outputPath = Path.Combine(Application.dataPath, "..", PublisherConstants.OutPackagesRootPath,
                    model.InfoModel.name, model.InfoModel.version);
                if (!Directory.Exists(outputPath))
                {
                    Directory.CreateDirectory(outputPath);
                }
                
                var command = new PackCommand(model.Path, outputPath);
                var message = await Terminal.ExecuteCommandAsync(command);
                await UniTask.SwitchToMainThread();
                
                EditorUtility.ClearProgressBar();
                if(isSinglePack)
                {
                    EditorUtility.DisplayDialog("Package packed",
                        $"Package {model.InfoModel.name}. Version {model.InfoModel.version} packed successfully \n" +
                        $"Message: {message}", "Ok");
                }
            }
            catch (Exception e)
            {
                await UniTask.SwitchToMainThread();
                EditorUtility.ClearProgressBar();
                EditorUtility.DisplayDialog("Error pack issue.", e.Message, "Ok");
                throw;
            }
        }

        private void SavePackageInfo(PackageViewModel model)
        {
            model.InfoModel.version = model.NewVersion.ToString();
            
            ChangelogSection.Save(model);

            var json = JsonConvert.SerializeObject(model.InfoModel, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                Formatting = Formatting.Indented
            });

            var packageJsonPath = Path.Combine(model.Path, PublisherConstants.PackageJsonFileName);
            try
            {
                File.WriteAllText(packageJsonPath, json);
            }
            catch (Exception e)
            {
                Debug.LogError($"[Saving] Failed to write {packageJsonPath}: {e.Message}");
                throw;
            }
        }

        private async UniTaskVoid CheckLogin()
        {
            try
            {
                EditorUtility.DisplayProgressBar("Login", "Checking login status...", 0.5f);
                var message = await Terminal.ExecuteCommandAsync(new WhoAmICommand());
                
                await UniTask.SwitchToMainThread();
                EditorUtility.ClearProgressBar();
                _loginName = message;
                _isLoggedIn = true;
            }
            catch (Exception e)
            {
                _isLoggedIn = false;
                await UniTask.SwitchToMainThread();
                
                EditorUtility.ClearProgressBar();
                EditorUtility.DisplayDialog("Login issue",
                    $"{e.Message} \n npm whoami --registry {PublisherConstants.ServerUrl}", "Ok");
            }
        }
        
        private void PublishPackage(PackageViewModel model)
        {
            if (model.SelectedReverseDependencies.Values.Any(v => !v))
            {
                PublishPackageAsync(model).Forget();
            }
            else
            {
                PublishPackageWithDependecies(model).Forget();
            }
        }
        
        private async UniTask PublishPackageWithDependecies(PackageViewModel model)
        {
            try
            {
                await PublishPackageAsync(model);

                var selected = model.SelectedReverseDependencies
                    .Where(pair => pair.Value)
                    .Select(pair => pair.Key)
                    .ToList();

                foreach (var dep in selected)
                {
                    await PublishPackageAsync(dep);
                }

                EditorUtility.DisplayDialog("Success", "Cascade publishing completed.", "OK");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Publishing] Publishing package with deps error: {ex}");
                throw;
            }
        }
        
        private async UniTask PublishPackageAsync(PackageViewModel model, bool isSinglePublish = false)
        {
            try
            {
                EditorUtility.DisplayProgressBar("Publish package", $"Publishing {model.InfoModel.name}. Version {model.InfoModel.version}", 0.5f);

                var path = Path.Combine(Application.dataPath, "..", PublisherConstants.OutPackagesRootPath,
                    model.InfoModel.name, model.InfoModel.version, model.InfoModel.name+"-"+model.InfoModel.version+".tgz");
                var message = await Terminal.ExecuteCommandAsync(new PublishCommand(path, model.InfoModel.version));
                await UniTask.SwitchToMainThread();
                
                EditorUtility.ClearProgressBar();
                if(isSinglePublish)
                {
                    EditorUtility.DisplayDialog("Package published",
                        $"Package {model.InfoModel.name}. Version {model.InfoModel.version} published successfully \n" +
                        $"Message: {message}", "Ok");
                }
            }
            catch (Exception e)
            {
                await UniTask.SwitchToMainThread();
                
                EditorUtility.ClearProgressBar();
                EditorUtility.DisplayDialog("Package publish issue.", e.Message, "Ok");
                throw;
            }
        }
    }
}

