using System.IO;
using Cysharp.Threading.Tasks;
using Google.Protobuf;
using JetBrains.Annotations;
using Severex.Core.DataManager;
using Severex.Core.Localizations;

namespace Client.DataManger.AppDataProvider
{
	[UsedImplicitly]
	public class LeaderboardDataProvider : LocalizedProtobufDataProviderBase<LeaderBoardDataProgress>
	{
		private const string LEADERBOARD_PROGRESS_PATH_TEMPLATE = "leaderboard_{0}.bin";

		protected override MessageParser<LeaderBoardDataProgress> Parser => LeaderBoardDataProgress.Parser;

		public LeaderboardDataProvider(ProtobufDataProvider protobufDataProvider) : base(
			protobufDataProvider,
			Path.Combine(DM.PersistentPath, DM.MAIN_FOLDER, GameConstants.FileName.SAVES_FOLDER,
				GameConstants.FileName.PROGRESS_SAVE_FOLDER),
			LEADERBOARD_PROGRESS_PATH_TEMPLATE)
		{
		}

		public UniTask<LeaderBoardDataProgress> LoadLeaderboardAsync(SystemLanguageSeverex language) =>
			LoadLocalizedAsync(language);

		public UniTask SaveLeaderboardAsync(LeaderBoardDataProgress progress, SystemLanguageSeverex language) =>
			SaveLocalizedAsync(progress, language);

		public string GetLeaderboardSavePath(SystemLanguageSeverex language) =>
			GetLocalizedPath(language);
	}
}
