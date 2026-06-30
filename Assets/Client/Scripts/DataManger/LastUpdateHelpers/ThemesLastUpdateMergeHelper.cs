using System;
using Client.DataManger.AppDataProvider;
using Client.Protobuf;
using Cysharp.Threading.Tasks;
using Severex.Core.DataManager.Provider;

namespace Client.Scripts.DataManger
{
	public class ThemesLastUpdateMergeHelper : ALastUpdateMergeHelper<ThemeData>
	{
		public ThemesLastUpdateMergeHelper(LevelsDataProvider levelsDataProvider) : base(levelsDataProvider)
		{
		}

		public event Action<ThemeData> OnUpdateItem;
		public event Action<ThemeData> OnSolutionWasChangedInCurrentLevel;
		public event Action<ThemeData> OnQuestionWasChangedInCurrentLevel;

		private async UniTask<DateTime>
			GetLevelLastUpdateFromServerAsync(string path, ServerRequestControl serverRequestControl) =>
			await LevelsDataProvider.GetThemeLastUpdateFromServerAsync(path, serverRequestControl);

		private async UniTask<ThemeData>
			GetLevelFromServerAsync(string path, string groupKey, ServerRequestControl serverRequestControl)
		{
			return await LevelsDataProvider.LoadThemeFromServerAsync(path, groupKey, serverRequestControl);
		}

		public async UniTask<bool> CheckThemeLastUpdate(ThemeData cached) => await CheckLastUpdate(cached);

		public void CheckInProcessThemeLevelChanges(ThemeData oldData, ThemeData newData, int currentLevelIndex) =>
			CheckInProcessLevelChanges(oldData, newData, currentLevelIndex);

		private async UniTask<bool> CheckLastUpdate(ThemeData cached)
		{
			if (ServerRequestPaths.ContainsKey(cached.Key)) return false;
			var request = new ServerRequestControl();
			var path = LevelsDataProvider.GetThemeLastUpdatePath(GroupKey, cached.Key);
			RemoveAndCancelDuplicateIfRequired(cached.Key, path);

			var lastUpdate = await GetLevelLastUpdateFromServerAsync(path, request);
			ServerRequestPaths.Remove(cached.Key);

			if (request.ShouldCancel || lastUpdate <= cached.LastUpdate.ToDateTime())
				return false;

			request = new ServerRequestControl();
			path = LevelsDataProvider.GetPathForUniqueTheme(GroupKey, cached.Key);
			RemoveAndCancelDuplicateIfRequired(cached.Key, path);

			var serverTheme = await GetLevelFromServerAsync(path, GroupKey, request);

			ServerRequestPaths.Remove(cached.Key);

			if (request.ShouldCancel || serverTheme == null ||
				serverTheme.LastUpdate.ToDateTime() <= cached.LastUpdate.ToDateTime())
				return false;

			OnUpdateItem?.Invoke(serverTheme);

			return true;
		}

		private void CheckInProcessLevelChanges(ThemeData oldData, ThemeData newData, int currentLevelIndex)
		{
			if (oldData.Levels.Count != newData.Levels.Count)
				return;

			for (var i = 0; i < newData.Levels.Count; i++)
			{
				var oldLevels = oldData.Levels[i].Words;
				var newLevels = newData.Levels[i].Words;

				if (newLevels.Count != oldLevels.Count) return;

				if (oldData.Levels[i].Solution != newData.Levels[i].Solution && i == currentLevelIndex)
				{
					OnSolutionWasChangedInCurrentLevel?.Invoke(newData);

					continue;
				}

				for (var j = 0; j < newLevels.Count; j++)
				{
					if (newLevels[j].Question == oldLevels[j].Question || i != currentLevelIndex) continue;
					OnQuestionWasChangedInCurrentLevel?.Invoke(newData);
				}
			}
		}
	}
}
