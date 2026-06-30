using System.IO;
using Cysharp.Threading.Tasks;
using Google.Protobuf;
using JetBrains.Annotations;
using Severex.Core.DataManager;
using Severex.Core.Localizations;

namespace Client.DataManger.AppDataProvider
{
	[UsedImplicitly]
	public class DailyChallengeDataProvider : LocalizedProtobufDataProviderBase<DailyChallengeProgressData>
	{
		private const string DAILY_CHALLENGE_PROGRESS_PATH_TEMPLATE = "daily_challenge_{0}.bin";

		protected override MessageParser<DailyChallengeProgressData> Parser => DailyChallengeProgressData.Parser;
		protected override bool DeleteFileOnNullSave => true;

		public DailyChallengeDataProvider(ProtobufDataProvider protobufDataProvider) : base(
			protobufDataProvider,
			Path.Combine(DM.PersistentPath, DM.MAIN_FOLDER, GameConstants.FileName.SAVES_FOLDER,
				GameConstants.FileName.PROGRESS_SAVE_FOLDER),
			DAILY_CHALLENGE_PROGRESS_PATH_TEMPLATE)
		{
		}

		public UniTask<DailyChallengeProgressData> LoadDailyChallengeAsync(SystemLanguageSeverex language) =>
			LoadLocalizedAsync(language);

		public UniTask SaveDailyChallengeAsync(DailyChallengeProgressData progress,
													 SystemLanguageSeverex language) =>
			SaveLocalizedAsync(progress, language);

		public string GetDailyChallengeSavePath(SystemLanguageSeverex language) =>
			GetLocalizedPath(language);
	}
}
