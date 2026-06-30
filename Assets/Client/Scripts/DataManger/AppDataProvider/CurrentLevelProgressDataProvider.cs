using System.IO;
using Cysharp.Threading.Tasks;
using Google.Protobuf;
using JetBrains.Annotations;
using Severex.Core.DataManager;
using Severex.Core.Localizations;

namespace Client.DataManger.AppDataProvider
{
	[UsedImplicitly]
	public class CurrentLevelProgressDataProvider : LocalizedProtobufDataProviderBase<ThemeLevelProgressData>
	{
		private const string CURRENT_LEVEL_PROGRESS_PATH_TEMPLATE = "current_level_progress_{0}.bin";

		protected override MessageParser<ThemeLevelProgressData> Parser => ThemeLevelProgressData.Parser;
		protected override ThemeLevelProgressData GetDefaultDataForNullSave() => new();

		public CurrentLevelProgressDataProvider(ProtobufDataProvider protobufDataProvider) : base(
			protobufDataProvider,
			Path.Combine(DM.PersistentPath, DM.MAIN_FOLDER, GameConstants.FileName.SAVES_FOLDER,
				GameConstants.FileName.PROGRESS_SAVE_FOLDER),
			CURRENT_LEVEL_PROGRESS_PATH_TEMPLATE)
		{
		}

		public UniTask<ThemeLevelProgressData> LoadCurrentLevelProgressAsync(SystemLanguageSeverex language) =>
			LoadLocalizedAsync(language);

		public UniTask SaveCurrentLevelProgressAsync(ThemeLevelProgressData progress,
														 SystemLanguageSeverex language) =>
			SaveLocalizedAsync(progress, language);

		public string GetCurrentLevelProgressSavePath(SystemLanguageSeverex language) =>
			GetLocalizedPath(language);
	}
}
