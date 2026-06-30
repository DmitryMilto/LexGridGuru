using System.Threading;
using Client.Managers;
using Client.Scripts.DataManager.Services;
using Client.Scripts.DataManger.Services;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Modules.Base;
using UnityEngine;

namespace Client.Loading
{
	[UsedImplicitly]
	public class FirstLaunchInitServerDependedServicesStage : InitServerDependedServicesStage
	{
		// Works only at first launch if device language wasn't supported
		public FirstLaunchInitServerDependedServicesStage(ThemesDataService themesDataService,
														  FeaturesStateService featuresStateService,
														  LocalNotificationManager localNotificationManager,
														  ThemeImagesDataService themeImagesDataService,
														  AppReloadService appReloadService) : base(
			themesDataService, featuresStateService, localNotificationManager, themeImagesDataService, appReloadService) { }

		public override int Priority => LoadingPriorities.AfterGameStarted;

		public override async UniTask LoadAsync(CancellationToken token)
		{
			if (CheckSupportedLanguageStage.CHOSEN_ON_THIS_SESSION)
			{
				LoadNotification();
				LoadAsync().Forget();
			}
		}
	}
}
