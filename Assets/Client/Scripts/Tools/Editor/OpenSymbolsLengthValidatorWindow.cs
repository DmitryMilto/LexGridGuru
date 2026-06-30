#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

namespace Client.Scripts.Tools.Editor
{
	public class OpenSymbolsLengthValidatorWindow : EditorWindow
	{
		private const string DEFAULT_SOURCE_FOLDER = "/Users/a.gladkov/Downloads/db/theme";
		private const string DEFAULT_REPORT_PATH = "Assets/open_symbols_length_report.txt";
		private const string DEFAULT_EXCEL_CSV_PATH = "Assets/open_symbols_length_report.csv";

		private const string PREF_SOURCE_FOLDER = "OpenSymbolsLengthValidator.SourceFolder";
		private const string PREF_REPORT_PATH = "OpenSymbolsLengthValidator.ReportPath";
		private const string PREF_EXCEL_CSV_PATH = "OpenSymbolsLengthValidator.ExcelCsvPath";
		private const string PREF_TREAT_FALSE_AS_ISSUE = "OpenSymbolsLengthValidator.TreatFalseAsIssue";
		private const string PREF_INCLUDE_SUBFOLDERS = "OpenSymbolsLengthValidator.IncludeSubfolders";

		private const string REASON_FALSE = "false";
		private const string REASON_MORE = "больше";
		private const string REASON_LESS = "меньше";

		private string _sourceFolderPath;
		private string _reportPath;
		private string _excelCsvPath;
		private bool _treatFalseAsIssue;
		private bool _includeSubfolders;
		private Vector2 _scroll;
		private Vector2 _issuesScroll;
		private OpenSymbolsValidationResult _lastResult;

		[MenuItem("Tools/Themes/OpenSymbols Length Validator")]
		private static void ShowWindow()
		{
			var window = GetWindow<OpenSymbolsLengthValidatorWindow>("OpenSymbols Validator");
			window.minSize = new Vector2(860f, 500f);
			window.Show();
		}

		private void OnEnable()
		{
			_sourceFolderPath = EditorPrefs.GetString(PREF_SOURCE_FOLDER, DEFAULT_SOURCE_FOLDER);
			_reportPath = EditorPrefs.GetString(PREF_REPORT_PATH, DEFAULT_REPORT_PATH);
			_excelCsvPath = EditorPrefs.GetString(PREF_EXCEL_CSV_PATH, DEFAULT_EXCEL_CSV_PATH);
			_treatFalseAsIssue = EditorPrefs.GetBool(PREF_TREAT_FALSE_AS_ISSUE, true);
			_includeSubfolders = EditorPrefs.GetBool(PREF_INCLUDE_SUBFOLDERS, false);
		}

		private void OnGUI()
		{
			_scroll = EditorGUILayout.BeginScrollView(_scroll);
			EditorGUILayout.Space(6f);

			EditorGUILayout.LabelField("OpenSymbols Length Validator", EditorStyles.boldLabel);
			EditorGUILayout.HelpBox(
				"Проверяет все JSON-файлы в папке и ищет несоответствия между длиной слова/solution и длиной openSymbols/solutionOpenSymbols.",
				MessageType.Info);

			_sourceFolderPath =
				DrawPathField("Source folder", _sourceFolderPath, false, "Select source folder with JSON files");
			_reportPath = DrawPathField("Report path", _reportPath, true, "Select report output path");
			_excelCsvPath = DrawPathField("Excel CSV path", _excelCsvPath, true, "Select excel CSV output path");

			_treatFalseAsIssue =
				EditorGUILayout.ToggleLeft("Считать `openSymbols=false` / `solutionOpenSymbols=false` проблемой",
					_treatFalseAsIssue);
			_includeSubfolders = EditorGUILayout.ToggleLeft("Искать JSON также во вложенных папках", _includeSubfolders);

			var sourceFolder = NormalizePath(_sourceFolderPath);
			var canRun = !string.IsNullOrWhiteSpace(sourceFolder) && Directory.Exists(sourceFolder);

			EditorGUILayout.Space(8f);
			using (new EditorGUI.DisabledScope(!canRun))
			{
				if (GUILayout.Button("Run Validation", GUILayout.Height(34f)))
				{
					SavePrefs();
					RunValidation();
				}
			}

			DrawLastRun();

			EditorGUILayout.EndScrollView();
		}

