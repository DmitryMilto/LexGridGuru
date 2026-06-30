using System;
using System.Collections.Generic;
using Client.RemoteConfig;
using JetBrains.Annotations;
using Newtonsoft.Json;
using Severex.Ads;
using Severex.Core.Tools;
using Severex.RemoteConfig;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class DynamicInterstitialDelayService
	{
		private readonly UserDataService _userDataService;
		private readonly IAdsController _adsController;

		private string _delaysJson;
		private IList<DelayRange> _delayRanges;
		private int _delay;
		private int _delayOnLevels;
		private DateTime _lastInterstitialShownTimeUtc;

		private const int DEFAULT_DELAY = 90;
		private const int DEFAULT_DELAY_ON_LEVEL = 6000;

		public DynamicInterstitialDelayService(IAdsController adsController, UserDataService userDataService)
		{
			_adsController = adsController;
			_userDataService = userDataService;
		}

		public void Initialize()
		{
			_lastInterstitialShownTimeUtc = DateTime.UtcNow;
			UpdateDefaultInterDelayFromConfigIfRequired(_userDataService.CompletedLevelsCount.GetValue());

			DDebug.Log(
				$"[DynamicInterstitialDelay] Initialized lastInterstitialShownTimeUtc: {_lastInterstitialShownTimeUtc:o}, delayOnLevel: {_delayOnLevels}");

			RemoteConfigManager.OnFetchComplete += OnRemoteConfigFetched;
			_adsController.OnInterstitialClosed += OnInterstitialClosed;
		}

		public void UpdateDefaultInterDelayFromConfigIfRequired(int countOfCompletedLevels)
		{
			var delaysJson = RemoteConfigManager.GetString(RemoteKey.interDelays);

			DDebug.Log(
				$"[DynamicInterstitialDelay] Try to update delays from remote config, default: {_delaysJson}, firebase {delaysJson} ");

			if (delaysJson == _delaysJson || string.IsNullOrEmpty(delaysJson)) return;

			_delaysJson = delaysJson;
			_delayRanges = ParseDelayRanges(_delaysJson);
			UpdateDefaultInterByLevel(countOfCompletedLevels);
		}

		public void UpdateDefaultInterByLevel(int countOfCompletedLevels)
		{
			UpdateDefaultInterByLevel(countOfCompletedLevels, _delayRanges);
		}

		private void UpdateDefaultInterByLevel(int countOfCompletedLevels, IList<DelayRange> delayRanges)
		{
			var delayRange = GetRangeForLevel(countOfCompletedLevels, delayRanges);

			var delay = delayRange?.DelayBetweenLevels ?? DEFAULT_DELAY;
			UpdateDelayValue(delay, ref _delay, _adsController.SetDefaultInterstitialDelay, "delayWasUpdated");

			var delayOnLevel = delayRange?.DelayOnLevel ?? DEFAULT_DELAY_ON_LEVEL;
			UpdateDelayValue(delayOnLevel, ref _delayOnLevels, null, "delayOnLevelWasUpdated");
		}

		public bool IsDelayOnLevelElapsedFromLastInterstitialShow()
		{
			var delayOnLevelSeconds = Math.Max(0, _delayOnLevels);

			if (delayOnLevelSeconds == 0)
			{
				DDebug.Log("[DynamicInterstitialDelay] Delay on level elapsed: true, delayOnLevel is 0");

				return true;
			}

			var elapsedSeconds = (DateTime.UtcNow - _lastInterstitialShownTimeUtc).TotalSeconds;
			var isElapsed = elapsedSeconds >= delayOnLevelSeconds;

			DDebug.Log(
				$"[DynamicInterstitialDelay] Delay on level elapsed: {isElapsed}, elapsed: {elapsedSeconds:F1}, required: {delayOnLevelSeconds}, lastInterstitialShownTimeUtc: {_lastInterstitialShownTimeUtc:o}");

			return isElapsed;
		}

		private void OnInterstitialClosed(IAdInfo adInfo)
		{
			_lastInterstitialShownTimeUtc = DateTime.UtcNow;
#if RT_DEV
			DDebug.Log(
				$"[DynamicInterstitialDelay] Interstitial closed. lastInterstitialShownTimeUtc: {_lastInterstitialShownTimeUtc:o}, delayOnLevel: {_delayOnLevels}, adInfo: {FormatAdInfo(adInfo)}");
#endif
		}

		private void OnRemoteConfigFetched(bool isFetched)
		{
			if (!isFetched) return;

			UpdateDefaultInterDelayFromConfigIfRequired(_userDataService.CompletedLevelsCount.GetValue());
		}
		
		private IList<DelayRange> ParseDelayRanges(string json)
		{
			if (string.IsNullOrWhiteSpace(json)) return GetDefault();

			var result = new List<DelayRange>();

			try
			{
				var arr = JsonConvert.DeserializeObject<List<DelayRange>>(json);

				if (arr == null) return GetDefault();

				foreach (var item in arr)
				{
					if (item?.Levels == null || item.Levels.Length == 0) continue;
					result.Add(item);
				}
			}
			catch
			{
				return GetDefault();
			}

			return result;
		}

		private void UpdateDelayValue(int value, ref int currentValue, Action<int> applyValue, string updateLogLabel)
		{
			if (value == currentValue) return;

			currentValue = value;
			applyValue?.Invoke(currentValue);
			DDebug.Log($"[DynamicInterstitialDelay] {updateLogLabel}: {currentValue}");
		}

		private string FormatAdInfo(IAdInfo adInfo)
		{
			if (adInfo == null) return "null";

			try
			{
				var type = adInfo.GetType();
				var properties = type.GetProperties();
				var values = new List<string> { $"type={type.Name}", $"value={adInfo}" };

				foreach (var property in properties)
				{
					if (property.GetIndexParameters().Length > 0) continue;

					try
					{
						values.Add($"{property.Name}={property.GetValue(adInfo)}");
					}
					catch (Exception e)
					{
						values.Add($"{property.Name}=<error:{e.GetType().Name}>");
					}
				}

				return string.Join(", ", values);
			}
			catch (Exception e)
			{
				return $"<error:{e.GetType().Name}> {adInfo}";
			}
		}

		private DelayRange GetRangeForLevel(int currentLevel, IList<DelayRange> ranges)
		{
			currentLevel++;

			if (ranges == null || ranges.Count == 0) return null;

			foreach (var r in ranges)
			{
				if (r?.Levels == null || r.Levels.Length == 0) continue;

				if (r.Levels.Length == 2)
				{
					var start = r.Levels[0];
					var end = r.Levels[1];

					if (currentLevel >= start && currentLevel <= end)
						return r;
				}
				else if (r.Levels.Length == 1)
				{
					var start = r.Levels[0];

					if (currentLevel >= start)
						return r;
				}
			}

			return null;
		}

		private List<DelayRange> GetDefault()
		{
			return new List<DelayRange>()
			{
				new() { DelayBetweenLevels = DEFAULT_DELAY, DelayOnLevel = DEFAULT_DELAY_ON_LEVEL, Levels = new[] { 0 } }
			};
		}

		public class DelayRange
		{
			public int DelayBetweenLevels { get; set; }
			public int DelayOnLevel { get; set; }
			public int[] Levels { get; set; }
		}
	}
}
