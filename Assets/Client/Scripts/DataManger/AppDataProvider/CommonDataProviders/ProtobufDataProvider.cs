using Cysharp.Threading.Tasks;
using Google.Protobuf;
using Severex.Core.DataManager;
using Severex.Core.DataManager.Order;
using Severex.Core.DataManager.Provider;
using Severex.Core.Tools;

namespace Client.DataManger.AppDataProvider
{
	public class ProtobufDataProvider
	{
		private readonly ServerRequestControlHeadersService _requestControlHeadersService;

		public ProtobufDataProvider(ServerRequestControlHeadersService requestControlHeadersService)
		{
			_requestControlHeadersService = requestControlHeadersService;
		}

		public async UniTask<T> LoadProtobufDataFromServer<T>(string path, MessageParser<T> parser,
															  ServerRequestControl control, int priority = 0)
			where T : IMessage<T>
		{
			T result = default;
			var isDone = false;

			control = _requestControlHeadersService.AddClientHeaders(control);

			void Loaded(T themes)
			{
				result = themes;
				isDone = true;
			}

			DM.OrderTask
			  .GetOrderTaskBuilderProtobuf(OrderTaskProvider.ServersAll, parser, path, priority)
			  .SetServerRequestParams(new ServerRequestParams(path, ServerPathType.AllHosts))
			  .SetServerRequestControl(control)
			  .SetCallback(Loaded)
			  .BuildAndOrder();

			await UniTask.WaitUntil(() => isDone || control is { ShouldCancel: true });

			return result;
		}

		public async UniTask<T> LoadProtobufDataFromServerWithRetryPolicy<T>(string path, MessageParser<T> parser,
																			 ServerRequestControl control)
			where T : IMessage<T>
		{
			T result = default;
			var isDone = false;

			control = _requestControlHeadersService.AddClientHeaders(control);

			void Loaded(T themes)
			{
				result = themes;
				isDone = true;
			}

			bool NeedRestartChecker(T taskResult)
			{
				if (taskResult == null) return false;
				DDebug.LogError($"{path}: Could not load json from server, trying again");

				return true;
			}

			var orderTask = DM.OrderTask
							  .GetOrderTaskBuilderProtobuf(OrderTaskProvider.ServersAll, parser, path)
							  .SetServerRequestParams(new ServerRequestParams(path, ServerPathType.AllHosts))
							  .SetServerRequestControl(control)
							  .SetCallback(Loaded);

			orderTask.SetNeedRestartChecker(NeedRestartChecker);
			orderTask.SetRestartDelays(GameConstants.Retries.DEFAULT);

			orderTask.BuildAndOrder();

			await UniTask.WaitUntil(() => isDone || control is { ShouldCancel: true });

			return result;
		}

		public async UniTask<T> LoadCachedProtobufAsync<T>(string path, MessageParser<T> parser) where T : IMessage<T>
		{
			T result = default;
			var isDone = false;

			void Loaded(T themes)
			{
				result = themes;
				isDone = true;
			}

			DM.OrderTask
			  .GetOrderTaskBuilderProtobuf(OrderTaskProvider.Files, parser, path)
			  .SetCallback(Loaded)
			  .BuildAndOrder();

			await UniTask.WaitUntil(() => isDone);

			return result;
		}

		public async UniTask<bool> SaveCachedProtobufAsync<T>(string path, T data, MessageParser<T> parser)
			where T : class, IMessage<T>
		{
			if (data == null) return false;

			var isDone = false;
			var isSaved = false;

			void Saved(bool saved)
			{
				isSaved = saved;
				isDone = true;
			}

			DM.OrderTask
			  .GetOrderTaskBuilderProtobuf(OrderTaskProvider.Files, parser, path)
			  .SetSaveObj(data)
			  .SetCallback(Saved)
			  .BuildAndOrder();

			await UniTask.WaitUntil(() => isDone);

			return isSaved;
		}
	}
}