		private void SavePrefs()
		{
			EditorPrefs.SetString(PREF_SOURCE_FOLDER, _sourceFolderPath ?? string.Empty);
			EditorPrefs.SetString(PREF_REPORT_PATH, _reportPath ?? string.Empty);
			EditorPrefs.SetString(PREF_EXCEL_CSV_PATH, _excelCsvPath ?? string.Empty);
			EditorPrefs.SetBool(PREF_TREAT_FALSE_AS_ISSUE, _treatFalseAsIssue);
			EditorPrefs.SetBool(PREF_INCLUDE_SUBFOLDERS, _includeSubfolders);
		}

		private void RunValidation()
		{
			try
			{
				var sourceFolder = NormalizePath(_sourceFolderPath);
				var reportPath = NormalizePath(_reportPath);
				var excelCsvPath = NormalizePath(_excelCsvPath);
				if (string.IsNullOrWhiteSpace(reportPath))
				{
					reportPath = NormalizePath(DEFAULT_REPORT_PATH);
				}

				if (string.IsNullOrWhiteSpace(excelCsvPath))
				{
					excelCsvPath = NormalizePath(DEFAULT_EXCEL_CSV_PATH);
				}

				if (string.IsNullOrWhiteSpace(sourceFolder) || !Directory.Exists(sourceFolder))
				{
					throw new DirectoryNotFoundException($"Source folder not found: {sourceFolder}");
				}

				var searchOption = _includeSubfolders ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
				var files = Directory.GetFiles(sourceFolder, "*.json", searchOption)
									 .OrderBy(Path.GetFileName)
									 .ToList();

				if (files.Count == 0)
				{
					throw new FileNotFoundException($"No *.json files found in: {sourceFolder}");
				}

				var result = new OpenSymbolsValidationResult
				{
					SourceFolder = sourceFolder,
					ReportPath = reportPath,
					ExcelCsvPath = excelCsvPath,
					RunLocalTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
					FilesTotal = files.Count,
				};

				for (var i = 0; i < files.Count; i++)
				{
					var filePath = files[i];
					EditorUtility.DisplayProgressBar("OpenSymbols Validator",
						$"Checking {i + 1}/{files.Count}: {Path.GetFileName(filePath)}",
						(i + 1f) / files.Count);

					try
					{
						ValidateSingleFile(filePath, result.Issues);
						result.FilesProcessed += 1;
					}
					catch (Exception ex)
					{
						result.FileErrors.Add($"{Path.GetFileName(filePath)}: {ex.Message}");
						Debug.LogException(ex);
					}
				}

				WriteReport(result);
				WriteExcelCsvReport(result);

				_lastResult = result;
				Repaint();
				AssetDatabase.Refresh();

				EditorUtility.DisplayDialog("OpenSymbols Validator",
					$"Готово.\n\nFiles: {result.FilesProcessed}/{result.FilesTotal}\nIssues: {result.Issues.Count}\nFile errors: {result.FileErrors.Count}\n\nReport: {result.ReportPath}\nExcel CSV: {result.ExcelCsvPath}",
					"OK");
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				EditorUtility.DisplayDialog("OpenSymbols Validator", $"Ошибка: {ex.Message}", "OK");
			}
			finally
			{
				EditorUtility.ClearProgressBar();
			}
		}

