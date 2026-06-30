#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using Client.Scripts.Data.Levels;
using Client.Scripts.React.Extensions;
using Client.Scripts.React.Models.PersistFiles;
using Client.Scripts.React.ServerResponses;
using Client.Scripts.Tools;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;
using ThemeData = Client.Protobuf.ThemeData;

namespace Client.Scripts.React.Editor
{
	public class ThemeMigrationValidatorWindow : EditorWindow
	{
		private const string DEFAULT_SERVER_JSON = "/Users/a.gladkov/Downloads/db/theme/themeC_Main_ES_OS.json";

		private static readonly string DEFAULT_SERVER_JSON_FOLDER =
			Path.GetDirectoryName(DEFAULT_SERVER_JSON) ?? string.Empty;

		private const string DEFAULT_REACT_PROJECT = "/Users/a.gladkov/master/Projects/crosticguru";
		private const string DEFAULT_REPORT_PATH = "Assets/migration_json_probe_report.txt";
		private const string DEFAULT_NODE_OUTPUT_PATH = "Assets/Client/REACT_THEMES_FOR_TEST/react_persist_dump.json";
		private const string DEFAULT_GROUP_KEY = "migration_validation";
		private const string DEFAULT_NODE_EXECUTABLE = "/opt/homebrew/bin/node";

		private const string PREF_SERVER_JSON = "ThemeMigrationValidator.ServerJsonPath";
		private const string PREF_SERVER_JSON_FOLDER = "ThemeMigrationValidator.ServerJsonFolderPath";
		private const string PREF_REACT_PROJECT = "ThemeMigrationValidator.ReactProjectPath";
		private const string PREF_REPORT_PATH = "ThemeMigrationValidator.ReportPath";
		private const string PREF_NODE_OUTPUT_PATH = "ThemeMigrationValidator.NodeOutputPath";
		private const string PREF_GROUP_KEY = "ThemeMigrationValidator.GroupKey";
		private const string PREF_USE_NODE = "ThemeMigrationValidator.UseNodeBuilder";
		private const string PREF_NODE_EXECUTABLE = "ThemeMigrationValidator.NodeExecutable";

		private string _serverJsonPath;
		private string _serverJsonFolderPath;
		private string _reactProjectPath;
		private string _reportPath;
		private string _nodeOutputPath;
		private string _groupKeyForMigration;
		private string _nodeExecutablePath;
		private bool _useNodeBuilder = true;
		private Vector2 _scroll;
		private Vector2 _resultScroll;
		private ValidationRunResult _lastRunResult;

		private GUIStyle _richStatusStyle;
		private GUIStyle _stageLineStyle;
		private GUIStyle _stageDetailsStyle;

		[MenuItem("Tools/React Migration/Theme Validator")]
		private static void ShowWindow()
		{
			var window = GetWindow<ThemeMigrationValidatorWindow>("Theme Validator");
			window.minSize = new Vector2(760f, 420f);
			window.Show();
		}

		private void OnEnable()
		{
			_serverJsonPath = EditorPrefs.GetString(PREF_SERVER_JSON, DEFAULT_SERVER_JSON);
			_serverJsonFolderPath = EditorPrefs.GetString(PREF_SERVER_JSON_FOLDER, DEFAULT_SERVER_JSON_FOLDER);
			_reactProjectPath = EditorPrefs.GetString(PREF_REACT_PROJECT, DEFAULT_REACT_PROJECT);
			_reportPath = EditorPrefs.GetString(PREF_REPORT_PATH, DEFAULT_REPORT_PATH);
			_nodeOutputPath = EditorPrefs.GetString(PREF_NODE_OUTPUT_PATH, DEFAULT_NODE_OUTPUT_PATH);
			_groupKeyForMigration = EditorPrefs.GetString(PREF_GROUP_KEY, DEFAULT_GROUP_KEY);
			_useNodeBuilder = EditorPrefs.GetBool(PREF_USE_NODE, true);
			_nodeExecutablePath = EditorPrefs.GetString(PREF_NODE_EXECUTABLE, DEFAULT_NODE_EXECUTABLE);
		}

		private void OnGUI()
		{
			_scroll = EditorGUILayout.BeginScrollView(_scroll);
			EditorGUILayout.Space(6f);

			EditorGUILayout.LabelField("React -> Unity Themes Migration Validator", EditorStyles.boldLabel);

			EditorGUILayout.HelpBox(
				"Инструмент строит persist-themes в JS-раннере, затем прогоняет их через C# миграционные модели/конвертеры и формирует подробный отчет по ошибкам JSON/типов.",
				MessageType.Info);

			_serverJsonPath = DrawPathField("Server themes JSON", _serverJsonPath, true, "Select server JSON file");

			_serverJsonFolderPath = DrawPathField("Server themes folder", _serverJsonFolderPath, false,
				"Select server JSON folder");

			_reactProjectPath = DrawPathField("React project root", _reactProjectPath, false,
				"Select react project folder");

			_reportPath = DrawPathField("Report output path", _reportPath, true, "Select report file path");

			_nodeOutputPath =
				DrawPathField("Node dump output path", _nodeOutputPath, true, "Select node dump file path");

			_nodeExecutablePath = DrawPathField("Node executable", _nodeExecutablePath, true, "Select node executable");

			EditorGUILayout.Space(6f);
			_groupKeyForMigration = EditorGUILayout.TextField("Group key for protobuf fill", _groupKeyForMigration);

			_useNodeBuilder =
				EditorGUILayout.ToggleLeft("Use Node persist-themes builder (recommended)", _useNodeBuilder);

			var singleFileReady = !string.IsNullOrWhiteSpace(_serverJsonPath) &&
								  File.Exists(NormalizePath(_serverJsonPath));

			var folderReady = !string.IsNullOrWhiteSpace(_serverJsonFolderPath) &&
							  Directory.Exists(NormalizePath(_serverJsonFolderPath));

			EditorGUILayout.Space(10f);
			EditorGUILayout.BeginHorizontal();

			using (new EditorGUI.DisabledScope(!singleFileReady))
			{
				if (GUILayout.Button("Run Validation", GUILayout.Height(34f)))
				{
					SavePrefs();
					RunValidation();
				}
			}

			using (new EditorGUI.DisabledScope(!folderReady))
			{
				if (GUILayout.Button("Run Folder Validation", GUILayout.Height(34f)))
				{
					SavePrefs();
					RunFolderValidation();
				}
			}

			EditorGUILayout.EndHorizontal();

			DrawLastRunSection();

			EditorGUILayout.EndScrollView();
		}

		private static string DrawPathField(string label, string value, bool allowFile, string panelTitle)
		{
			EditorGUILayout.BeginHorizontal();
			value = EditorGUILayout.TextField(label, value);

			if (GUILayout.Button("...", GUILayout.Width(34f)))
			{
				if (allowFile)
				{
					var startDir = GetSafeDirectory(value);
					var ext = Path.GetExtension(value);
					var selected = EditorUtility.OpenFilePanel(panelTitle, startDir, ext.Trim('.'));

					if (!string.IsNullOrWhiteSpace(selected))
					{
						value = selected;
					}
				}
				else
				{
					var selected = EditorUtility.OpenFolderPanel(panelTitle, GetSafeDirectory(value), string.Empty);

					if (!string.IsNullOrWhiteSpace(selected))
					{
						value = selected;
					}
				}
			}

			EditorGUILayout.EndHorizontal();

			return value;
		}

