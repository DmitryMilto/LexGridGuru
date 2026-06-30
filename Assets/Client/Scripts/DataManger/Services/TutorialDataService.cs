using System;
using System.Collections.Generic;
using Client.DataManger.AppDataProvider;
using Client.Localizations;
using Client.Protobuf;
using Client.Routing;
using Client.Scripts.Analytics.Services;
using Client.Scripts.DataManger.Services.Interfaces;
using Client.Scripts.Game;
using ClientMigration.Scripts;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Localizations;
using Severex.Core.Tools;
using Severex.Core.Windows;
using UnityEngine;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class TutorialDataService : IGlobalReInitable
	{
		private const int TutorialSlidesCount = 3;

		private readonly Dictionary<SystemLanguageSeverex, string> SymbolByPopup = new()
		{
			{ SystemLanguageSeverex.German, "S" },
			{ SystemLanguageSeverex.English, "E" },
			{ SystemLanguageSeverex.Spanish, "A" },
			{ SystemLanguageSeverex.French, "U" },
			{ SystemLanguageSeverex.Polish, "E" },
			{ SystemLanguageSeverex.Russian, "О" },
		};

		private string _language;
		private ThemeLevel _currentTutorialLevel;
		private GameplayRouting _gameplay;
		private readonly UserDataService _userDataService;
		private readonly CurrentLevelProgressDataService _currentLevelProgressDataService;
		private readonly WindowsManager _windowsManager;
		private readonly WindowsAnalyticsService _windowsAnalyticsService;
		private readonly AssetsDataProvider _assetsDataProvider;
		private bool _isTutorialPopupOpeningOrOpened;

		public bool IsNeededShowGameplayTutorial => !_userDataService?.TutorialCompleted ?? true;

		private List<List<KeyboardLetterData>> Keyboard =>
			!_userDataService.UserData.KeyboardTypes.TryGetValue((int)AppLocalization.CurrentLanguage,
				out var keyboardType)
				? KeyboardData.GetKeyboardSymbols(_language)
				: KeyboardData.GetKeyboardSymbols(_language, keyboardType);

		public TutorialDataService(UserDataService userDataService, GameplayRouting gameplay,
								   CurrentLevelProgressDataService currentLevelProgressDataService,
								   WindowsManager windowsManager,
								   WindowsAnalyticsService windowsAnalyticsService,
								   AssetsDataProvider assetsDataProvider)
		{
			_gameplay = gameplay;
			_userDataService = userDataService;
			_windowsManager = windowsManager;
			_currentLevelProgressDataService = currentLevelProgressDataService;
			_windowsAnalyticsService = windowsAnalyticsService;
			_assetsDataProvider = assetsDataProvider;
		}

		public async UniTask LoadDataAsync()
		{
			GlobalReinitService.AddReinitableEntity(this);

			if (!IsNeededShowGameplayTutorial) return;

			await LoadTutorialLevelAsync();
		}

		public async UniTask ReInit(SystemLanguageSeverex language)
		{
			DDebug.Log($"[TutorialDataService] ReInit for language: {language}");
			await LoadTutorialLevelAsync();
		}

		private async UniTask LoadTutorialLevelAsync()
		{
			_language = AppLocalization.GetCurrentLanguageString();
			_currentTutorialLevel = await _assetsDataProvider.LoadTutorialLevel();
		}

		public void OpenTutorialGameplay()
		{
			var isNewGame = !_currentLevelProgressDataService.WasProgressCurrentLevel();
			_gameplay.StartTutorialGame(isNewGame);
		}

		public void OpenTutorialPopup(string placement)
		{
			if (_isTutorialPopupOpeningOrOpened) return;

			_isTutorialPopupOpeningOrOpened = true;
			OpenTutorialPopupAsync(placement).Forget();
		}

		private async UniTaskVoid OpenTutorialPopupAsync(string placement)
		{
			List<Texture2D> textures = null;
			var popupOpened = false;

			try
			{
				SymbolByPopup.TryGetValue(AppLocalization.CurrentLanguage, out var symbol);

				if (string.IsNullOrEmpty(symbol))
				{
					_isTutorialPopupOpeningOrOpened = false;

					return;
				}

				textures = await LoadPopupTexturesAsync();

				if (textures.Count != TutorialSlidesCount)
				{
					DDebug.LogError(
						$"[TutorialDataService] Tutorial popup expects {TutorialSlidesCount} slides, but loaded {textures.Count}.");

					_isTutorialPopupOpeningOrOpened = false;

					return;
				}

				var popup = _windowsManager.GetWindow<HowToPlayPopover>();

				var dataView = new HowToPlayPopover.ViewData()
				{
					Slides = textures,
					Letter = symbol,
				};

				_windowsAnalyticsService.SendTutorialStart(placement);
				popup.Initialize(dataView);
				popup.OnClosed += ClosePopup;
				_windowsManager.ReplaceCurrent(popup);
				popupOpened = true;

				return;

				void ClosePopup(int lastStep)
				{
					popup.OnClosed -= ClosePopup;
					UnloadPopupTextures(textures);
					_isTutorialPopupOpeningOrOpened = false;
					_windowsAnalyticsService.SendTutorialEnd(placement, lastStep);
				}
			}
			catch (Exception e)
			{
				DDebug.LogException(e);
			}
			finally
			{
				if (!popupOpened)
				{
					UnloadPopupTextures(textures);
					_isTutorialPopupOpeningOrOpened = false;
				}
			}
		}

		private async UniTask<List<Texture2D>> LoadPopupTexturesAsync()
		{
			var languageKey = AppLocalization.GetCurrentLanguageString();
			var textureTasks = new UniTask<Texture2D>[TutorialSlidesCount];

			for (var slideIndex = 0; slideIndex < TutorialSlidesCount; slideIndex++)
			{
				var step = (slideIndex + 1).ToString();
				textureTasks[slideIndex] = _assetsDataProvider.LoadTutorialTextureForPopup(languageKey, step);
			}

			var textures = await UniTask.WhenAll(textureTasks);
			var result = new List<Texture2D>(TutorialSlidesCount);

			foreach (var texture in textures)
			{
				if (texture == null) continue;
				result.Add(texture);
			}

			return result;
		}

		private void UnloadPopupTextures(IEnumerable<Texture2D> textures)
		{
			if (textures == null) return;

			foreach (var texture in textures)
			{
				if (texture == null || string.IsNullOrEmpty(texture.name)) continue;
				_assetsDataProvider.UnloadTexture(texture.name);
			}
		}

#region For Gamaplay

		public ThemeLevel GetCurrentTutorialLevel() => _currentTutorialLevel;
		public TutorialType GetCurrentTutorialStepType() => _userDataService.GetCurrentFirstGameplayTutorialStep();

		public bool IsTutorialStepCompleted(TutorialType stepType) =>
			_userDataService.IsFirstGameplayTutorialStepCompleted(stepType);

		public void SetTutorialStepCompleted(TutorialType stepType, bool value) =>
			_userDataService.SetFirstGameplayTutorialStepCompleted(stepType, value);

		public void SetAllTutorialStepsCompleted(bool value) =>
			_userDataService.SetAllFirstGameplayTutorialStepsCompleted(value);

		/// <summary>
		/// Получает id для буквы/символа.
		/// </summary>
		private int GetIdForChar(string inputChar)
		{
			for (var row = 0; row < Keyboard.Count; row++)
			{
				var rowList = Keyboard[row];

				for (var col = 0; col < rowList.Count; col++)
				{
					var letterData = rowList[col];

					if (string.Equals(letterData.Letter, inputChar, StringComparison.OrdinalIgnoreCase))
					{
						var id = FormatId(row, col);

						return id;
					}
				}
			}

			return -1;
		}

		/// <summary>
		/// Получает id для слова.
		/// </summary>
		public int GetUniqueKeyboardIdsForWord(string letter) => GetIdForChar(letter);

		/// <summary>
		/// Форматирует id:
		/// - Если только row/col → yxx
		/// - Если row/col/symbol → yxxzz
		/// </summary>
		private int FormatId(int row, int col) => row * 100 + col;

#endregion

		public void SetCompletedTutorial(bool value)
		{
			var wasCompleted = _userDataService.TutorialCompleted;
			_userDataService.TutorialCompleted = value;
			SetAllTutorialStepsCompleted(value);

			if (value && !wasCompleted)
				_userDataService.CompletedLevelsCountAdd(1);

			DDebug.Log($"[TutorialDataService] SetCompletedTutorial: {value}");
		}

#if CHEATS
		public void SetCompletedTutorial_Cheat(bool value)
		{
			SetCompletedTutorial(value);
		}
#endif
	}
}