		private void ValidateSingleFile(string filePath, List<OpenSymbolsMismatchIssue> issues)
		{
			var json = File.ReadAllText(filePath);
			var root = JObject.Parse(json);
			var themesToken = root["themes"];

			if (themesToken == null)
			{
				return;
			}

			var themeEntries = EnumerateObjectOrArray(themesToken)
							   .OrderBy(x => ReadInt(x.Object["prior"], x.Index))
							   .ThenBy(x => x.Index)
							   .ToList();

			for (var themeIndex = 0; themeIndex < themeEntries.Count; themeIndex++)
			{
				var theme = themeEntries[themeIndex];
				var themeName = ReadString(theme.Object["name"]);
				var themeId = ReadString(theme.Object["key"]);

				if (string.IsNullOrWhiteSpace(themeId))
				{
					themeId = theme.Id;
				}

				var levelsToken = theme.Object["levels"];
				var levelEntries = EnumerateObjectOrArray(levelsToken)
								   .OrderBy(x => ReadInt(x.Object["prior"], x.Index))
								   .ThenBy(x => x.Index)
								   .ToList();

				for (var levelIndex = 0; levelIndex < levelEntries.Count; levelIndex++)
				{
					var level = levelEntries[levelIndex];
					var levelId = ReadString(level.Object["key"]);

					if (string.IsNullOrWhiteSpace(levelId))
					{
						levelId = level.Id;
					}

					ValidateLevelSolution(filePath,
						themeName,
						themeId,
						themeIndex + 1,
						levelId,
						levelIndex + 1,
						level.Object,
						issues);

					ValidateLevelWords(filePath,
						themeName,
						themeId,
						themeIndex + 1,
						levelId,
						levelIndex + 1,
						level.Object,
						issues);
				}
			}
		}

		private void ValidateLevelSolution(string filePath,
										   string themeName,
										   string themeId,
										   int themeOrder,
										   string levelId,
										   int levelOrder,
										   JObject level,
										   List<OpenSymbolsMismatchIssue> issues)
		{
			var solution = ReadString(level["solution"]) ?? string.Empty;
			var solutionToken = level["solutionOpenSymbols"] ?? level["SolutionOpenSymbols"];

			if (!TryGetSymbolsCount(solutionToken, out var actualLength, out var reason))
			{
				return;
			}

			var expectedLength = solution.Length;

			if (reason == REASON_FALSE)
			{
				if (!_treatFalseAsIssue)
				{
					return;
				}
			}
			else if (actualLength == expectedLength)
			{
				return;
			}
			else
			{
				reason = actualLength > expectedLength ? REASON_MORE : REASON_LESS;
			}

			issues.Add(new OpenSymbolsMismatchIssue
			{
				FileName = Path.GetFileName(filePath),
				ThemeName = themeName ?? string.Empty,
				ThemeId = themeId ?? string.Empty,
				ThemeOrder = themeOrder,
				LevelId = levelId ?? string.Empty,
				LevelOrder = levelOrder,
				Word = solution,
				Question = "[solution]",
				Reason = reason,
				ExpectedLength = expectedLength,
				ActualLength = actualLength,
				FieldPath = "solutionOpenSymbols",
			});
		}

		private void ValidateLevelWords(string filePath,
										string themeName,
										string themeId,
										int themeOrder,
										string levelId,
										int levelOrder,
										JObject level,
										List<OpenSymbolsMismatchIssue> issues)
		{
			var wordsToken = level["words"];
			var wordEntries = EnumerateObjectOrArray(wordsToken).ToList();

			for (var wordIndex = 0; wordIndex < wordEntries.Count; wordIndex++)
			{
				var wordObj = wordEntries[wordIndex].Object;
				var word = ReadString(wordObj["word"]) ?? string.Empty;
				var question = ReadString(wordObj["question"]) ?? string.Empty;
				var openSymbolsToken = wordObj["openSymbols"] ?? wordObj["OpenSymbols"];

				if (!TryGetSymbolsCount(openSymbolsToken, out var actualLength, out var reason))
				{
					continue;
				}

				var expectedLength = word.Length;

				if (reason == REASON_FALSE)
				{
					if (!_treatFalseAsIssue)
					{
						continue;
					}
				}
				else if (actualLength == expectedLength)
				{
					continue;
				}
				else
				{
					reason = actualLength > expectedLength ? REASON_MORE : REASON_LESS;
				}

				issues.Add(new OpenSymbolsMismatchIssue
				{
					FileName = Path.GetFileName(filePath),
					ThemeName = themeName ?? string.Empty,
					ThemeId = themeId ?? string.Empty,
					ThemeOrder = themeOrder,
					LevelId = levelId ?? string.Empty,
					LevelOrder = levelOrder,
					Word = word,
					Question = question,
					Reason = reason,
					ExpectedLength = expectedLength,
					ActualLength = actualLength,
					FieldPath = $"words[{wordIndex}].openSymbols",
				});
			}
		}

