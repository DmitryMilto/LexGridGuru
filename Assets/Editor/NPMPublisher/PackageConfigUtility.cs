using System.IO;
using Editor.NPMPublisher.Models;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

namespace Editor.NPMPublisher
{
    public class PackageConfigUtility
    {
        [MenuItem("Assets/Create/Severex/NPM/Default Package Config (package.json)", false, 0)]
        public static void CreateConfig()
        {
            var path = GetSelectedPathOrFallback();
            
            var fullPath = Path.Combine(path, "package.json");
            var folderName = Path.GetFileName(path.TrimEnd(Path.DirectorySeparatorChar));

            if (File.Exists(fullPath))
            {
                EditorUtility.DisplayDialog("package.json уже существует", "В этой папке уже есть package.json", "OK");
                return;
            }

            var template = new PackageInfoModel()
            {
                name = $"com.severex.{folderName.ToLower()}",
                version = "1.0.0",
                displayName = folderName,
                description = "Short description of the package",
                keywords = new[] { "module" },
                author = new PackageAuthor()
                {
                    name = "Severex", 
                    email = "build@severex.io", 
                    url = "https://severex.io/"
                }
            };

            var json = JsonConvert.SerializeObject(template, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(fullPath, json);
            AssetDatabase.Refresh();
        }

        private static string GetSelectedPathOrFallback()
        {
            var path = "Assets";

            var obj = Selection.activeObject;
            if (obj != null)
            {
                string selectedPath = AssetDatabase.GetAssetPath(obj);
                if (Directory.Exists(selectedPath))
                    return selectedPath;
                if (File.Exists(selectedPath))
                    return Path.GetDirectoryName(selectedPath);
            }

            // если клик по пустоте — используем активную папку из Project
            if (!string.IsNullOrEmpty(AssetDatabase.GetAssetPath(Selection.activeInstanceID)))
            {
                string fallback = AssetDatabase.GetAssetPath(Selection.activeInstanceID);
                return Directory.Exists(fallback) ? fallback : Path.GetDirectoryName(fallback);
            }

            return path;
        }
    }
}