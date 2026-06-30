#if RT_DEV && CHEATS
using System.Collections.Generic;
using Client.Localizations;
using Client.Managers;
using Client.Routing;
using Client.Scripts.DataManger.Services;
using ClientMigration.Scripts;
using Cysharp.Threading.Tasks;
using Severex.Ads;
using Severex.Cheats;
using Severex.Core.Localizations;
using Severex.Core.Windows;

namespace Client.Scripts.Tools
{
	public class ClientDevScreenshots : DevScreenshots
	{
		private readonly AppReloadService _appReloadService;
		private readonly UserDataService _userDataService;
		private readonly ClientAdsController _clientAdsController;

		public ClientDevScreenshots(CheatsWindowController cheatsWindowController,
									AppRouting appRouting,
									WindowsManager windowsManager,
									IEnumerable<IDevScreenshotsProvider> screenshotProviders,
									AppReloadService appReloadService,
									UserDataService userDataService,
									ClientAdsController clientAdsController)
			: base(cheatsWindowController, windowsManager, appRouting, screenshotProviders)
		{
			_appReloadService = appReloadService;
			_userDataService = userDataService;
			_clientAdsController = clientAdsController;
		}

		protected override async UniTask BeforeLanguageChange()
		{
			await base.BeforeLanguageChange();
			
			_clientAdsController.SetCustomStartInterCheckGetter(() => false);
		}

		protected override async UniTask TakeScreenshotsForAllLanguages(IReadOnlyList<IDevScreenshotsProvider> providers)
		{
			await BeginScreenshotSessionAsync();

			try
			{
				await BeforeLanguageChange();
				
				var originalLang = AppLocalization.CurrentLanguage;

				async UniTask<bool> ReinitLanguage(SystemLanguageSeverex lang)
				{
					var reiniting = true;

					void ReinitComplete() => reiniting = false;

					_appReloadService.OnAppReInit += ReinitComplete;
					_appReloadService.ReinitAfterChangeLanguage(lang);

					var isCompleted = await DevScreenshotsGuard.WaitWhileOrLogErrorAsync(
						() => reiniting,
						$"Language {lang}",
						"reinit");

					_appReloadService.OnAppReInit -= ReinitComplete;

					if (!isCompleted)
					{
						return false;
					}

					await UniTask.WaitForSeconds(1f);

					return true;
				}
				
				foreach (var lang in AppLocalization.SUPPORT_LANGUAGES)
				{
					if (!await ReinitLanguage(lang))
						continue;

					if (KeyboardData.LanguageHasDifferentKeyboardTypes(AppLocalization.CurrentLanguage))
					{
						_userDataService.UserData.KeyboardTypes[(int)AppLocalization.CurrentLanguage] = KeyboardType.Qwerty;
					}

					await UniTask.NextFrame();

					await TakeScreenshotsForCurrentLanguageInternal(providers);
				}
				
				await ReinitLanguage(originalLang);
				
				await AfterLanguageChange();
			}
			finally
			{
				await EndScreenshotSessionAsync();
			}
		}
	}
}
#endif
