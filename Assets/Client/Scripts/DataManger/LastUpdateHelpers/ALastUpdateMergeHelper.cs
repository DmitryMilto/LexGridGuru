using System;
using System.Collections.Generic;
using System.Linq;
using Client.DataManger.AppDataProvider;
using Client.Protobuf;
using Cysharp.Threading.Tasks;
using Severex.Core.DataManager.Provider;
using Severex.Core.Localizations;

namespace Client.Scripts.DataManger
{
	public abstract class ALastUpdateMergeHelper<T>
	{
		protected string GroupKey;
		protected readonly LevelsDataProvider LevelsDataProvider;
		protected SystemLanguageSeverex CurrentLanguage;
		protected readonly Dictionary<long, string> ServerRequestPaths = new();

		protected ALastUpdateMergeHelper(LevelsDataProvider levelsDataProvider)
		{
			LevelsDataProvider = levelsDataProvider;
		}

		protected void RemoveAndCancelDuplicateIfRequired(long key, string path)
		{
			if (ServerRequestPaths.TryAdd(key, path)) return;

			LevelsDataProvider.StopLoadingJsonForServersAll(ServerRequestPaths[key]);

			ServerRequestPaths.Remove(key);

			ServerRequestPaths.Add(key, path);
		}

		public void UpdateParams(SystemLanguageSeverex currentLanguage, string groupKey)
		{
			CurrentLanguage = currentLanguage;
			GroupKey = groupKey;
		}

		public void CancelLoading()
		{
			if (ServerRequestPaths.Count == 0) return;

			foreach (var kvp in ServerRequestPaths)
			{
				var req = ServerRequestPaths[kvp.Key];

				if (req != null) LevelsDataProvider.StopLoadingJsonForServersAll(req);
			}

			ServerRequestPaths.Clear();
		}
	}
}
