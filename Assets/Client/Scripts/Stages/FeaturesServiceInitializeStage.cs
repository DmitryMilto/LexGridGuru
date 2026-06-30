using System;
using System.Threading;
using Client.DataManger.AppDataProvider;
using Client.Scripts.DataManager.Services;
using Client.Scripts.DataManger.Services;
using Client.Windows;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Modules.Base;
using UnityEditor;
using SettingsService = Client.Scripts.Game.SettingsService;

namespace Client.Scripts.Stages
{
	[UsedImplicitly]
	public class FeaturesServiceInitializeStage : ILoadingStage
	{
		public string StageName => nameof(FeaturesServiceInitializeStage);
		public int Priority => LoadingPriorities.AfterRemoteInitialized;

		private readonly FeaturesStateService _featuresStateService;

		public FeaturesServiceInitializeStage(FeaturesStateService featuresStateService)
		{
			_featuresStateService = featuresStateService;
		}

		public async UniTask LoadAsync(CancellationToken token)
		{
			ElementSizeHelper.Init();
			_featuresStateService.InitializeAsync();
			_featuresStateService.AddFetchRemoteListeners();
			// await _userDataProvider.InitializeAsync();
			// await _tutorialDataProvider.LoadDataAsync();
		}
	}
}
