using System;
using System.Collections.Generic;
using Client.GameLifecycle;
using Client.Localizations;
using Client.RemoteConfig;
using Client.Scripts.Data.Features;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using Client.Scripts.DataManger.Services.Interfaces;
using Client.Scripts.Tools;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Newtonsoft.Json;
using Severex.Core.Localizations;
using Severex.Core.Tools;
using Severex.RemoteConfig;
using UnityEngine;

namespace Client.Scripts.DataManager.Services
{
	[UsedImplicitly]
	public class FeaturesStateService : IGlobalReInitable, IDisposable
	{
		// private Dictionary<string, LangConfig> _configList;
		// private LangConfig _config;

		private string _currentKey = string.Empty;

		private bool _isDisposed;
		public event Action<FeatureType, bool> OnFeatureStateChangedAfterFirebaseConfigFetch;
		public event Action<FeatureType, bool> OnFeatureStateChangedAfterLocalReinit;

		private Dictionary<FeatureType, IFeature> _features;

		public void InitializeAsync()
		{
			GlobalReinitService.AddReinitableEntity(this);
			LoadData();
			// CreateFeatures(_config);
			DDebug.Log("[Features] Initialized");
		}

		public void AddFetchRemoteListeners()
		{
			// RemoteConfigManager.OnFetchComplete += OnRemoteConfigFetchComplete;
		}

		private void LoadData()
		{
			// var json = RemoteConfigManager.GetString(RemoteKey.urlsConfig);
			// _configList ??= JsonHelper.ParseLangConfig(json) ?? new Dictionary<string, LangConfig>();
			//
			// _currentKey = AppLocalization.GetCurrentLanguageString();
			// _config = _configList.GetValueOrDefault(_currentKey);
			//
			// if (_config == null)
			// {
			// 	Debug.LogException(new Exception(
			// 		$"Config for current language '{_currentKey}' is null. Check if the Remote Config contains the correct data."));
			//
			// 	_config = GetDefaultConfig(_currentKey);
			// }
			//
			// DDebug.Log("[Features] LoadData");
		}

		// private void CreateFeatures(LangConfig config)
		// {
			// _features = new Dictionary<FeatureType, IFeature>()
			// {
			// };

			// DDebug.Log("[Features] Features created");
			//
			// DDebug.Log($"[Features] Status Features (check is null):" +
			// 		   $"LangConfig: {config != null}" +
			// 		   $"Daily: {_dailyFeature != null}" +
			// 		   $"DailyGoals: {_dailyGoalsFeature != null}" +
			// 		   $"Quiz: {_quizFeature != null}");
			// }

		public UniTask ReInit(SystemLanguageSeverex language)
		{
			LoadData();
			DDebug.Log($"[Features] Reinit Completed {language.ToString()}");

			return UniTask.CompletedTask;
		}
		
		private void OnRemoteConfigFetchComplete(bool status)
		{
			if (!status) return;
		}

#if RT_DEV && CHEATS
		public void CheatChangeFeatureState(FeatureType featureType, bool? state) =>
			_features[featureType].CheatSetState(state);

		public void CheatChangeFeatureGroupKey(FeatureType featureType, string groupKey) =>
			_features[featureType].CheatSetGroupKey(groupKey);
#endif

		public void Dispose()
		{
			if (_isDisposed) return;
			_isDisposed = true;

			RemoteConfigManager.OnFetchComplete -= OnRemoteConfigFetchComplete;
		}

		// private LangConfig GetDefaultConfig(string languageKey)
		// {
		// 	var json = RemoteConfigManager.GetString("urlsConfig", true);
		// 	var defaultConfigList = JsonHelper.ParseLangConfig(json);
		// 	var defaultConfig = defaultConfigList.GetValueOrDefault(languageKey);
		// 
		// 	return defaultConfig;
		// }
	}

	// public class LangConfig
	// {
	// 	[JsonProperty("dailyGroup")]
	// 	public string DailyGroup;
	// 
	// 	[JsonProperty("dailyStartDate")]
	// 	public string DailyStartDate;
	// 
	// 	[JsonProperty("booksGroup")]
	// 	public string BooksGroup;
	// 
	// 	[JsonProperty("quizGroup")]
	// 	public string QuizGroup;
	// 
	// 	public override bool Equals(object obj)
	// 	{
	// 		if (!(obj is LangConfig other))
	// 			return false;
	// 
	// 		return DailyGroup == other.DailyGroup
	// 			   && DailyStartDate == other.DailyStartDate
	// 			   && BooksGroup == other.BooksGroup
	// 			   && QuizGroup == other.QuizGroup;
	// 	}
	// }

	// public static class JsonHelper
	// {
	// 	public static Dictionary<string, LangConfig> ParseLangConfig(string json)
	// 	{
	// 		if (string.IsNullOrEmpty(json))
	// 			return null;
	// 
	// 		return JsonConvert.DeserializeObject<Dictionary<string, LangConfig>>(json);
	// 	}
	// }
}
