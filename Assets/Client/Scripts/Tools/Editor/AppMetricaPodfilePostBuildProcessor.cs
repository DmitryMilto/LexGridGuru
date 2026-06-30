#if UNITY_IOS
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

namespace Client.Tools.Editor
{
	internal static class AppMetricaPodfilePostBuildProcessor
	{
		[PostProcessBuild(48)] // after Podfile generation (40) and before pod install (50)
		private static void OnPostProcessBuild(BuildTarget target, string buildPath)
		{
			if (target != BuildTarget.iOS)
			{
				return;
			}

			var podfilePath = Path.Combine(buildPath, "Podfile");

			if (!File.Exists(podfilePath))
			{
				Debug.LogWarning($"[AppMetricaPodfilePostBuildProcessor]: Podfile not found at path: {podfilePath}");

				return;
			}

			var podfile = File.ReadAllText(podfilePath);

			var hasAppMetricaFix = podfile.Contains("AppMetricaLibraryAdapter") &&
								   podfile.Contains("BUILD_LIBRARY_FOR_DISTRIBUTION");

			if (hasAppMetricaFix)
			{
				return;
			}

			const string fixBlockStart = "# BEGIN AppMetrica iOS build fix";
			const string fixBlockEnd = "# END AppMetrica iOS build fix";

			var fixBlock =
				$"{fixBlockStart}\n" +
				"  problematic_targets = ['AppMetricaLibraryAdapter']\n" +
				"  installer.pods_project.targets.each do |target|\n" +
				"    if problematic_targets.include?(target.name)\n" +
				"      target.build_configurations.each do |config|\n" +
				"        config.build_settings['BUILD_LIBRARY_FOR_DISTRIBUTION'] = 'NO'\n" +
				"      end\n" +
				"    end\n" +
				"  end\n" +
				$"{fixBlockEnd}\n";

			var postInstallRegex = new Regex(@"post_install\s+do\s+\|installer\|");

			if (postInstallRegex.IsMatch(podfile))
			{
				podfile = postInstallRegex.Replace(
					podfile,
					$"post_install do |installer|\n{fixBlock}",
					1);
			}
			else
			{
				podfile += "\npost_install do |installer|\n" + fixBlock + "end\n";
			}

			File.WriteAllText(podfilePath, podfile);
			Debug.Log("[AppMetricaPodfilePostBuildProcessor]: Applied AppMetrica Podfile fix");
		}
	}
}
#endif
