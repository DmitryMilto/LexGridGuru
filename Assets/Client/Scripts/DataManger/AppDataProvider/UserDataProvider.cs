using System.IO;
using Client.Scripts.DataManger.Services;
using Client.Scripts.DataManger.Services.Interfaces;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.DataManager;
using Severex.Core.Localizations;
using Severex.Core.Session;
using Severex.Core.Tools.Extensions;
using UnityEngine;

namespace Client.DataManger.AppDataProvider
{
	/// <summary>
	///     Класс для управления данными пользователя.
	/// </summary>
	[UsedImplicitly]
	public class UserDataProvider
	{
		private const string USER_NAME_FORMAT = "user_{0}";
		public const string USER_FOLDER_NAME = "user";
		private const string CACHED_NAME_FILE_NAME = "cached_user.bin";

		private readonly string _cachePath =
			Path.Combine(DM.PersistentPath, DM.MAIN_FOLDER, GameConstants.FileName.CACHE_FOLDER);
		private readonly ProtobufDataProvider _protobufDataProvider;

		private string _cacheUserPath;

		public UserDataProvider(ProtobufDataProvider protobufDataProvider)
		{
			_protobufDataProvider = protobufDataProvider;
		}

		public async UniTask InitializeAsync()
		{
			await UniTask.WaitWhile(() => !SessionManager.SessionStarted);

			var themesFolderPath = Path.Combine(_cachePath, USER_FOLDER_NAME);
			_cacheUserPath = Path.Combine(themesFolderPath, CACHED_NAME_FILE_NAME);

			DM.InitFolder(themesFolderPath);
		}

		public async UniTask<UserData> LoadUserDataAsync()
		{
			var user = await _protobufDataProvider.LoadCachedProtobufAsync(_cacheUserPath, UserData.Parser);

			return user ?? new UserData();
		}

		public async UniTask SaveUserDataAsync(UserData userData)
		{
			await _protobufDataProvider.SaveCachedProtobufAsync(_cacheUserPath, userData, UserData.Parser);
		}

		public string GetFirstUserName()
		{
			var index = Random.Range(1, 34); // 1..33 включительно
			return string.Format(USER_NAME_FORMAT, index).Translate();;
		}
	}
}
