using Severex.Modules.Base;

namespace Client.Loading
{
	public static class ClientLoadingPriorities
	{
		//        public const int BeforeLoadingGameScene = 17 * StepSize;
		public const int CHECK_SUPPORTED_LANGUAGE_BEFORE_LOADING_GAME_SCENE = LoadingPriorities.BeforeLoadingGameScene + 1;
		public const int INIT_LOCAL_DATA_SERVICES_BEFORE_LOADING_GAME_SCENE = LoadingPriorities.BeforeLoadingGameScene + 2;
		public const int INIT_SERVER_DEPENDED_SERVICES_BEFORE_LOADING_GAME_SCENE = LoadingPriorities.BeforeLoadingGameScene + 3;
		public const int INIT_DEEPLINK = LoadingPriorities.BeforeLoadingGameScene + 4;
	}
}
