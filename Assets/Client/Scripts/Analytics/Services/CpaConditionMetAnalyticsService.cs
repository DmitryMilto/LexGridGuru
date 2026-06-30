using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Client.DataManger.AppDataProvider;
using Client.Protobuf;
using Client.Scripts.DataManger.Services.Interfaces;
using JetBrains.Annotations;
using Newtonsoft.Json;
using Client.RemoteConfig;
using Cysharp.Threading.Tasks;
using Google.Protobuf;
using Severex.Analytics;
using Severex.Core.DataManager;
using Severex.RemoteConfig;
using UnityEngine;

namespace Client.Scripts.Analytics.Services
{
	[UsedImplicitly]
	public class CpaConditionMetAnalyticsService : ADefaultAnalyticsService, INewDayInRealTimeObserver
	{
		private const string FILE_NAME = "cpa_condition_met_data.bin";
		private ProtobufDataProvider _protobufDataProvider;

		private string _cachePath;
		private CpaConfig _config;
		private CpaAnalyticsData _analyticsData;
		private bool _isCompleted;

		public CpaConditionMetAnalyticsService(ProtobufDataProvider protobufDataProvider)
		{
			_protobufDataProvider = protobufDataProvider;
		}

		public async UniTask LoadAsync()
		{
			_isCompleted = PlayerPrefs.HasKey(AnalyticsConstants.CPA_CONDITION_MET);

			if (_isCompleted) return;

			_cachePath = Path.Combine(DM.PersistentPath, DM.MAIN_FOLDER, GameConstants.FileName.CACHE_FOLDER,
				FILE_NAME);

			_analyticsData = await LoadCachedData() ?? new CpaAnalyticsData();
			CheckNewDay();

			var raw = RemoteConfigManager.GetString(RemoteKey.cpaConditionMet);
			ParseConfig(raw);
		}

		public void FetchAndReloadIfChanged(bool b)
		{
			if (!b || _isCompleted) return;

			var raw = RemoteConfigManager.GetString(RemoteKey.cpaConditionMet);

			try
			{
				var cfg = JsonConvert.DeserializeObject<CpaConfig>(raw);

				if (_config.CountActiveDay == cfg.CountActiveDay
					&& _config.CountActiveGameStart == cfg.CountActiveGameStart)
				{
					return;
				}
			}
			catch
			{
				// 
			}

			ParseConfig(raw);
		}

		public void LevelCompleted()
		{
			if (_isCompleted) return;

			_analyticsData.TodayCompletedLevelsCount++;

			if (_analyticsData.TodayCompletedLevelsCount == _config.CountActiveGameStart)
			{
				_analyticsData.CompletedDates.Add(
					Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(DateTime.UtcNow.Date));
			}

			if (_analyticsData.CompletedDates.Count == _config.CountActiveDay)
			{
				_isCompleted = true;
				SendConditionMet();
			}

			SaveCachedDataAsync().Forget();
		}

		private void CheckNewDay()
		{
			if (_analyticsData == null) return;

			if (_analyticsData.CompletedDates.Count == 0)
			{
				_analyticsData.CurrentDate =
					Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(DateTime.UtcNow.Date);

				return;
			}

			var lastDate = _analyticsData.CompletedDates[^1].ToDateTime().Date;

			if (lastDate < DateTime.UtcNow.Date.AddDays(-1))
			{
				_analyticsData = new CpaAnalyticsData
				{
					CurrentDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(DateTime.UtcNow.Date)
				};

				SaveCachedDataAsync().Forget();

				return;
			}

			if (DateTime.UtcNow.Date == _analyticsData.CurrentDate.ToDateTime().Date) return;

			_analyticsData.TodayCompletedLevelsCount = 0;
			_analyticsData.CurrentDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(DateTime.UtcNow.Date);

			SaveCachedDataAsync().Forget();
		}

		public void HandleNewDayInRealTime()
		{
			if (_isCompleted) return;

			CheckNewDay();
		}

		private void ParseConfig(string raw)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(raw))
				{
					SetDefaults();
				}
				else
				{
					_config = JsonConvert.DeserializeObject<CpaConfig>(raw);
				}
			}
			catch
			{
				SetDefaults();
			}
		}

		private void SendConditionMet()
		{
			var parameters = new Dictionary<string, object>
			{
				{ "count_active_day", _config.CountActiveDay },
				{ "count_active_game_start", _config.CountActiveGameStart },
			};

			SendOnce(AnalyticsConstants.CPA_CONDITION_MET, parameters: parameters, ignoreDefaults: true);
		}

		private void SetDefaults()
		{
			_config = new CpaConfig()
			{
				CountActiveDay = 4,
				CountActiveGameStart = 2,
			};
		}

		private async UniTask<CpaAnalyticsData> LoadCachedData()
		{
			var result = await _protobufDataProvider.LoadCachedProtobufAsync(_cachePath, CpaAnalyticsData.Parser);

			return result;
		}

		private async UniTask SaveCachedDataAsync() =>
			await _protobufDataProvider.SaveCachedProtobufAsync(_cachePath, _analyticsData, CpaAnalyticsData.Parser);

		[Serializable]
		private class CpaConfig
		{
			[JsonProperty("count_active_day")] public int CountActiveDay { get; set; }

			[JsonProperty("count_active_game_start")]
			public int CountActiveGameStart { get; set; }
		}
	}
}
