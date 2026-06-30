using System;
using Client.Localizations;
using Client.Windows;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Localizations;
using Severex.Core.Tools;
using Severex.Core.Windows;
using Severex.RemoteConfig;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class AppReloadService
	{
		private readonly WindowsManager _windowsManager;
		private readonly UserDataService _userDataService;

		public AppReloadService(WindowsManager windowsManager, UserDataService userDataService)
		{
			_windowsManager = windowsManager;
			_userDataService = userDataService;
		}

		public event Action OnAppReInit;
		public event Action OnAppReloadAfterNewSession;
		public event Action OnTutorialReloadBeforeNewSession;
		public event Action OnTutorialReloadAfterNewSession;

		public void SimulateNewSession()
		{
			if (_userDataService.TutorialCompleted)
				SimulateNewSessionAsync().Forget();
			else
				SimulateNewSessionAsyncOnTutorAsync().Forget();
		}

		private async UniTask SimulateNewSessionAsync()
		{
			await UniTask.Yield();
			var window = _windowsManager.Open<LoadingWindow>();
			_windowsManager.CloseAllWindowsFast();
			_windowsManager.CloseAllPopUpsFast();
			await UniTask.Delay(500, cancellationToken: window.GetCancellationTokenOnDestroy());

			_windowsManager.Close<LoadingWindow>();
			RemoteConfigManager.FetchRemote();
			OnAppReloadAfterNewSession?.Invoke();
		}

		private async UniTask SimulateNewSessionAsyncOnTutorAsync()
		{
			await UniTask.Yield();
			var window = _windowsManager.Open<LoadingWindow>();
			OnTutorialReloadBeforeNewSession?.Invoke();
			await UniTask.Delay(500, cancellationToken: window.GetCancellationTokenOnDestroy());

			_windowsManager.Close<LoadingWindow>();
			OnTutorialReloadAfterNewSession?.Invoke();
			RemoteConfigManager.FetchRemote();
		}

		public void ReinitAfterChangeLanguage(SystemLanguageSeverex lang)
		{
			_windowsManager.Open<LoadingWindow>();
			_windowsManager.CloseAllWindowsFast();
			_windowsManager.CloseAllPopUpsFast();
			AppLocalization.CurrentLanguage = lang;
			ReinitAllApp(lang).Forget();
		}

		private async UniTask ReinitAllApp(SystemLanguageSeverex lang)
		{
			var reInitableEntities = GlobalReinitService.ReinitableEntities;

			foreach (var item in reInitableEntities)
			{
				await item.ReInit(lang);
				DDebug.Log("[GlobalReinitService] Reinitialized: " + item.GetType().Name);
			}

			_windowsManager.Close<LoadingWindow>();
			OnAppReInit?.Invoke();
		}
	}
}
