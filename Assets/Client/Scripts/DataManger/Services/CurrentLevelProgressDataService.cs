using Client.DataManger.AppDataProvider;
using Client.Scripts.DataManger.Services.Interfaces;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Localizations;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class CurrentLevelProgressDataService : IGlobalReInitable
	{
		private readonly CurrentLevelProgressDataProvider _currentLevelProgressDataProvider;
		private SystemLanguageSeverex _currentLanguage;

		public ThemeLevelProgressData CurrentLevelProgressData { get; private set; }

		public CurrentLevelProgressDataService(CurrentLevelProgressDataProvider currentLevelProgressDataProvider)
		{
			_currentLevelProgressDataProvider = currentLevelProgressDataProvider;
		}

		public async UniTask LoadDataAsync(SystemLanguageSeverex language)
		{
			GlobalReinitService.AddReinitableEntity(this);
			_currentLanguage = language;

			CurrentLevelProgressData =
				await _currentLevelProgressDataProvider.LoadCurrentLevelProgressAsync(_currentLanguage) ??
				new ThemeLevelProgressData();
		}

		public async UniTask ReInit(SystemLanguageSeverex language)
		{
			await LoadDataAsync(language);
		}

		public void ResetCurrentLevelProgressData()
		{
			CurrentLevelProgressData = new ThemeLevelProgressData();
		}

		public bool WasProgressCurrentLevel() => CurrentLevelProgressData?.WasStarted ?? false;

		public int GetMistakesCount() => CurrentLevelProgressData?.Mistakes ?? 0;

		public int IncreaseMistakes()
		{
			CurrentLevelProgressData.Mistakes++;

			return CurrentLevelProgressData.Mistakes;
		}

		public int DecreaseMistakes()
		{
			CurrentLevelProgressData.Mistakes--;

			return CurrentLevelProgressData.Mistakes;
		}

		public void ResetMistakes() => CurrentLevelProgressData.Mistakes = 0;

		public async UniTask SaveCurrentLevelProgressDataAsync()
		{
			CurrentLevelProgressData ??= new ThemeLevelProgressData();

			await _currentLevelProgressDataProvider.SaveCurrentLevelProgressAsync(CurrentLevelProgressData,
				_currentLanguage);
		}
	}
}
