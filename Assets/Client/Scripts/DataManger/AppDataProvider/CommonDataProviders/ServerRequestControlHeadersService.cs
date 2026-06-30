using System.Collections.Generic;
using JetBrains.Annotations;
using Severex.Core.DataManager.Provider;
using Severex.Core.Session;
using Severex.Crashlytics;

namespace Client.DataManger.AppDataProvider
{
	[UsedImplicitly]
	public class ServerRequestControlHeadersService
	{
		private const string UserIdKey = "X-Client-Id";
		private const string SessionIdKey = "X-Session-Id";

		public ServerRequestControl AddClientHeaders(ServerRequestControl requestControl)
		{
			requestControl ??= new ServerRequestControl();
			requestControl.HeaderParams ??= new Dictionary<string, string>();
			requestControl.HeaderParams[UserIdKey] = CrashlyticsManager.GetDefaultUserId();
			requestControl.HeaderParams[SessionIdKey] = SessionManager.SessionID;

			return requestControl;
		}
	}
}