		private static bool TryGetSymbolsCount(JToken token, out int length, out string reason)
		{
			length = 0;
			reason = string.Empty;

			if (token == null || token.Type == JTokenType.Null || token.Type == JTokenType.Undefined)
			{
				return false;
			}

			if (token.Type == JTokenType.Boolean)
			{
				var boolValue = token.Value<bool>();
				length = boolValue ? -1 : 0;
				reason = boolValue ? string.Empty : REASON_FALSE;

				return true;
			}

			if (token.Type == JTokenType.String)
			{
				var value = token.Value<string>() ?? string.Empty;
				length = value.Length;

				return true;
			}

			if (token is JArray array)
			{
				if (array.Count == 1 && array[0] != null && array[0].Type == JTokenType.String)
				{
					var first = array[0].Value<string>() ?? string.Empty;

					if (first.Length > 1)
					{
						length = first.Length;

						return true;
					}
				}

				length = array.Count;

				return true;
			}

			if (token is JObject obj)
			{
				length = obj.Properties().Count();

				return true;
			}

			length = 0;
			reason = REASON_FALSE;

			return true;
		}

		private static IEnumerable<IndexedObjectNode> EnumerateObjectOrArray(JToken token)
		{
			if (token is JObject obj)
			{
				var i = 0;
				foreach (var property in obj.Properties())
				{
					if (property.Value is JObject childObj)
					{
						yield return new IndexedObjectNode(property.Name, childObj, i++);
					}
				}

				yield break;
			}

			if (token is JArray arr)
			{
				for (var i = 0; i < arr.Count; i++)
				{
					if (arr[i] is JObject childObj)
					{
						yield return new IndexedObjectNode(i.ToString(), childObj, i);
					}
				}
			}
		}

		private static string ReadString(JToken token)
		{
			if (token == null || token.Type == JTokenType.Null || token.Type == JTokenType.Undefined)
			{
				return null;
			}

			if (token.Type == JTokenType.String ||
				token.Type == JTokenType.Integer ||
				token.Type == JTokenType.Float ||
				token.Type == JTokenType.Boolean)
			{
				return token.Value<string>();
			}

			return token.ToString();
		}

		private static int ReadInt(JToken token, int fallback)
		{
			if (token == null || token.Type == JTokenType.Null || token.Type == JTokenType.Undefined)
			{
				return fallback;
			}

			if (token.Type == JTokenType.Integer)
			{
				return token.Value<int>();
			}

			if (token.Type == JTokenType.String && int.TryParse(token.Value<string>(), out var parsed))
			{
				return parsed;
			}

			return fallback;
		}

