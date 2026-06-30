using System;
using Client.RemoteConfig;
using Client.Scripts.React.Data;
using Client.Scripts.React.Enums;
using Client.Scripts.React.Extensions;
using Client.Scripts.React.Models.PersistFiles;
using Client.Scripts.Tools;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Newtonsoft.Json;
using Severex.Core.Localizations;
using Severex.Core.Tools;
using Severex.RemoteConfig;
using UnityEngine;

namespace Client.Scripts.React.Providers.Migrations
{
	[UsedImplicitly]
	public class MigrationRemoteConfigProvider
	{
		private readonly IAsyncLocalStorage _localStorage;

		public string GetThemesSuburl(SystemLanguageSeverex language)
		{
			return language switch
			{
				SystemLanguageSeverex.English => _themesSuburlEn,
				SystemLanguageSeverex.Spanish => _themesSuburlES,
				SystemLanguageSeverex.French => _themesSuburlFr,
				SystemLanguageSeverex.Portuguese => _themesSuburlPt,
				SystemLanguageSeverex.Russian => _themesSuburlRu,
				SystemLanguageSeverex.Turkish => _themesSuburlTR,
				SystemLanguageSeverex.Italian => _themesSuburlIt,
				SystemLanguageSeverex.German => _themesSuburlDe,
				SystemLanguageSeverex.Polish => _themesSuburlPl,
				SystemLanguageSeverex.Malay => _themesSuburlMS,
				SystemLanguageSeverex.Indonesian => _themesSuburlID,
				SystemLanguageSeverex.Swedish => _themesSuburlSv,
				_ => _themesSuburlEn
			};
		}

		private string _themesSuburlEn;
		private string _themesSuburlES;
		private string _themesSuburlFr;
		private string _themesSuburlPt;
		private string _themesSuburlRu;
		private string _themesSuburlTR;
		private string _themesSuburlIt;
		private string _themesSuburlDe;
		private string _themesSuburlPl;
		private string _themesSuburlMS;
		private string _themesSuburlID;
		private string _themesSuburlSv;

		public MigrationRemoteConfigProvider(IAsyncLocalStorage localStorage)
		{
			_localStorage = localStorage;
		}

		public async UniTask SyncRemoteConfig()
		{
			DDebug.Log($"[MigrationReactToUnityState] Start migration react remote config to unity");

			var file = await _localStorage.LoadAsync<PersistRemoteConfig>(TypeReactFolder.Persist,
						   ReactConstants.Persists.REACT_REMOTE_CONFIG);

			if (file == null)
			{
				DDebug.Log($"[MigrationReactToUnityState] React remote config not found");

				return;
			}

			_themesSuburlEn = ParseGroup(file.ThemesSuburlEn, SystemLanguageSeverex.English);
			_themesSuburlES = ParseGroup(file.ThemesSuburlEs, SystemLanguageSeverex.Spanish);
			_themesSuburlFr = ParseGroup(file.ThemesSuburlFr, SystemLanguageSeverex.French);
			_themesSuburlRu = ParseGroup(file.ThemesSuburlRu, SystemLanguageSeverex.Russian);
			_themesSuburlDe = ParseGroup(file.ThemesSuburlDe, SystemLanguageSeverex.German);
			_themesSuburlPl = ParseGroup(file.ThemesSuburlPl, SystemLanguageSeverex.Polish);

			TryToSetDefault(_themesSuburlEn,"themesSuburlEN",RemoteKey.themesSuburlEN);
			TryToSetDefault(_themesSuburlES,"themesSuburlES",RemoteKey.themesSuburlES);
			TryToSetDefault(_themesSuburlFr,"themesSuburlFR",RemoteKey.themesSuburlFR);
			TryToSetDefault(_themesSuburlRu,"themesSuburlRU",RemoteKey.themesSuburlRU);
			TryToSetDefault(_themesSuburlDe,"themesSuburlDE",RemoteKey.themesSuburlDE);
			TryToSetDefault(_themesSuburlPl,"themesSuburlPL",RemoteKey.themesSuburlPL);
			
			DDebug.Log($"[MigrationReactToUnityState] End migration react remote config to unity");
		}

		private void TryToSetDefault(string group, string groupKey, RemoteKey remoteKey)
		{
			if (string.IsNullOrEmpty(group)) return;
				RemoteInfo._defaults[remoteKey] = new RemoteConfigValue(group, groupKey);
		}
		
		private string ParseGroup(string groupKey, SystemLanguageSeverex language)
		{
			if (string.IsNullOrEmpty(groupKey)) return GetDefaultThemeGroup(language);

			try
			{
				var start = groupKey.IndexOf('/') + 1;
				var end = groupKey.LastIndexOf('/');

				return groupKey.Substring(start, end - start);
			}
			catch (Exception e)
			{
				return GetDefaultThemeGroup(language);
			}
		}

		private string GetDefaultThemeGroup(SystemLanguageSeverex language)
		{
			var defaultThemeGroup = RemoteConfigHelper.GetThemesGroupKey(language);
			return defaultThemeGroup;
		}
	}
}
