using System.IO;
using Cysharp.Threading.Tasks;
using Google.Protobuf;
using Severex.Core.DataManager;
using Severex.Core.Localizations;

namespace Client.DataManger.AppDataProvider
{
	/// <summary>
	///     Класс для управления прогрессом игрока.
	/// </summary>
	public class ProgressDataProvider : LocalizedProtobufDataProviderBase<ProgressData>, IDataProvider
	{
		private const string THEME_PROGRESS_PATH_TEMPLATE = "progress_{0}.bin";
		private readonly string _savesPath;

		protected override MessageParser<ProgressData> Parser => ProgressData.Parser;

		public ProgressDataProvider(ProtobufDataProvider protobufDataProvider) : base(
			protobufDataProvider,
			Path.Combine(DM.PersistentPath, DM.MAIN_FOLDER, GameConstants.FileName.SAVES_FOLDER,
				GameConstants.FileName.PROGRESS_SAVE_FOLDER),
			THEME_PROGRESS_PATH_TEMPLATE)
		{
			_savesPath = Path.Combine(DM.PersistentPath, DM.MAIN_FOLDER, GameConstants.FileName.SAVES_FOLDER);
		}

		public void InitializeFolders()
		{
			DM.InitFolder(_savesPath);
			InitializeFolder();
		}
		
		public UniTask<ProgressData> LoadProgressAsync(SystemLanguageSeverex language) => LoadLocalizedAsync(language);

		public UniTask SaveProgressAsync(ProgressData progress, SystemLanguageSeverex language) =>
			SaveLocalizedAsync(progress, language);

		public string GetProgressSavePath(SystemLanguageSeverex language) =>
			GetLocalizedPath(language);
		
		public void RemoveProgress(long levelId) { }
	}
}
