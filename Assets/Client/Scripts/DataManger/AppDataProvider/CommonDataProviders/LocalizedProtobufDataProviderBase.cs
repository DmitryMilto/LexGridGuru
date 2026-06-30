using System.IO;
using Cysharp.Threading.Tasks;
using Google.Protobuf;
using Severex.Core.DataManager;
using Severex.Core.Localizations;

namespace Client.DataManger.AppDataProvider
{
	public abstract class LocalizedProtobufDataProviderBase<T>
		where T : class, IMessage<T>
	{
		private readonly string _folderPath;
		private readonly string _pathTemplate;
		private readonly ProtobufDataProvider _protobufDataProvider;

		protected abstract MessageParser<T> Parser { get; }
		protected virtual bool DeleteFileOnNullSave => false;
		protected virtual T GetDefaultDataForNullSave() => default;

		protected LocalizedProtobufDataProviderBase(ProtobufDataProvider protobufDataProvider, string folderPath,
			string fileNameTemplate)
		{
			_protobufDataProvider = protobufDataProvider;
			_folderPath = folderPath;
			_pathTemplate = Path.Combine(folderPath, fileNameTemplate);
		}

		public void InitializeFolder() => DM.InitFolder(_folderPath);

		protected string GetLocalizedPath(SystemLanguageSeverex language) =>
			string.Format(_pathTemplate, language);

		protected UniTask<T> LoadLocalizedAsync(SystemLanguageSeverex language) =>
			_protobufDataProvider.LoadCachedProtobufAsync(GetLocalizedPath(language), Parser);

		protected async UniTask SaveLocalizedAsync(T data, SystemLanguageSeverex language)
		{
			var path = GetLocalizedPath(language);

			if (data == null && DeleteFileOnNullSave)
			{
				if (File.Exists(path))
					File.Delete(path);

				return;
			}

			var dataToSave = data ?? GetDefaultDataForNullSave();

			if (dataToSave == null) throw new System.ArgumentNullException(nameof(data));

			await _protobufDataProvider.SaveCachedProtobufAsync(path, dataToSave, Parser);
		}
	}
}