		private void WriteReport(OpenSymbolsValidationResult result)
		{
			var reportPath = result.ReportPath;
			Directory.CreateDirectory(Path.GetDirectoryName(reportPath) ?? Application.dataPath);

			var sb = new StringBuilder(4096);
			sb.AppendLine("=== OpenSymbols Length Validation Report ===");
			sb.AppendLine($"Run Local: {result.RunLocalTime}");
			sb.AppendLine($"Source Folder: {result.SourceFolder}");
			sb.AppendLine($"Files: {result.FilesProcessed}/{result.FilesTotal}");
			sb.AppendLine($"Issues: {result.Issues.Count}");
			sb.AppendLine($"File errors: {result.FileErrors.Count}");
			sb.AppendLine();

			if (result.FileErrors.Count > 0)
			{
				sb.AppendLine("== File Errors ==");
				for (var i = 0; i < result.FileErrors.Count; i++)
				{
					sb.AppendLine($"{i + 1}. {result.FileErrors[i]}");
				}

				sb.AppendLine();
			}

			if (result.Issues.Count == 0)
			{
				sb.AppendLine("No mismatches found.");
			}
			else
			{
				sb.AppendLine("== Mismatches ==");
				sb.AppendLine();

				for (var i = 0; i < result.Issues.Count; i++)
				{
					var issue = result.Issues[i];
					sb.AppendLine($"{i + 1}.");
					sb.AppendLine($"fileName: {issue.FileName}");
					sb.AppendLine($"themeName: {issue.ThemeName}");
					sb.AppendLine($"themeId: {issue.ThemeId}");
					sb.AppendLine($"themeOrder: {issue.ThemeOrder}; levelOrder: {issue.LevelOrder}");
					sb.AppendLine($"levelId: {issue.LevelId}");
					sb.AppendLine($"wordWithQuestion: {issue.Word} | {issue.Question}");
					sb.AppendLine(
						$"reason: {issue.Reason} (expected={issue.ExpectedLength}, actual={issue.ActualLength})");
					sb.AppendLine($"field: {issue.FieldPath}");
					sb.AppendLine();
				}
			}

			File.WriteAllText(reportPath, sb.ToString(), Encoding.UTF8);
		}

		private void WriteExcelCsvReport(OpenSymbolsValidationResult result)
		{
			var csvPath = result.ExcelCsvPath;
			Directory.CreateDirectory(Path.GetDirectoryName(csvPath) ?? Application.dataPath);

			var sb = new StringBuilder(4096);
			sb.AppendLine(
				"No;fileName;themeName;themeId;themeOrder;levelOrder;levelId;word;question;reason;expectedLength;actualLength;field");

			for (var i = 0; i < result.Issues.Count; i++)
			{
				var issue = result.Issues[i];
				sb.Append(i + 1).Append(';')
				  .Append(ToCsvCell(issue.FileName)).Append(';')
				  .Append(ToCsvCell(issue.ThemeName)).Append(';')
				  .Append(ToCsvCell(issue.ThemeId)).Append(';')
				  .Append(issue.ThemeOrder).Append(';')
				  .Append(issue.LevelOrder).Append(';')
				  .Append(ToCsvCell(issue.LevelId)).Append(';')
				  .Append(ToCsvCell(issue.Word)).Append(';')
				  .Append(ToCsvCell(issue.Question)).Append(';')
				  .Append(ToCsvCell(issue.Reason)).Append(';')
				  .Append(issue.ExpectedLength).Append(';')
				  .Append(issue.ActualLength).Append(';')
				  .Append(ToCsvCell(issue.FieldPath))
				  .AppendLine();
			}

			// UTF-8 BOM improves Cyrillic rendering in Excel on Windows.
			File.WriteAllText(csvPath, sb.ToString(), new UTF8Encoding(true));
		}

		private static string ToCsvCell(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return "\"\"";
			}

			var normalized = value.Replace("\r", " ").Replace("\n", " ");
			var escaped = normalized.Replace("\"", "\"\"");

			return $"\"{escaped}\"";
		}

