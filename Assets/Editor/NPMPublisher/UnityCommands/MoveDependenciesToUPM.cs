#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class MoveDependenciesToUpm
{
    private const string ModulesRoot = "Assets/Modules";

    [Serializable]
    private class UnityPackageJson
    {
        public string name;
        public string version;
        // Extend if you need more fields from package.json
    }

    [MenuItem("Severex/Packages/Move Dependencies to UPM")]
    private static void MoveAllModulesToUpm()
    {
        try
        {
            if (!AssetDatabase.IsValidFolder(ModulesRoot))
            {
                EditorUtility.DisplayDialog(
                    "Move Dependencies to UPM",
                    $"Folder '{ModulesRoot}' was not found.",
                    "Ok");
                return;
            }

            // Collect candidate module directories (top-level only)
            var moduleDirs = Directory.GetDirectories(ModulesRoot, "*", SearchOption.TopDirectoryOnly);
            if (moduleDirs.Length == 0)
            {
                EditorUtility.DisplayDialog(
                    "Move Dependencies to UPM",
                    "No subfolders found in 'Assets/Modules'.",
                    "Ok");
                return;
            }

            var moved = new List<String>();
            var skipped = new List<String>();
            var failed = new List<String>();

            try
            {
                AssetDatabase.StartAssetEditing();

                for (int i = 0; i < moduleDirs.Length; i++)
                {
                    string dir = ToProjectRelativePath(moduleDirs[i]);
                    EditorUtility.DisplayProgressBar(
                        "Moving modules to UPM",
                        $"{Path.GetFileName(dir)} ({i + 1}/{moduleDirs.Length})",
                        (float)i / moduleDirs.Length);

                    string packageJsonPath = Path.Combine(dir, "package.json");
                    if (!File.Exists(packageJsonPath))
                    {
                        skipped.Add($"{dir} — missing package.json");
                        continue;
                    }

                    UnityPackageJson pkg;
                    try
                    {
                        var json = File.ReadAllText(packageJsonPath);
                        pkg = JsonUtility.FromJson<UnityPackageJson>(json);
                    }
                    catch (Exception e)
                    {
                        failed.Add($"{dir} — failed to read/parse package.json: {e.Message}");
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(pkg?.name))
                    {
                        failed.Add($"{dir} — package.json is missing 'name'");
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(pkg.version))
                    {
                        failed.Add($"{dir} — package.json is missing 'version'");
                        continue;
                    }

                    // Install dependency via UPM using full namespace
                    string id = $"{pkg.name}@{pkg.version}";
                    var addRequest = UnityEditor.PackageManager.Client.Add(id);

                    if (!WaitForRequest(addRequest, $"Installing {id}"))
                    {
                        var err = addRequest.Error != null ? addRequest.Error.message : "unknown error";
                        failed.Add($"{dir} — failed to install {id}: {err}");
                        continue;
                    }

                    // Successfully installed — remove local module directory
                    if (!AssetDatabase.DeleteAsset(dir))
                    {
                        failed.Add($"{dir} — installed ({id}), but failed to delete the folder");
                        continue;
                    }

                    moved.Add(id);
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
                AssetDatabase.Refresh();
                EditorUtility.ClearProgressBar();
            }

            // Final report
            var report = "Done.\n" +
						 $"- Moved:   {moved.Count}\n" +
						 $"- Skipped: {skipped.Count}\n" +
						 $"- Failed:  {failed.Count}\n\n";

            if (moved.Count > 0)
                report += "Moved:\n" + string.Join("\n", moved.Select(x => "  • " + x)) + "\n\n";
            if (skipped.Count > 0)
                report += "Skipped:\n" + string.Join("\n", skipped.Select(x => "  • " + x)) + "\n\n";
            if (failed.Count > 0)
                report += "Failed:\n" + string.Join("\n", failed.Select(x => "  • " + x)) + "\n\n";
			
			var isEmpty = Directory.GetFiles(ModulesRoot).Length == 0 &&
						  Directory.GetDirectories(ModulesRoot).Length == 0;

			if (isEmpty)
			{
				// use Unity API to remove it safely from project
				if (AssetDatabase.DeleteAsset(ModulesRoot))
				{
					Debug.Log($"Removed empty folder: {ModulesRoot}");
				}
				else
				{
					Debug.LogWarning($"Could not remove folder: {ModulesRoot}");
				}
			}

            EditorUtility.DisplayDialog("Move Dependencies to UPM", report.TrimEnd(), "Ok");
        }
        catch (Exception ex)
        {
            EditorUtility.ClearProgressBar();
            EditorUtility.DisplayDialog("Move Dependencies to UPM", "Critical error:\n" + ex, "Ok");
        }
    }

    /// <summary>
    /// Blocks until a UPM Request completes. Returns true on Success.
    /// Shows a simple progress bar while waiting.
    /// </summary>
    private static bool WaitForRequest(UnityEditor.PackageManager.Requests.Request request, string label)
    {
        // Simple wait loop; in Editor it's acceptable for one-shot migration tools.
        while (!request.IsCompleted)
        {
            EditorUtility.DisplayProgressBar("UPM", label, 0.75f);
            System.Threading.Thread.Sleep(50); // brief sleep to avoid freezing the Editor UI
        }

        EditorUtility.ClearProgressBar();
        return request.Status == UnityEditor.PackageManager.StatusCode.Success;
    }

    /// <summary>
    /// Converts an absolute filesystem path to a project-relative Unity path (e.g., "Assets/SomeFolder").
    /// </summary>
    private static string ToProjectRelativePath(string path)
    {
        path = path.Replace('\\', '/');
        var projectAssetsPath = Application.dataPath.Replace('\\', '/'); // ".../Project/Assets"
        var projectRoot = projectAssetsPath.Substring(0, projectAssetsPath.Length - "Assets".Length);

        if (path.StartsWith(projectRoot, StringComparison.OrdinalIgnoreCase))
            return path.Substring(projectRoot.Length);

        return path;
    }
}
#endif