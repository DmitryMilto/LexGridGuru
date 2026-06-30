using System;
using Client.DataManger.AppDataProvider;
using Client.Protobuf;
using Client.Scripts.DataManger.Services.Interfaces;
using Cysharp.Threading.Tasks;
using Google.Protobuf.WellKnownTypes;
using JetBrains.Annotations;
using Severex.Core.Localizations;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class DailyChallengeProgressDataService : IGlobalReInitable, INewDayInRealTimeObserver
	{
		private readonly DailyChallengeDataProvider _dailyChallengeDataProvider;

		private SystemLanguageSeverex _currentLanguage;

		public DailyChallengeProgressData DailyChallengeProgress { get; private set; }

		public DailyChallengeProgressDataService(DailyChallengeDataProvider dailyChallengeDataProvider)
		{
			_dailyChallengeDataProvider = dailyChallengeDataProvider;
		}

		public async UniTask LoadDataAsync(SystemLanguageSeverex language)
		{
			GlobalReinitService.AddReinitableEntity(this);
			_currentLanguage = language;

			DailyChallengeProgress = await _dailyChallengeDataProvider.LoadDailyChallengeAsync(_currentLanguage);
			ClearTempProgressDataIfRequired();
		}

		public async UniTask ReInit(SystemLanguageSeverex language)
		{
			await LoadDataAsync(language);
		}

		public void ClearTempProgressDataIfRequired()
		{
			if (DailyChallengeProgress == null ||
				DailyChallengeProgress.LastThemeCompletedDay?.ToDateTime() == DateTime.Today.Date) return;

			DailyChallengeProgress = null;
			SaveDailyChallengeDataAsync().Forget();
		}

		public void ClearProgress()
		{
			if (DailyChallengeProgress == null) return;

			DailyChallengeProgress = null;
			SaveDailyChallengeDataAsync().Forget();
		}

		public void CompleteTheme(ThemeData theme, bool subscription)
		{
			DailyChallengeProgress ??= new DailyChallengeProgressData();
			DailyChallengeProgress.TodayCompletedThemes += 1;

			var td = DateTime.Today.Date;
			var dateTimeToday = new DateTime(td.Year, td.Month, td.Day, 0, 0, 0, DateTimeKind.Utc);
			DailyChallengeProgress.LastThemeCompletedDay = dateTimeToday.ToTimestamp();

			DailyChallengeProgress.CompletedThemes.Add(new DailyChallengeCompletedTheme()
			{
				Key = theme.Key,
				Name = theme.Name,
				GroupKey = theme.GroupKey,
				RankPoints = GetBaseScore(DailyChallengeProgress.CompletedThemes.Count, subscription)
			});
		}

		public async UniTask SaveDailyChallengeDataAsync()
		{
			await _dailyChallengeDataProvider.SaveDailyChallengeAsync(DailyChallengeProgress, _currentLanguage);
		}

		public void HandleNewDayInRealTime()
		{
			ClearTempProgressDataIfRequired();
		}

		private int GetBaseScore(int count, bool subscription)
		{
			var additionalScore = subscription ? 50 : 0;

			return count switch
			{
				0 => 100 + additionalScore,
				1 => 100 + additionalScore,
				2 => 200 + additionalScore,
				_ => 500 + additionalScore
			};
		}
	}
}