		private void DrawLastRun()
		{
			if (_lastResult == null)
			{
				return;
			}

			EditorGUILayout.Space(12f);
			EditorGUILayout.LabelField("Last Run", EditorStyles.boldLabel);

			EditorGUILayout.HelpBox(
				$"Time: {_lastResult.RunLocalTime}\nFiles: {_lastResult.FilesProcessed}/{_lastResult.FilesTotal}\nIssues: {_lastResult.Issues.Count}\nFile errors: {_lastResult.FileErrors.Count}",
				_lastResult.Issues.Count > 0 || _lastResult.FileErrors.Count > 0 ? MessageType.Warning : MessageType.Info);

			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.LabelField("Report", GUILayout.Width(52f));
			EditorGUILayout.SelectableLabel(_lastResult.ReportPath ?? string.Empty,
				EditorStyles.textField,
				GUILayout.Height(EditorGUIUtility.singleLineHeight));
			EditorGUILayout.EndHorizontal();

			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.LabelField("Excel CSV", GUILayout.Width(52f));
			EditorGUILayout.SelectableLabel(_lastResult.ExcelCsvPath ?? string.Empty,
				EditorStyles.textField,
				GUILayout.Height(EditorGUIUtility.singleLineHeight));
			EditorGUILayout.EndHorizontal();

			var listHeight = Mathf.Clamp(position.height * 0.45f, 180f, 520f);
			_issuesScroll = EditorGUILayout.BeginScrollView(_issuesScroll, GUILayout.MinHeight(listHeight));

			if (_lastResult.Issues.Count == 0)
			{
				EditorGUILayout.LabelField("No mismatches.", EditorStyles.miniLabel);
			}
			else
			{
				for (var i = 0; i < _lastResult.Issues.Count; i++)
				{
					DrawIssueCard(i + 1, _lastResult.Issues[i]);
				}
			}

			EditorGUILayout.EndScrollView();
		}

		private static void DrawIssueCard(int index, OpenSymbolsMismatchIssue issue)
		{
			EditorGUILayout.BeginVertical("box");
			EditorGUILayout.LabelField($"{index}. {issue.FileName}", EditorStyles.boldLabel);
			EditorGUILayout.LabelField(
				$"Theme: {issue.ThemeName} (id={issue.ThemeId}) | Theme#{issue.ThemeOrder}, Level#{issue.LevelOrder} (id={issue.LevelId})",
				EditorStyles.wordWrappedMiniLabel);
			EditorGUILayout.LabelField($"Word/Question: {issue.Word} | {issue.Question}", EditorStyles.wordWrappedMiniLabel);
			EditorGUILayout.LabelField(
				$"Reason: {issue.Reason} (expected={issue.ExpectedLength}, actual={issue.ActualLength})",
				EditorStyles.wordWrappedMiniLabel);
			EditorGUILayout.LabelField($"Field: {issue.FieldPath}", EditorStyles.miniLabel);
			EditorGUILayout.EndVertical();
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
					var selected = EditorUtility.SaveFilePanel(panelTitle,
						startDir,
						Path.GetFileNameWithoutExtension(value),
						string.IsNullOrWhiteSpace(ext) ? "txt" : ext.Trim('.'));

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
	}

	internal struct IndexedObjectNode
	{
		public readonly string Id;
		public readonly JObject Object;
		public readonly int Index;

		public IndexedObjectNode(string id, JObject @object, int index)
		{
			Id = id;
			Object = @object;
			Index = index;
		}
	}

	internal sealed class OpenSymbolsValidationResult
	{
		public string SourceFolder { get; set; }
		public string ReportPath { get; set; }
		public string ExcelCsvPath { get; set; }
		public string RunLocalTime { get; set; }
		public int FilesTotal { get; set; }
		public int FilesProcessed { get; set; }
		public List<OpenSymbolsMismatchIssue> Issues { get; } = new List<OpenSymbolsMismatchIssue>();
		public List<string> FileErrors { get; } = new List<string>();
	}

	internal sealed class OpenSymbolsMismatchIssue
	{
		public string FileName { get; set; }
		public string ThemeName { get; set; }
		public string ThemeId { get; set; }
		public int ThemeOrder { get; set; }
		public string LevelId { get; set; }
		public int LevelOrder { get; set; }
		public string Word { get; set; }
		public string Question { get; set; }
		public string Reason { get; set; }
		public int ExpectedLength { get; set; }
		public int ActualLength { get; set; }
		public string FieldPath { get; set; }
	}
}
#endif
