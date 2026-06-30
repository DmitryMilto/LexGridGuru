using System;
using Cysharp.Threading.Tasks;
using Severex.Core.DataManager.Provider;
using Severex.Core.Tools;

namespace Client.DataManger.AppDataProvider
{
	public class LastUpdateChecker
	{
#if RT_DEV
		private const string HOST = "db_test";
#else
		private const string HOST = "db";
#endif
		/// <summary>
		/// Получение темы с сохранением прогресса 0 - host, 1 - groupKey, 2 - themeID </summary>
		private const string THEME_LAST_UPDATE_TEMPLATE = "api/v1/theme/{0}/{1}/{2}/lastupdate";
		private readonly JsonDataProvider _jsonDataProvider;

		public LastUpdateChecker(JsonDataProvider jsonDataProvider)
		{
			_jsonDataProvider = jsonDataProvider;
		}

		public async UniTask<DateTime> GetThemeLastUpdate(string path, ServerRequestControl serverRequestControl)
		{
			try
			{
				var data = await _jsonDataProvider.LoadJsonDataFromServer<long>(path, serverRequestControl);

				var result = DateTimeOffset.FromUnixTimeMilliseconds(data).DateTime;

				return result;
			}
			catch (Exception e)
			{
				DDebug.LogError($"Can't parse last upadate date {path}");

				return DateTime.MinValue;
			}
		}
		
		public string GetThemeLastUpdatePath(string groupKey, long themeID)
		{
			var path = string.Format(THEME_LAST_UPDATE_TEMPLATE, HOST, groupKey, themeID);

			return path;
		}
	}
}
