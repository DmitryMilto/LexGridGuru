using System;
using Client.DataManger.AppDataProvider;
using Client.Localizations;
using Client.Scripts.DataManger.Services.Interfaces;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.DataManager;
using Severex.Core.DataModel;
using Severex.Core.Localizations;
using Severex.Core.Tools;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class UserDataService : IDisposable, ILevelsCompletedDataProvider
	{
		private readonly UserDataProvider _userDataProvider;

		private UserData _userData;

		int ILevelsCompletedDataProvider.LevelsCompleted => CompletedLevelsCount.GetValue() - 1; // Decrease by 1 because 1st is tutorial level
		
		public bool TutorialCompleted
		{
			get => _userData.IsTutorialCompleted;
			set
			{
				_userData.IsTutorialCompleted = value;
				_userDataProvider.SaveUserDataAsync(_userData).Forget();
			}
		}

		public bool IsFirstGameplayTutorialStepCompleted(TutorialType stepType) =>
			_userData.IsFirstGameplayTutorialStepCompleted(stepType);

		public void SetFirstGameplayTutorialStepCompleted(TutorialType stepType, bool value)
		{
			_userData.SetFirstGameplayTutorialStepCompleted(stepType, value);
			_userDataProvider.SaveUserDataAsync(_userData).Forget();
		}

		public TutorialType GetCurrentFirstGameplayTutorialStep() =>
			_userData.GetCurrentFirstGameplayTutorialStep();

		public void SetAllFirstGameplayTutorialStepsCompleted(bool value)
		{
			_userData.SetAllFirstGameplayTutorialStepsCompleted(value);
			_userDataProvider.SaveUserDataAsync(_userData).Forget();
		}

		public bool GreenKeyboardLettersTutorialCompleted
		{
			get => _userData.IsGreenKeyboardLettersTutorialCompleted;
			set
			{
				_userData.IsGreenKeyboardLettersTutorialCompleted = value;
				_userDataProvider.SaveUserDataAsync(_userData).Forget();
			}
		}
		public bool TellEnteringLetterIntroPhraseTutorialCompleted
		{
			get => _userData.IsTellEnteringLetterIntroPhraseTutorialCompleted;
			set
			{
				_userData.IsTellEnteringLetterIntroPhraseTutorialCompleted = value;
				_userDataProvider.SaveUserDataAsync(_userData).Forget();
			}
		}

		public bool UsedHintTutorialCompleted
		{
			get => _userData.IsUsedHintTutorialCompleted;
			set
			{
				_userData.IsUsedHintTutorialCompleted = value;
				_userDataProvider.SaveUserDataAsync(_userData).Forget();
			}
		}

		public bool ExplanationMistakesTutorialCompleted
		{
			get => _userData.IsExplanationMistakesTutorialCompleted;
			set
			{
				_userData.IsExplanationMistakesTutorialCompleted = value;
				_userDataProvider.SaveUserDataAsync(_userData).Forget();
			}
		}

		public string UserName
		{
			get
			{
				if (string.IsNullOrWhiteSpace(_userData.UserName))
				{
					_userData.UserName = _userDataProvider.GetFirstUserName();
					_userDataProvider.SaveUserDataAsync(_userData).Forget();
				}

				return _userData.UserName;
			}
			set
			{
				if (string.IsNullOrWhiteSpace((value))) return;
				_userData.UserName = value;
				_userDataProvider.SaveUserDataAsync(_userData).Forget();
			}
		}

		public string UserId
		{
			get => _userData.UserId;
			set
			{
				_userData.UserId = value;
				SaveUserDataAsync().Forget();
			}
		}

		public ComplexPrefsInt CompletedLevelsCount = new(GameConstants.PlayerPrefsKeys.CompletedLevelsCountKey);
		public ComplexPrefsInt StartedLevelsCount = new(GameConstants.PlayerPrefsKeys.StartedLevelsCountKey);

		public ComplexPrefsInt TotalCompletedGamesCount =
			new(GameConstants.PlayerPrefsKeys.TotalCompletedGamesCountKey);

		public event Action<int> OnCompletedLevelsWasIncreased;

		public UserData UserData => _userData;
		public SystemLanguageSeverex LevelsLanguage => AppLocalization.CurrentLanguage;

		public UserDataService(UserDataProvider userDataProvider)
		{
			_userDataProvider = userDataProvider;
		}

		public async UniTask LoadDataAsync()
		{
			_userData = await _userDataProvider.LoadUserDataAsync();

			DDebug.Log(
				$"[UserDataService] LoadData to language: {AppLocalization.CurrentLanguage} | LevelsLanguage: {LevelsLanguage}");
		}
		
		public void CompletedLevelsCountAdd(int count)
		{
			CompletedLevelsCount.Add(count);
			OnCompletedLevelsWasIncreased?.Invoke(CompletedLevelsCount);
		}

		public async UniTask SaveUserDataAsync()
		{
			await _userDataProvider.SaveUserDataAsync(UserData);
		}

		public void UpdateFontSize(FontSize fontSize)
		{
			_userData.FontSize = fontSize;
		}

		public void Dispose()
		{
			OnCompletedLevelsWasIncreased = null;
		}
	}
}
