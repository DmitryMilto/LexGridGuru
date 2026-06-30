using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Client.Protobuf;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

namespace Client.Tools.Editor
{
	public class CreatedTutorialsFiles : UnityEditor.Editor
	{
		private const string FILE_NAME = "tutorial_{0}";

		private const string JSON_URL =
			"https://script.google.com/macros/s/AKfycby9SLyTPn-eunDGYTI8sH9Y2aPvyX1NuJnBu6BbVKP3PUw_LOVRz7UsS_i8yJnBaiFT/exec";

		private const string SAVE_DIR = "Assets/StreamingAssets/embedded/tutorials";

		[MenuItem("Tools/Import Tutorials")]
		public static async void Import()
		{
			var json = await DownloadJson();

			if (string.IsNullOrEmpty(json))
			{
				Debug.LogError("Failed to download localization JSON");

				return;
			}

			Dictionary<string, LocalizationData> wrapper;

			try
			{
				wrapper = JsonConvert.DeserializeObject<Dictionary<string, LocalizationData>>(json);
			}
			catch (Exception e)
			{
				Debug.LogError($"Failed to parse tutorials JSON: {e.Message}");
				return;
			}

			if (!Directory.Exists(SAVE_DIR))
				Directory.CreateDirectory(SAVE_DIR);

			if (wrapper == null || wrapper.Count == 0)
			{
				Debug.LogError("No languages found in the JSON data");

				return;
			}

			foreach (var lang in wrapper.Keys)
			{
				var langData = wrapper[lang];

				var lastUpdate = langData.LastUpdate > 0
					? langData.LastUpdate
					: DateTimeOffset.UtcNow.ToUnixTimeSeconds();

				var protoData = new ThemeLevel
				{
					Key = langData.Key > 0 ? langData.Key : 1,
					Prior = langData.Prior > 0 ? langData.Prior : 1,
					Phrase = langData.Phrase ?? string.Empty,
					Solution = langData.Solution ?? string.Empty,
					LastUpdate = Timestamp.FromDateTimeOffset(DateTimeOffset.FromUnixTimeSeconds(lastUpdate))
				};
				
				var solutionOpenSymbols = GetValidatedSolutionOpenSymbols(langData, lang);
				if (solutionOpenSymbols.Count > 0)
					protoData.SolutionOpenSymbols.Add(solutionOpenSymbols);

				var words = langData.Words ?? new List<WordData>();

				for (var i = 0; i < words.Count; i++)
				{
					var w = words[i];
					if (w == null) continue;

					var levelWord = new ThemeLevelWord
					{
						Question = w.Question ?? string.Empty,
						Word = w.Word ?? string.Empty
					};

					var openSymbols = GetValidatedOpenSymbols(w, lang, i + 1);
					if (openSymbols.Count > 0)
						levelWord.OpenSymbols.Add(openSymbols);

					protoData.Words.Add(levelWord);
				}

				var format = string.Format(FILE_NAME, lang);
				var filePath = Path.Combine(SAVE_DIR, format);

				await using (var file = File.Create(filePath))
				{
					protoData.WriteTo(file);
				}

				Debug.Log($"Saved: {filePath}");
			}

			AssetDatabase.Refresh();
			Debug.Log("Localization import complete!");
		}

		private static async Task<string> DownloadJson()
		{
			var client = new HttpClient();

			try
			{
				return await client.GetStringAsync(JSON_URL);
			}
			finally
			{
				client?.Dispose();
			}
		}

		private static List<string> GetValidatedOpenSymbols(WordData wordData, string language, int wordNumber)
		{
			var openSymbols = wordData.GetOpenSymbols();
			if (openSymbols.Count == 0) return openSymbols;

			var answerLength = wordData.Word?.Length ?? 0;
			if (openSymbols.Count == answerLength) return openSymbols;

			Debug.LogWarning(
				$"Skip OpenSymbols: invalid length for language='{language}', word #{wordNumber}, " +
				$"answer='{wordData.Word}', answerLength={answerLength}, openSymbolsLength={openSymbols.Count}");

			return new List<string>();
		}
		
		private static List<string> GetValidatedSolutionOpenSymbols(LocalizationData data, string language)
		{
			var solutionOpenSymbols = data.GetSolutionOpenSymbols();
			if (solutionOpenSymbols.Count == 0) return solutionOpenSymbols;
			
			var solutionLength = data.Solution?.Length ?? 0;
			if (solutionOpenSymbols.Count == solutionLength) return solutionOpenSymbols;
			
			Debug.LogWarning(
				$"Skip solutionOpenSymbols: invalid length for language='{language}', " +
				$"solution='{data.Solution}', solutionLength={solutionLength}, " +
				$"solutionOpenSymbolsLength={solutionOpenSymbols.Count}");
			
			return new List<string>();
		}
	}

#region JSON Models

	[Serializable]
	public class LocalizationData
	{
		[JsonProperty("key")]
		public long Key { get; set; }

		[JsonProperty("prior")]
		public int Prior { get; set; }

		[JsonProperty("phrase")]
		public string Phrase { get; set; }

		[JsonProperty("solution")]
		public string Solution { get; set; }
		
		[JsonProperty("solutionOpenSymbols")]
		public JToken SolutionOpenSymbols { get; set; }

		[JsonProperty("words")]
		public List<WordData> Words { get; set; }

		[JsonProperty("lastUpdate")]
		public long LastUpdate { get; set; }
		
		public List<string> GetSolutionOpenSymbols()
		{
			if (SolutionOpenSymbols == null || SolutionOpenSymbols.Type == JTokenType.Null)
				return new List<string>();
			
			if (SolutionOpenSymbols.Type == JTokenType.String)
			{
				var mask = SolutionOpenSymbols.Value<string>() ?? string.Empty;
				return mask.Select(c => c.ToString()).ToList();
			}
			
			if (SolutionOpenSymbols.Type == JTokenType.Array)
			{
				var symbols = SolutionOpenSymbols.Values<string>()
					.Where(symbol => !string.IsNullOrEmpty(symbol))
					.Select(symbol => symbol.Trim())
					.ToList();
				
				if (symbols.Count == 1 && symbols[0].Length > 1)
					return symbols[0].Select(c => c.ToString()).ToList();
				
				return symbols;
			}
			
			Debug.LogWarning($"Unsupported solutionOpenSymbols format: {SolutionOpenSymbols.Type}");
			return new List<string>();
		}
	}

	[Serializable]
	public class WordData
	{
		[JsonProperty("question")]
		public string Question { get; set; }

		[JsonProperty("word")]
		public string Word { get; set; }

		[JsonProperty("openSymbols")]
		public JToken OpenSymbols { get; set; }

		public List<string> GetOpenSymbols()
		{
			if (OpenSymbols == null || OpenSymbols.Type == JTokenType.Null)
				return new List<string>();

			if (OpenSymbols.Type == JTokenType.String)
			{
				var mask = OpenSymbols.Value<string>() ?? string.Empty;
				return mask.Select(c => c.ToString()).ToList();
			}

			if (OpenSymbols.Type == JTokenType.Array)
			{
				var symbols = OpenSymbols.Values<string>()
					.Where(symbol => !string.IsNullOrEmpty(symbol))
					.Select(symbol => symbol.Trim())
					.ToList();

				if (symbols.Count == 1 && symbols[0].Length > 1)
					return symbols[0].Select(c => c.ToString()).ToList();

				return symbols;
			}

			Debug.LogWarning($"Unsupported openSymbols format: {OpenSymbols.Type}");
			return new List<string>();
		}
	}

#endregion
}