		private static string GetSafeDirectory(string path)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(path))
				{
					return Application.dataPath;
				}

				if (Directory.Exists(path))
				{
					return path;
				}

				var dir = Path.GetDirectoryName(path);

				return string.IsNullOrWhiteSpace(dir) ? Application.dataPath : dir;
			}
			catch
			{
				return Application.dataPath;
			}
		}

		private void SavePrefs()
		{
			EditorPrefs.SetString(PREF_SERVER_JSON, _serverJsonPath ?? string.Empty);
			EditorPrefs.SetString(PREF_SERVER_JSON_FOLDER, _serverJsonFolderPath ?? string.Empty);
			EditorPrefs.SetString(PREF_REACT_PROJECT, _reactProjectPath ?? string.Empty);
			EditorPrefs.SetString(PREF_REPORT_PATH, _reportPath ?? string.Empty);
			EditorPrefs.SetString(PREF_NODE_OUTPUT_PATH, _nodeOutputPath ?? string.Empty);
			EditorPrefs.SetString(PREF_GROUP_KEY, _groupKeyForMigration ?? DEFAULT_GROUP_KEY);
			EditorPrefs.SetBool(PREF_USE_NODE, _useNodeBuilder);
			EditorPrefs.SetString(PREF_NODE_EXECUTABLE, _nodeExecutablePath ?? DEFAULT_NODE_EXECUTABLE);
		}

		private void RunValidation()
		{
			try
			{
				var config = BuildValidatorConfig(_serverJsonPath, _reportPath, _nodeOutputPath);

				var report = ThemeMigrationValidatorRunner.Run(config);
				_lastRunResult = report;
				Repaint();

				EditorUtility.DisplayDialog("Theme Validator",
					$"Готово.\n\nStages: {report.StageTotal}\nPassed: {report.StagePassed}\nFailed: {report.StageFailed}\n\nReport: {report.ReportPath}",
					"OK");
			}
			catch (Exception ex)
			{
				_lastRunResult = BuildFatalResult("RunValidation Fatal", ex.Message, NormalizePath(_reportPath));
				Repaint();
				Debug.LogException(ex);
				EditorUtility.DisplayDialog("Theme Validator", $"Ошибка: {ex.Message}", "OK");
			}
		}

		private void RunFolderValidation()
		{
			var folderReportPath = NormalizePath(_reportPath);

			try
			{
				var folderPath = NormalizePath(_serverJsonFolderPath);

				if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
				{
					throw new DirectoryNotFoundException($"Folder not found: {folderPath}");
				}

				var files = Directory.GetFiles(folderPath, "*.json", SearchOption.TopDirectoryOnly)
									 .OrderBy(Path.GetFileName)
									 .ToList();

				if (files.Count == 0)
				{
					throw new FileNotFoundException($"No *.json files found in folder: {folderPath}");
				}

				var summaryReportPath = BuildFolderSummaryPath(folderReportPath);
				var summary = new StringBuilder(4096);
				summary.AppendLine("=== Folder Validation Summary ===");
				summary.AppendLine($"Run Local: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
				summary.AppendLine($"Folder: {folderPath}");
				summary.AppendLine($"Files: {files.Count}");
				summary.AppendLine();

				var aggregate = new ValidationRunResult
				{
					ReportPath = summaryReportPath,
					RunLocalTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
					StageTotal = files.Count,
					StagePassed = 0,
					StageFailed = 0,
				};

				for (var i = 0; i < files.Count; i++)
				{
					var filePath = files[i];
					var fileToken = Path.GetFileNameWithoutExtension(filePath);
					var fileReportPath = BuildIndexedSiblingPath(folderReportPath, fileToken, i + 1, ".txt");

					var nodeDumpPath =
						BuildIndexedSiblingPath(NormalizePath(_nodeOutputPath), fileToken, i + 1, ".json");

					try
					{
						var config = BuildValidatorConfig(filePath, fileReportPath, nodeDumpPath);
						var result = ThemeMigrationValidatorRunner.Run(config);
						var isResolved = result.StageFailed == 0;

						if (isResolved)
						{
							aggregate.StagePassed += 1;
						}
						else
						{
							aggregate.StageFailed += 1;
						}

						var details = isResolved
										  ? $"Report: {result.ReportPath}"
										  : BuildFolderFailureDetails(result);

						aggregate.StageLines.Add(new ValidationStageLine
						{
							Number = i + 1,
							IsResolved = isResolved,
							Stage = Path.GetFileName(filePath),
							Details = details,
						});

						summary.AppendLine(
							$"{i + 1}. {(isResolved ? "RESOLVE" : "NORESOLVE")} - {Path.GetFileName(filePath)}");

						summary.AppendLine($"   Report: {result.ReportPath}");

						if (!isResolved)
						{
							summary.AppendLine($"   Details: {details}");
						}
					}
					catch (Exception ex)
					{
						aggregate.StageFailed += 1;

						aggregate.StageLines.Add(new ValidationStageLine
						{
							Number = i + 1,
							IsResolved = false,
							Stage = Path.GetFileName(filePath),
							Details = ex.Message,
						});

						summary.AppendLine($"{i + 1}. NORESOLVE - {Path.GetFileName(filePath)}");
						summary.AppendLine($"   Details: {ex.Message}");
					}
				}

				summary.AppendLine();
				summary.AppendLine($"Resolve: {aggregate.StagePassed}/{aggregate.StageTotal}");
				summary.AppendLine($"NoResolve: {aggregate.StageFailed}");

				Directory.CreateDirectory(Path.GetDirectoryName(summaryReportPath) ?? Application.dataPath);
				File.WriteAllText(summaryReportPath, summary.ToString(), Encoding.UTF8);
				AssetDatabase.Refresh();

				_lastRunResult = aggregate;
				Repaint();

				EditorUtility.DisplayDialog("Theme Validator (Folder)",
					$"Готово.\n\nFiles: {aggregate.StageTotal}\nResolve: {aggregate.StagePassed}\nNoResolve: {aggregate.StageFailed}\n\nSummary: {summaryReportPath}",
					"OK");
			}
			catch (Exception ex)
			{
				_lastRunResult = BuildFatalResult("RunFolderValidation Fatal", ex.Message, folderReportPath);
				Repaint();
				Debug.LogException(ex);
				EditorUtility.DisplayDialog("Theme Validator (Folder)", $"Ошибка: {ex.Message}", "OK");
			}
			finally
			{
				EditorUtility.ClearProgressBar();
			}
		}

		private ValidatorConfig BuildValidatorConfig(string serverJsonPath, string reportPath,
													 string nodeOutputPath = null)
		{
			return new ValidatorConfig
			{
				ServerJsonPath = NormalizePath(serverJsonPath),
				ReactProjectPath = NormalizePath(_reactProjectPath),
				ReportPath = NormalizePath(reportPath),
				NodeOutputPath = NormalizePath(nodeOutputPath ?? _nodeOutputPath),
				NodeExecutablePath = NormalizeCommandOrPath(_nodeExecutablePath),
				GroupKeyForMigration = string.IsNullOrWhiteSpace(_groupKeyForMigration)
										   ? DEFAULT_GROUP_KEY
										   : _groupKeyForMigration.Trim(),
				UseNodeBuilder = _useNodeBuilder,
			};
		}

		private static ValidationRunResult BuildFatalResult(string stage, string message, string reportPath)
		{
			var result = new ValidationRunResult
			{
				ReportPath = reportPath,
				RunLocalTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
				StageTotal = 1,
				StagePassed = 0,
				StageFailed = 1,
			};

			result.StageLines.Add(new ValidationStageLine
			{
				Number = 1,
				IsResolved = false,
				Stage = stage,
				Details = message,
			});

			return result;
		}

		private static string BuildFolderFailureDetails(ValidationRunResult result)
		{
			var firstFail = result.StageLines.FirstOrDefault(x => !x.IsResolved);

			if (firstFail == null)
			{
				return $"Failed stages: {result.StageFailed}. Report: {result.ReportPath}";
			}

			var first = string.IsNullOrWhiteSpace(firstFail.Details)
							? firstFail.Stage
							: $"{firstFail.Stage} | {firstFail.Details}";

			return $"Failed stages: {result.StageFailed}. First: {first}. Report: {result.ReportPath}";
		}

		private static string BuildFolderSummaryPath(string baseReportPath)
		{
			var dir = Path.GetDirectoryName(baseReportPath);

			if (string.IsNullOrWhiteSpace(dir))
			{
				dir = Application.dataPath;
			}

			var baseName = Path.GetFileNameWithoutExtension(baseReportPath);

			if (string.IsNullOrWhiteSpace(baseName))
			{
				baseName = "migration_json_probe_report";
			}

			var ext = Path.GetExtension(baseReportPath);

			if (string.IsNullOrWhiteSpace(ext))
			{
				ext = ".txt";
			}

			return Path.Combine(dir, $"{baseName}_folder_summary{ext}");
		}

		private static string BuildIndexedSiblingPath(string basePath, string token, int index, string defaultExt)
		{
			var dir = Path.GetDirectoryName(basePath);

			if (string.IsNullOrWhiteSpace(dir))
			{
				dir = Application.dataPath;
			}

			var baseName = Path.GetFileNameWithoutExtension(basePath);

			if (string.IsNullOrWhiteSpace(baseName))
			{
				baseName = "output";
			}

			var ext = Path.GetExtension(basePath);

			if (string.IsNullOrWhiteSpace(ext))
			{
				ext = defaultExt;
			}

			var safeToken = SanitizeFileToken(token);

			return Path.Combine(dir, $"{baseName}_{index:000}_{safeToken}{ext}");
		}

		private static string SanitizeFileToken(string token)
		{
			if (string.IsNullOrWhiteSpace(token))
			{
				return "item";
			}

			var invalid = Path.GetInvalidFileNameChars();
			var chars = token.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray();
			var sanitized = new string(chars).Trim();

			return string.IsNullOrWhiteSpace(sanitized) ? "item" : sanitized;
		}

		private void DrawLastRunSection()
		{
			if (_lastRunResult == null)
			{
				return;
			}

			EnsureStyles();
			var failedLines = _lastRunResult.StageLines.Where(x => !x.IsResolved).OrderBy(x => x.Number).ToList();

			EditorGUILayout.Space(12f);
			EditorGUILayout.LabelField("Last Run", EditorStyles.boldLabel);

			EditorGUILayout.HelpBox(
				$"Time: {_lastRunResult.RunLocalTime}\nStages: {_lastRunResult.StageTotal} | Passed: {_lastRunResult.StagePassed} | Failed: {_lastRunResult.StageFailed}",
				_lastRunResult.StageFailed > 0 ? MessageType.Warning : MessageType.Info);

			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.LabelField("Report", GUILayout.Width(52f));

			EditorGUILayout.SelectableLabel(_lastRunResult.ReportPath ?? string.Empty,
				EditorStyles.textField,
				GUILayout.Height(EditorGUIUtility.singleLineHeight));

			if (GUILayout.Button("Ping", GUILayout.Width(54f)))
			{
				PingPath(_lastRunResult.ReportPath);
			}

			EditorGUILayout.EndHorizontal();

			EditorGUILayout.Space(6f);

			EditorGUILayout.LabelField($"Resolve: {_lastRunResult.StagePassed}/{_lastRunResult.StageTotal}",
				EditorStyles.boldLabel);

			EditorGUILayout.LabelField($"NoResolve: {failedLines.Count}", EditorStyles.miniLabel);

			var listHeight = Mathf.Clamp(position.height * 0.42f, 180f, 460f);
			_resultScroll = EditorGUILayout.BeginScrollView(_resultScroll, GUILayout.MinHeight(listHeight));

			if (failedLines.Count == 0)
			{
				EditorGUILayout.LabelField("No fails.", EditorStyles.miniLabel);
			}
			else
			{
				foreach (var line in failedLines)
				{
					DrawFailedStageLine(line);
				}
			}

			EditorGUILayout.EndScrollView();
		}

		private void EnsureStyles()
		{
			if (_richStatusStyle == null)
			{
				_richStatusStyle = new GUIStyle(EditorStyles.label)
				{
					richText = true,
					alignment = TextAnchor.UpperLeft,
					wordWrap = false,
					fontStyle = FontStyle.Bold,
				};
			}

			if (_stageLineStyle == null)
			{
				_stageLineStyle = new GUIStyle(EditorStyles.label)
				{
					wordWrap = true,
					alignment = TextAnchor.UpperLeft,
				};
			}

			if (_stageDetailsStyle == null)
			{
				_stageDetailsStyle = new GUIStyle(EditorStyles.miniLabel)
				{
					wordWrap = true,
					alignment = TextAnchor.UpperLeft,
					richText = false,
				};
			}
		}

		private void DrawFailedStageLine(ValidationStageLine line)
		{
			EditorGUILayout.BeginVertical("box");
			EditorGUILayout.BeginHorizontal();
			GUILayout.Label("<color=#C94A3A>NORESOLVE</color>", _richStatusStyle, GUILayout.Width(92f));
			GUILayout.Label($"{line.Number}. {line.Stage}", _stageLineStyle);
			EditorGUILayout.EndHorizontal();

			if (!string.IsNullOrWhiteSpace(line.Details))
			{
				var details = line.Details.Replace("\r", " ").Replace("\n", " ").Trim();
				EditorGUILayout.LabelField(details, _stageDetailsStyle);
			}

			EditorGUILayout.EndVertical();
		}

		private static void PingPath(string path)
		{
			if (string.IsNullOrWhiteSpace(path))
			{
				return;
			}

			var unityPath = path.Replace('\\', '/');
			var projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "..")).Replace('\\', '/');

			if (!unityPath.StartsWith(projectRoot, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}

			var relative = unityPath.Substring(projectRoot.Length).TrimStart('/');

			if (string.IsNullOrWhiteSpace(relative))
			{
				return;
			}

			var asset = AssetDatabase.LoadAssetAtPath<Object>(relative);

			if (asset != null)
			{
				EditorGUIUtility.PingObject(asset);
			}
		}

		private static string NormalizePath(string path)
		{
			if (string.IsNullOrWhiteSpace(path))
			{
				return string.Empty;
			}

			if (Path.IsPathRooted(path))
			{
				return Path.GetFullPath(path);
			}

			var projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));

			return Path.GetFullPath(Path.Combine(projectRoot, path));
		}

		private static string NormalizeCommandOrPath(string value)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return DEFAULT_NODE_EXECUTABLE;
			}

			if (Path.IsPathRooted(value))
			{
				return Path.GetFullPath(value);
			}

			if (value.Contains(Path.DirectorySeparatorChar.ToString()) ||
				value.Contains(Path.AltDirectorySeparatorChar.ToString()))
			{
				var projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));

				return Path.GetFullPath(Path.Combine(projectRoot, value));
			}

			return value.Trim();
		}
	}

	internal static class ThemeMigrationValidatorRunner
	{
		private const string NODE_SCRIPT_RELATIVE_PATH =
			"Assets/Client/Scripts/React/Editor/ThemePersistBuilder.node.js";

		public static ValidationRunResult Run(ValidatorConfig config)
		{
			ValidateInput(config);
			var accumulator = new ProbeAccumulator();
			var runUtc = DateTime.UtcNow;

			EditorUtility.DisplayProgressBar("Theme Validator", "Loading server JSON...", 0.05f);
			var root = JObject.Parse(File.ReadAllText(config.ServerJsonPath));
			var themesToken = root["themes"];

			if (!(themesToken is JObject themesObject))
			{
				throw new InvalidOperationException("Input JSON must contain object field 'themes'.");
			}

			var nodeDump = config.UseNodeBuilder
							   ? TryBuildPersistViaNode(config, accumulator)
							   : null;

			var nodesByKey = nodeDump?.ThemesByKey ?? new Dictionary<string, NodeThemePayload>();
			var themeEntries = themesObject.Properties().ToList();

			for (var i = 0; i < themeEntries.Count; i++)
			{
				var progress = 0.1f + (0.75f * (i + 1f) / Math.Max(1f, themeEntries.Count));

				EditorUtility.DisplayProgressBar("Theme Validator",
					$"Probing theme {i + 1}/{themeEntries.Count}: {themeEntries[i].Name}",
					progress);

				ProbeSingleTheme(themeEntries[i],
					i,
					config,
					nodesByKey.TryGetValue(themeEntries[i].Name, out var payload) ? payload : null,
					accumulator);
			}

			EditorUtility.DisplayProgressBar("Theme Validator", "Writing report...", 0.92f);
			var reportText = BuildReportText(config, runUtc, nodeDump, accumulator);
			Directory.CreateDirectory(Path.GetDirectoryName(config.ReportPath) ?? Application.dataPath);
			File.WriteAllText(config.ReportPath, reportText, Encoding.UTF8);
			AssetDatabase.Refresh();

			EditorUtility.ClearProgressBar();

			var result = new ValidationRunResult
			{
				ReportPath = config.ReportPath,
				RunLocalTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
				StageTotal = accumulator.StageTotal,
				StagePassed = accumulator.StagePassed,
				StageFailed = accumulator.StageFailed,
			};

			result.StageLines.AddRange(BuildStageLines(accumulator));

			return result;
		}

		private static void ValidateInput(ValidatorConfig config)
		{
			if (string.IsNullOrWhiteSpace(config.ServerJsonPath) || !File.Exists(config.ServerJsonPath))
			{
				throw new FileNotFoundException($"Server JSON not found: {config.ServerJsonPath}");
			}

			if (config.UseNodeBuilder)
			{
				var nodeScriptAbsolute = ToAbsoluteProjectPath(NODE_SCRIPT_RELATIVE_PATH);

				if (!File.Exists(nodeScriptAbsolute))
				{
					throw new FileNotFoundException($"Node builder script not found: {nodeScriptAbsolute}");
				}
			}
		}

		private static NodeDumpResult TryBuildPersistViaNode(ValidatorConfig config, ProbeAccumulator accumulator)
		{
			var stage = "ReactBuilder Build persist-themes via Node runner";

			try
			{
				var nodeScriptAbsolute = ToAbsoluteProjectPath(NODE_SCRIPT_RELATIVE_PATH);
				var nodeExecutable = ResolveNodeExecutable(config.NodeExecutablePath);
				var nodeOutputPath = config.NodeOutputPath;
				Directory.CreateDirectory(Path.GetDirectoryName(nodeOutputPath) ?? Application.dataPath);

				var args = new[]
				{
					QuoteArg(nodeScriptAbsolute),
					"--server-json", QuoteArg(config.ServerJsonPath),
					"--output", QuoteArg(nodeOutputPath),
				}.ToList();

				if (!string.IsNullOrWhiteSpace(config.ReactProjectPath))
				{
					args.Add("--react-root");
					args.Add(QuoteArg(config.ReactProjectPath));
				}

				var psi = new ProcessStartInfo
				{
					FileName = nodeExecutable,
					Arguments = string.Join(" ", args),
					CreateNoWindow = true,
					UseShellExecute = false,
					RedirectStandardOutput = true,
					RedirectStandardError = true,
				};

				using var process = Process.Start(psi);

				if (process == null)
				{
					throw new InvalidOperationException("Failed to start node process.");
				}

				var stdOut = process.StandardOutput.ReadToEnd();
				var stdErr = process.StandardError.ReadToEnd();
				process.WaitForExit();

				if (process.ExitCode != 0)
				{
					throw new InvalidOperationException(
						$"Node builder exited with code {process.ExitCode}. stderr:\n{stdErr}\nstdout:\n{stdOut}");
				}

				if (!File.Exists(nodeOutputPath))
				{
					throw new FileNotFoundException($"Node output not found after execution: {nodeOutputPath}");
				}

				var dumpJson = JObject.Parse(File.ReadAllText(nodeOutputPath));
				var result = ParseNodeDump(dumpJson, nodeOutputPath);
				accumulator.AddPass(stage);

				if (result.Warnings.Count > 0)
				{
					foreach (var warning in result.Warnings)
					{
						accumulator.AddPass($"ReactBuilder Warning: {warning}");
					}
				}

				return result;
			}
			catch (Exception ex)
			{
				if (ex is Win32Exception)
				{
					accumulator.AddFail(stage,
						new InvalidOperationException(
							$"Unable to start node process. Node executable not found. Current setting: '{config.NodeExecutablePath}'. " +
							$"Set absolute Node path in the validator window (field 'Node executable').",
							ex));
				}
				else
				{
					accumulator.AddFail(stage, ex);
				}

				return null;
			}
		}

		private static NodeDumpResult ParseNodeDump(JObject dumpJson, string outputPath)
		{
			var result = new NodeDumpResult
			{
				OutputPath = outputPath,
				UsedReactParseTheme = dumpJson["usedReactParseTheme"]?.Value<bool>() ?? false,
				UsedReactInitialThemesState = dumpJson["usedReactInitialThemesState"]?.Value<bool>() ?? false,
			};

			if (dumpJson["warnings"] is JArray warnings)
			{
				foreach (var warning in warnings.Values<string>())
				{
					if (!string.IsNullOrWhiteSpace(warning))
					{
						result.Warnings.Add(warning);
					}
				}
			}

			if (!(dumpJson["themes"] is JArray themes))
			{
				return result;
			}

			foreach (var item in themes.OfType<JObject>())
			{
				var key = item["themeKey"]?.Value<string>();

				if (string.IsNullOrWhiteSpace(key))
				{
					continue;
				}

				var payload = new NodeThemePayload
				{
					ThemeKey = key,
					ThemeIndex = item["themeIndex"]?.Value<int?>() ?? 0,
					NormalizedTheme = item["normalizedTheme"] as JObject,
					PersistThemes = item["persistThemes"] as JObject,
					Error = item["error"]?.Value<string>(),
					Warnings = item["warnings"] is JArray payloadWarnings
								   ? payloadWarnings.Values<string>().Where(x => !string.IsNullOrWhiteSpace(x)).ToList()
								   : new List<string>(),
				};

				result.ThemesByKey[key] = payload;
			}

			return result;
		}

		private static void ProbeSingleTheme(JProperty themeProperty,
											 int themeIndexFallback,
											 ValidatorConfig config,
											 NodeThemePayload nodePayload,
											 ProbeAccumulator accumulator)
		{
			var themeKey = themeProperty.Name;

			if (nodePayload != null)
			{
				if (!string.IsNullOrWhiteSpace(nodePayload.Error))
				{
					accumulator.AddFail($"ReactBuilder Theme[{themeKey}] Build persist-themes",
						new Exception(nodePayload.Error));
				}
				else
				{
					accumulator.AddPass($"ReactBuilder Theme[{themeKey}] Build persist-themes");
				}

				foreach (var warning in nodePayload.Warnings)
				{
					accumulator.AddPass($"ReactBuilder Theme[{themeKey}] Warning: {warning}");
				}
			}

			var normalizedTheme = nodePayload?.NormalizedTheme ??
								  NormalizeThemeShape((JObject)themeProperty.Value.DeepClone(), themeIndexFallback);

			accumulator.AddPass($"ServerTheme[{themeKey}] Normalize map/list structures");

			var persistPayload = nodePayload?.PersistThemes ?? BuildPersistThemesPayload(normalizedTheme);
			PersistThemes persistThemes;

			if (!TryStage(accumulator,
					$"PersistProbe Theme[{themeKey}] Build simulated persist-themes + deserialize",
					() =>
					{
						var payloadJson = persistPayload.ToString(Formatting.None);

						return JsonConvert.DeserializeObject<PersistThemes>(payloadJson);
					},
					out persistThemes))
			{
				return;
			}

			if (persistThemes == null)
			{
				accumulator.AddFail($"PersistProbe Theme[{themeKey}] Deserialize persist-themes result",
					new NullReferenceException("PersistThemes deserialization returned null"));

				return;
			}

			PersistMigrationSnapshot persistSnapshot = null;

			if (!TryStage(accumulator,
					$"PersistProbe Theme[{themeKey}] Extract fields used by Unity migration",
					() =>
					{
						persistSnapshot = BuildPersistMigrationSnapshot(persistThemes);

						return persistSnapshot;
					}) ||
				persistSnapshot == null)
			{
				return;
			}

			TryStage(accumulator,
				$"PersistProbe Theme[{themeKey}] Validate todayDate format (dd-MM)",
				() =>
				{
					if (string.IsNullOrWhiteSpace(persistSnapshot.TodayDate))
					{
						return true;
					}

					var parsed = persistSnapshot.TodayDate.ParseDayMonth();

					if (parsed.HasValue)
					{
						return true;
					}

					throw new InvalidDataException(
						$"todayDate has unsupported format: '{persistSnapshot.TodayDate}'. Expected 'dd-MM'.");
				});

			TryStage(accumulator,
				$"PersistProbe Theme[{themeKey}] Simulate active themes selection by ThemeIndex",
				() =>
				{
					var activeThemes = persistSnapshot.TodayThemes
													  .OrderBy(x => x.ThemeIndex)
													  .SkipWhile(x => x.ThemeIndex < persistSnapshot.ThemeIndex)
													  .ToList();

					return activeThemes.Count;
				});

			ServerResponseThemeData serverTheme = null;

			if (!TryStage(accumulator,
					$"MigrationProbe Theme[{themeKey}] Build server theme migration subset",
					() =>
					{
						serverTheme = BuildServerThemeDataFromMigrationSubset(normalizedTheme);

						return serverTheme;
					}) ||
				serverTheme == null)
			{
				return;
			}

			if (!TryStage(accumulator,
					$"MigrationProbe Theme[{themeKey}] Validate migration subset for Protobuf",
					() =>
					{
						ValidateServerResponseForProtobuf(serverTheme, themeKey);

						return true;
					}))
			{
				return;
			}

			TryStage(accumulator,
				$"MigrationProbe Theme[{themeKey}] Fill Protobuf ThemeData",
				() =>
				{
					var protoTheme = new ThemeData();
					protoTheme.FillFromJsonObject(serverTheme, config.GroupKeyForMigration);

					return protoTheme.Levels.Count;
				});
		}

		private static JObject NormalizeThemeShape(JObject rawTheme, int fallbackThemeIndex)
		{
			var clone = (JObject)rawTheme.DeepClone();

			var levelsToken = clone["levels"];

			if (levelsToken is JObject levelsObject)
			{
				var levels = levelsObject.Properties()
										 .Select(p => NormalizeLevelShape((JObject)p.Value.DeepClone()))
										 .OrderBy(p => p["prior"]?.Value<int?>() ?? int.MaxValue)
										 .ToList();

				clone["levels"] = new JArray(levels);
			}
			else if (levelsToken is JArray levelsArray)
			{
				var levels = levelsArray
							 .OfType<JObject>()
							 .Select(level => NormalizeLevelShape((JObject)level.DeepClone()))
							 .OrderBy(p => p["prior"]?.Value<int?>() ?? int.MaxValue)
							 .ToList();

				clone["levels"] = new JArray(levels);
			}

			var prior = clone["prior"]?.Value<int?>() ?? fallbackThemeIndex;
			clone["prior"] = prior;
			clone["themeIndex"] = clone["themeIndex"]?.Value<int?>() ?? prior;

			return clone;
		}

		private static JObject NormalizeLevelShape(JObject level)
		{
			if (level["words"] is JObject wordsObject)
			{
				level["words"] = new JArray(wordsObject.Properties().Select(p => p.Value.DeepClone()));
			}

			if (level["solutionOpenSymbols"] is JObject solutionOpenSymbolsObject)
			{
				level["solutionOpenSymbols"] =
					new JArray(solutionOpenSymbolsObject.Properties().Select(p => p.Value.DeepClone()));
			}

			return level;
		}

		private static JObject BuildPersistThemesPayload(JObject normalizedTheme)
		{
			var themeIndex = normalizedTheme["themeIndex"]?.Value<int?>() ??
							 normalizedTheme["prior"]?.Value<int?>() ?? 0;

			var currentTheme = (JObject)normalizedTheme.DeepClone();

			var todayTheme = (JObject)normalizedTheme.DeepClone();
			todayTheme["type"] = todayTheme["type"]?.Value<string>() ?? "gold";
			todayTheme["themeIndex"] = themeIndex;

			var state = new Dictionary<string, object>
			{
				["theme"] = currentTheme,
				["themeIndex"] = themeIndex,
				["expectedIndex"] = themeIndex + 1,
				["loopedIndex"] = -1,
				["nextTheme"] = null,
				["todayThemes"] = new JArray(todayTheme),
				["todayCompletedThemesCount"] = 0,
				["activeTodayThemeIndex"] = 0,
				["isThemesLoading"] = false,
				["modeLevels"] = 0,
				["modeWords"] = 0,
				["isNewGame"] = true,
				["themesMapping"] = new JArray(),
				["todayDate"] = DateTime.Now.ToString("dd-MM"),
			};

			var payload = new JObject();

			foreach (var kvp in state)
			{
				var serialized = JsonConvert.SerializeObject(kvp.Value);
				payload[kvp.Key] = serialized == null ? "null" : JToken.FromObject(serialized);
			}

			return payload;
		}

		private static bool TryStage<T>(ProbeAccumulator accumulator, string stage, Func<T> action)
		{
			try
			{
				action();
				accumulator.AddPass(stage);

				return true;
			}
			catch (Exception ex)
			{
				accumulator.AddFail(stage, ex);

				return false;
			}
		}

		private static bool TryStage<T>(ProbeAccumulator accumulator, string stage, Func<T> action, out T result)
		{
			try
			{
				result = action();
				accumulator.AddPass(stage);

				return true;
			}
			catch (Exception ex)
			{
				result = default;
				accumulator.AddFail(stage, ex);

				return false;
			}
		}

		private static string BuildReportText(ValidatorConfig config,
											  DateTime runUtc,
											  NodeDumpResult nodeDump,
											  ProbeAccumulator accumulator)
		{
			var sb = new StringBuilder(16384);
			sb.AppendLine("=== Migration JSON Probe Report ===");
			sb.AppendLine($"Run UTC: {runUtc:yyyy-MM-dd HH:mm:ss}");
			sb.AppendLine($"Input: {config.ServerJsonPath}");
			sb.AppendLine($"React project: {config.ReactProjectPath}");
			sb.AppendLine($"Node builder enabled: {config.UseNodeBuilder}");

			if (nodeDump != null)
			{
				sb.AppendLine($"Node dump: {nodeDump.OutputPath}");
				sb.AppendLine($"Node used React parseTheme: {nodeDump.UsedReactParseTheme}");
				sb.AppendLine($"Node used React themes initialState: {nodeDump.UsedReactInitialThemesState}");
			}

			sb.AppendLine($"Stages Total: {accumulator.StageTotal}");
			sb.AppendLine($"Stages Passed: {accumulator.StagePassed}");
			sb.AppendLine($"Stages Failed: {accumulator.StageFailed}");
			sb.AppendLine();

			sb.AppendLine("== Failed stages ==");

			if (accumulator.Failed.Count == 0)
			{
				sb.AppendLine("None");
			}
			else
			{
				for (var i = 0; i < accumulator.Failed.Count; i++)
				{
					var fail = accumulator.Failed[i];
					sb.AppendLine($"{i + 1}. Stage: {fail.Stage}");
					sb.AppendLine($"   Type: {fail.ExceptionType}");

					if (!string.IsNullOrWhiteSpace(fail.JsonPath))
					{
						sb.AppendLine($"   JSON Path: {fail.JsonPath}");
					}

					if (fail.Line.HasValue || fail.Position.HasValue)
					{
						sb.AppendLine($"   Line/Pos: {fail.Line ?? 0}/{fail.Position ?? 0}");
					}

					sb.AppendLine($"   Message: {fail.Message}");
				}
			}

			sb.AppendLine();
			sb.AppendLine("== Passed stages ==");

			foreach (var passed in accumulator.Passed)
			{
				sb.AppendLine(passed);
			}

			return sb.ToString();
		}

		private static List<ValidationStageLine> BuildStageLines(ProbeAccumulator accumulator)
		{
			var lines = new List<ValidationStageLine>(accumulator.Stages.Count);

			foreach (var stage in accumulator.Stages.OrderBy(x => x.Number))
			{
				lines.Add(new ValidationStageLine
				{
					Number = stage.Number,
					IsResolved = stage.IsResolved,
					Stage = stage.Stage,
					Details = stage.IsResolved ? string.Empty : BuildStageFailureLine(stage.Failure),
				});
			}

			return lines;
		}

		private static string BuildStageFailureLine(ProbeFailure failure)
		{
			if (failure == null)
			{
				return string.Empty;
			}

			var parts = new List<string>();

			if (!string.IsNullOrWhiteSpace(failure.ExceptionType))
			{
				parts.Add(failure.ExceptionType);
			}

			if (!string.IsNullOrWhiteSpace(failure.JsonPath))
			{
				parts.Add($"path={failure.JsonPath}");
			}

			if (failure.Line.HasValue || failure.Position.HasValue)
			{
				parts.Add($"line/pos={failure.Line ?? 0}/{failure.Position ?? 0}");
			}

			if (!string.IsNullOrWhiteSpace(failure.Message))
			{
				parts.Add(failure.Message);
			}

			return string.Join(" | ", parts);
		}

		private static string QuoteArg(string value)
		{
			if (value == null)
			{
				return "\"\"";
			}

			return "\"" + value.Replace("\"", "\\\"") + "\"";
		}

		private static string ToAbsoluteProjectPath(string relativePath)
		{
			var projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));

			return Path.GetFullPath(Path.Combine(projectRoot, relativePath));
		}

		private static string ResolveNodeExecutable(string configuredNodeExecutable)
		{
			if (!string.IsNullOrWhiteSpace(configuredNodeExecutable))
			{
				var trimmed = configuredNodeExecutable.Trim();

				if (File.Exists(trimmed))
				{
					return trimmed;
				}

				// If user typed command-like value ("node"), continue to PATH/candidates lookup.
				if (!trimmed.Contains(Path.DirectorySeparatorChar.ToString()) &&
					!trimmed.Contains(Path.AltDirectorySeparatorChar.ToString()))
				{
					configuredNodeExecutable = string.Empty;
				}
			}

			var candidates = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			var pathVar = Environment.GetEnvironmentVariable("PATH");

			if (!string.IsNullOrWhiteSpace(pathVar))
			{
				var dirs = pathVar.Split(Path.PathSeparator);

				foreach (var dir in dirs)
				{
					if (string.IsNullOrWhiteSpace(dir)) continue;
					candidates.Add(Path.Combine(dir, "node"));
					candidates.Add(Path.Combine(dir, "node.exe"));
				}
			}

			candidates.Add("/opt/homebrew/bin/node");
			candidates.Add("/usr/local/bin/node");
			candidates.Add("/usr/bin/node");
			candidates.Add("/bin/node");

			foreach (var candidate in candidates)
			{
				if (File.Exists(candidate))
				{
					return candidate;
				}
			}

			return "node";
		}

		private static PersistMigrationSnapshot BuildPersistMigrationSnapshot(PersistThemes persistThemes)
		{
			if (persistThemes == null)
			{
				throw new InvalidDataException("PersistThemes is null.");
			}

			return new PersistMigrationSnapshot
			{
				ThemeIndex = persistThemes.ThemeIndex,
				ExpectedIndex = persistThemes.ExpectedIndex,
				LoopedIndex = persistThemes.LoopedIndex,
				ModeLevels = persistThemes.ModeLevels,
				ModeWords = persistThemes.ModeWords,
				TodayCompletedThemesCount = persistThemes.TodayCompletedThemesCount,
				TodayDate = persistThemes.TodayDate,
				TodayThemes = ParsePersistTodayThemesMinimal(persistThemes.TodayThemesRaw),
			};
		}

		private static List<PersistTodayThemeRef> ParsePersistTodayThemesMinimal(string todayThemesRaw)
		{
			if (string.IsNullOrWhiteSpace(todayThemesRaw) || todayThemesRaw == "null")
			{
				return new List<PersistTodayThemeRef>();
			}

			JArray array;

			try
			{
				array = JArray.Parse(todayThemesRaw);
			}
			catch (Exception ex)
			{
				throw new InvalidDataException($"todayThemes cannot be parsed as JSON array: {ex.Message}", ex);
			}

			var result = new List<PersistTodayThemeRef>(array.Count);

			for (var i = 0; i < array.Count; i++)
			{
				if (!(array[i] is JObject item))
				{
					throw new InvalidDataException($"todayThemes[{i}] is not an object.");
				}

				var themeIndexToken = item["themeIndex"] ?? item["prior"];
				var themeIndex = ReadIntToken(themeIndexToken, $"todayThemes[{i}].themeIndex", 0, true);
				var key = ReadLongToken(item["key"], $"todayThemes[{i}].key", 0, false);
				var name = ReadStringToken(item["name"]);

				result.Add(new PersistTodayThemeRef
				{
					ThemeIndex = themeIndex,
					Key = key,
					Name = name,
				});
			}

			return result;
		}

		private static ServerResponseThemeData BuildServerThemeDataFromMigrationSubset(JObject normalizedTheme)
		{
			if (normalizedTheme == null)
			{
				throw new InvalidDataException("Normalized theme is null.");
			}

			if (!(normalizedTheme["levels"] is JArray levelsArray))
			{
				throw new InvalidDataException("Theme.levels is missing or not an array.");
			}

			var levels = new List<ReactThemeLevel>(levelsArray.Count);

			for (var levelIndex = 0; levelIndex < levelsArray.Count; levelIndex++)
			{
				if (!(levelsArray[levelIndex] is JObject levelObj))
				{
					throw new InvalidDataException($"levels[{levelIndex}] is not an object.");
				}

				if (!(levelObj["words"] is JArray wordsArray))
				{
					throw new InvalidDataException($"levels[{levelIndex}].words is missing or not an array.");
				}

				var words = new List<ReactThemeWord>(wordsArray.Count);

				for (var wordIndex = 0; wordIndex < wordsArray.Count; wordIndex++)
				{
					if (!(wordsArray[wordIndex] is JObject wordObj))
					{
						throw new InvalidDataException($"levels[{levelIndex}].words[{wordIndex}] is not an object.");
					}

					words.Add(new ReactThemeWord
					{
						Question = ReadStringToken(wordObj["question"] ?? wordObj["Question"]),
						Word = ReadStringToken(wordObj["word"] ?? wordObj["Word"]),
						OpenSymbols = ParseStringListLoose(wordObj["openSymbols"] ?? wordObj["OpenSymbols"],
							$"levels[{levelIndex}].words[{wordIndex}].openSymbols"),
					});
				}

				levels.Add(new ReactThemeLevel
				{
					Key = ReadLongToken(levelObj["key"], $"levels[{levelIndex}].key", 0, false),
					Prior = ReadIntToken(levelObj["prior"], $"levels[{levelIndex}].prior", levelIndex, false),
					Phrase = ReadStringToken(levelObj["phrase"]),
					Solution = ReadStringToken(levelObj["solution"]),
					Words = words,
					SolutionOpenSymbols = ParseStringListLoose(levelObj["solutionOpenSymbols"],
						$"levels[{levelIndex}].solutionOpenSymbols"),
					LastUpdate = ReadLongToken(levelObj["lastupdate"], $"levels[{levelIndex}].lastupdate", 0, false),
					HasFactImg = ReadBoolToken(levelObj["hasFact_img"], $"levels[{levelIndex}].hasFact_img", false),
					HasFactTabImg = ReadBoolToken(levelObj["hasFact_tab_img"], $"levels[{levelIndex}].hasFact_tab_img",
						false),
				});
			}

			var name = ReadStringToken(normalizedTheme["name"]) ?? string.Empty;
			var hasLargeIcon = !string.IsNullOrWhiteSpace(ReadStringToken(normalizedTheme["large_icon"]));

			return new ServerResponseThemeData
			{
				Key = ReadLongToken(normalizedTheme["key"], "theme.key", 0, false),
				Name = name,
				Prior = ReadIntToken(normalizedTheme["prior"] ?? normalizedTheme["themeIndex"],
					"theme.prior",
					0,
					false),
				Levels = levels,
				LastUpdate = ReadLongToken(normalizedTheme["lastupdate"], "theme.lastupdate", 0, false),
				HasLargeIcon = hasLargeIcon,
				IsLooped = false,
			};
		}

		private static List<string> ParseStringListLoose(JToken token, string path)
		{
			if (token == null || token.Type == JTokenType.Null || token.Type == JTokenType.Undefined)
			{
				return null;
			}

			if (token.Type == JTokenType.String)
			{
				var mask = token.Value<string>() ?? string.Empty;

				return mask.Select(ch => ch.ToString()).ToList();
			}

			if (!(token is JArray array))
			{
				throw new InvalidDataException($"{path} is neither array nor string.");
			}

			var list = new List<string>(array.Count);

			for (var i = 0; i < array.Count; i++)
			{
				var item = array[i];

				if (item == null || item.Type == JTokenType.Null || item.Type == JTokenType.Undefined)
				{
					list.Add(null);

					continue;
				}

				if (item.Type == JTokenType.Array || item.Type == JTokenType.Object)
				{
					throw new InvalidDataException($"{path}[{i}] has unsupported JSON type: {item.Type}");
				}

				list.Add(item.Value<string>());
			}

			return list;
		}

		private static int ReadIntToken(JToken token, string path, int defaultValue, bool required)
		{
			if (token == null || token.Type == JTokenType.Null || token.Type == JTokenType.Undefined)
			{
				if (required)
				{
					throw new InvalidDataException($"{path} is required but missing.");
				}

				return defaultValue;
			}

			if (token.Type == JTokenType.Integer)
			{
				return token.Value<int>();
			}

			if (token.Type == JTokenType.Float)
			{
				return Convert.ToInt32(token.Value<double>());
			}

			if (token.Type == JTokenType.String && int.TryParse(token.Value<string>(), out var parsed))
			{
				return parsed;
			}

			throw new InvalidDataException($"{path} cannot be converted to int. Value='{token}'.");
		}

		private static long ReadLongToken(JToken token, string path, long defaultValue, bool required)
		{
			if (token == null || token.Type == JTokenType.Null || token.Type == JTokenType.Undefined)
			{
				if (required)
				{
					throw new InvalidDataException($"{path} is required but missing.");
				}

				return defaultValue;
			}

			if (token.Type == JTokenType.Integer)
			{
				return token.Value<long>();
			}

			if (token.Type == JTokenType.Float)
			{
				return Convert.ToInt64(token.Value<double>());
			}

			if (token.Type == JTokenType.String && long.TryParse(token.Value<string>(), out var parsed))
			{
				return parsed;
			}

			throw new InvalidDataException($"{path} cannot be converted to long. Value='{token}'.");
		}

		private static bool ReadBoolToken(JToken token, string path, bool defaultValue)
		{
			if (token == null || token.Type == JTokenType.Null || token.Type == JTokenType.Undefined)
			{
				return defaultValue;
			}

			if (token.Type == JTokenType.Boolean)
			{
				return token.Value<bool>();
			}

			if (token.Type == JTokenType.Integer)
			{
				return token.Value<int>() != 0;
			}

			if (token.Type == JTokenType.String)
			{
				var value = token.Value<string>();

				if (bool.TryParse(value, out var parsedBool))
				{
					return parsedBool;
				}

				if (int.TryParse(value, out var parsedInt))
				{
					return parsedInt != 0;
				}
			}

			throw new InvalidDataException($"{path} cannot be converted to bool. Value='{token}'.");
		}

		private static string ReadStringToken(JToken token)
		{
			if (token == null || token.Type == JTokenType.Null || token.Type == JTokenType.Undefined)
			{
				return null;
			}

			if (token.Type == JTokenType.Object || token.Type == JTokenType.Array)
			{
				return token.ToString(Formatting.None);
			}

			return token.Value<string>();
		}

		private static void ValidateServerResponseForProtobuf(ServerResponseThemeData serverTheme, string themeKey)
		{
			var problems = new List<string>();

			if (serverTheme == null)
			{
				throw new InvalidDataException($"Theme[{themeKey}] serverTheme is null.");
			}

			if (serverTheme.Name == null) problems.Add("theme.name is null");

			if (serverTheme.Levels == null || serverTheme.Levels.Count == 0)
				problems.Add("theme.levels is null or empty");

			if (serverTheme.Levels != null)
			{
				for (var levelIndex = 0; levelIndex < serverTheme.Levels.Count; levelIndex++)
				{
					var level = serverTheme.Levels[levelIndex];

					if (level == null)
					{
						problems.Add($"levels[{levelIndex}] is null");

						continue;
					}

					if (level.Phrase == null) problems.Add($"levels[{levelIndex}].phrase is null");
					if (level.Solution == null) problems.Add($"levels[{levelIndex}].solution is null");

					if (level.Words == null || level.Words.Count == 0)
						problems.Add($"levels[{levelIndex}].words is null or empty");

					if (level.Words == null) continue;

					for (var wordIndex = 0; wordIndex < level.Words.Count; wordIndex++)
					{
						var word = level.Words[wordIndex];

						if (word == null)
						{
							problems.Add($"levels[{levelIndex}].words[{wordIndex}] is null");

							continue;
						}

						if (word.Question == null)
							problems.Add($"levels[{levelIndex}].words[{wordIndex}].question is null");

						if (word.Word == null)
							problems.Add($"levels[{levelIndex}].words[{wordIndex}].word is null");

						if (word.OpenSymbols != null && word.OpenSymbols.Any(s => s == null))
							problems.Add($"levels[{levelIndex}].words[{wordIndex}].openSymbols contains null");
					}
				}
			}

			if (problems.Count == 0) return;

			var preview = string.Join("; ", problems.Take(20));
			var suffix = problems.Count > 20 ? $"; ... +{problems.Count - 20} more" : string.Empty;

			throw new InvalidDataException(
				$"Theme[{themeKey}] contains null strings not accepted by protobuf: {preview}{suffix}");
		}
	}

	internal sealed class ValidatorConfig
	{
		public string ServerJsonPath { get; set; }
		public string ReactProjectPath { get; set; }
		public string ReportPath { get; set; }
		public string NodeOutputPath { get; set; }
		public string NodeExecutablePath { get; set; }
		public string GroupKeyForMigration { get; set; }
		public bool UseNodeBuilder { get; set; }
	}

	internal sealed class ValidationRunResult
	{
		public string ReportPath { get; set; }
		public string RunLocalTime { get; set; }
		public int StageTotal { get; set; }
		public int StagePassed { get; set; }
		public int StageFailed { get; set; }
		public List<ValidationStageLine> StageLines { get; } = new List<ValidationStageLine>();
	}

	internal sealed class ValidationStageLine
	{
		public int Number { get; set; }
		public bool IsResolved { get; set; }
		public string Stage { get; set; }
		public string Details { get; set; }
	}

	internal sealed class NodeDumpResult
	{
		public string OutputPath { get; set; }
		public bool UsedReactParseTheme { get; set; }
		public bool UsedReactInitialThemesState { get; set; }
		public Dictionary<string, NodeThemePayload> ThemesByKey { get; } = new Dictionary<string, NodeThemePayload>();
		public List<string> Warnings { get; } = new List<string>();
	}

	internal sealed class NodeThemePayload
	{
		public string ThemeKey { get; set; }
		public int ThemeIndex { get; set; }
		public JObject NormalizedTheme { get; set; }
		public JObject PersistThemes { get; set; }
		public string Error { get; set; }
		public List<string> Warnings { get; set; }
	}

	internal sealed class PersistMigrationSnapshot
	{
		public int ThemeIndex { get; set; }
		public int ExpectedIndex { get; set; }
		public int LoopedIndex { get; set; }
		public int ModeLevels { get; set; }
		public int ModeWords { get; set; }
		public int TodayCompletedThemesCount { get; set; }
		public string TodayDate { get; set; }
		public List<PersistTodayThemeRef> TodayThemes { get; set; } = new List<PersistTodayThemeRef>();
	}

	internal sealed class PersistTodayThemeRef
	{
		public int ThemeIndex { get; set; }
		public long Key { get; set; }
		public string Name { get; set; }
	}

	internal sealed class ProbeAccumulator
	{
		private int _stageCounter;

		public int StageTotal => _stageCounter;
		public int StagePassed => Passed.Count;
		public int StageFailed => Failed.Count;

		public List<string> Passed { get; } = new List<string>();
		public List<ProbeFailure> Failed { get; } = new List<ProbeFailure>();
		public List<ProbeStageResult> Stages { get; } = new List<ProbeStageResult>();

		public void AddPass(string stage)
		{
			_stageCounter += 1;
			Passed.Add($"{_stageCounter}. {stage}");

			Stages.Add(new ProbeStageResult
			{
				Number = _stageCounter,
				IsResolved = true,
				Stage = stage,
				Failure = null,
			});
		}

		public void AddFail(string stage, Exception ex)
		{
			_stageCounter += 1;
			var (type, message, path, line, position) = ParseException(ex);

			var failure = new ProbeFailure
			{
				Stage = stage,
				ExceptionType = type,
				Message = message,
				JsonPath = path,
				Line = line,
				Position = position,
			};

			Failed.Add(failure);

			Stages.Add(new ProbeStageResult
			{
				Number = _stageCounter,
				IsResolved = false,
				Stage = stage,
				Failure = failure,
			});
		}

		private static (string type, string message, string path, int? line, int? position) ParseException(Exception ex)
		{
			if (ex is JsonReaderException reader)
			{
				return (
						   reader.GetType().Name,
						   reader.Message,
						   reader.Path,
						   reader.LineNumber > 0 ? reader.LineNumber : null,
						   reader.LinePosition > 0 ? reader.LinePosition : null);
			}

			if (ex is JsonSerializationException serialization)
			{
				return (
						   serialization.GetType().Name,
						   serialization.Message,
						   serialization.Path,
						   serialization.LineNumber > 0 ? serialization.LineNumber : null,
						   serialization.LinePosition > 0 ? serialization.LinePosition : null);
			}

			var inner = ex.InnerException;

			if (inner is JsonReaderException innerReader)
			{
				return (
						   ex.GetType().Name,
						   ex.Message,
						   innerReader.Path,
						   innerReader.LineNumber > 0 ? innerReader.LineNumber : null,
						   innerReader.LinePosition > 0 ? innerReader.LinePosition : null);
			}

			return (ex.GetType().Name, ex.Message, null, null, null);
		}
	}

	internal sealed class ProbeFailure
	{
		public string Stage { get; set; }
		public string ExceptionType { get; set; }
		public string Message { get; set; }
		public string JsonPath { get; set; }
		public int? Line { get; set; }
		public int? Position { get; set; }
	}

	internal sealed class ProbeStageResult
	{
		public int Number { get; set; }
		public bool IsResolved { get; set; }
		public string Stage { get; set; }
		public ProbeFailure Failure { get; set; }
	}
}

#endif
