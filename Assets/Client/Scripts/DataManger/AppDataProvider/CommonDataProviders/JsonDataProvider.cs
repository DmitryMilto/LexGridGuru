using System;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Severex.Core.DataManager;
using Severex.Core.DataManager.Order;
using Severex.Core.DataManager.Provider;
using Severex.Core.Tools;
using Tmtxt.StaticHelpers;

namespace Client.DataManger.AppDataProvider
{
	public class JsonDataProvider
	{
		private readonly ServerRequestControlHeadersService _requestControlHeadersService;

		public JsonDataProvider(ServerRequestControlHeadersService requestControlHeadersService)
		{
			_requestControlHeadersService = requestControlHeadersService;
		}

		public async UniTask<TJsonData> LoadJsonDataFromServer<TJsonData>(
			string path, ServerRequestControl serverRequestControl, int priority = 0)
		{
			var isDone = false;
			string cryptedResult = null;

			serverRequestControl = _requestControlHeadersService.AddClientHeaders(serverRequestControl);

			DM.OrderTask
			  .GetOrderTaskBuilder<string>(OrderTaskProvider.ServersAll, OrderTaskResultDataType.String, path, priority)
			  .SetServerRequestParams(new ServerRequestParams(path, ServerPathType.AllHosts))
			  .SetServerRequestControl(serverRequestControl)
			  .SetCallback(loaded =>
			  {
				  if (loaded != null) cryptedResult = loaded;

				  isDone = true;
			  })
			  .BuildAndOrder();

			await UniTask.WaitUntil(() => isDone);

			if (string.IsNullOrEmpty(cryptedResult)) return default;

			var decryptedJson = AESHelper.DecryptTheme(cryptedResult);

			if (string.IsNullOrEmpty(decryptedJson)) return default;
			var deserializeObject = JsonConvert.DeserializeObject<TJsonData>(decryptedJson);

			return deserializeObject;
		}

		public async UniTask<TJsonData> LoadJsonDataFromServerWithRetryPolicy<TJsonData>(
			string path, ServerRequestControl serverRequestControl)
		{
			var isDone = false;
			string cryptedResult = null;

			void Loaded(string result)
			{
				if (result != null) cryptedResult = result;
				isDone = true;
			}

			bool NeedRestartChecker(string taskResult)
			{
				if (!string.IsNullOrEmpty(taskResult)) return false;
				DDebug.LogError($"{path}: Could not load json from server, trying again");

				return true;
			}

			serverRequestControl = _requestControlHeadersService.AddClientHeaders(serverRequestControl);

			var orderTask = DM.OrderTask
							  .GetOrderTaskBuilder<string>(OrderTaskProvider.ServersAll, OrderTaskResultDataType.String,
								  path)
							  .SetServerRequestParams(new ServerRequestParams(path, ServerPathType.AllHosts))
							  .SetServerRequestControl(serverRequestControl)
							  .SetCallback(Loaded);

			orderTask.SetNeedRestartChecker(NeedRestartChecker);
			orderTask.SetRestartDelays(GameConstants.Retries.DEFAULT);

			orderTask.BuildAndOrder();

			await UniTask.WaitUntil(() => isDone || serverRequestControl is { ShouldCancel: true });

			if (string.IsNullOrEmpty(cryptedResult)) return default;

			try
			{
				var decryptedJson = AESHelper.DecryptTheme(cryptedResult);

				if (string.IsNullOrEmpty(decryptedJson)) return default;
				var deserializeObject = JsonConvert.DeserializeObject<TJsonData>(decryptedJson);

				return deserializeObject;
			}
			catch (Exception e)
			{
				DDebug.LogError("[JsonDataProvider] Exception during JSON deserialization: " + e);

				return default;
			}
		}

		public void StopJsonTasksForServersAll(string path) => DM.OrderTask.CancelTask<string>(OrderTaskProvider.ServersAll, path);
	}
}
