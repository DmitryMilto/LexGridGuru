using System;
using System.Collections.Generic;
using System.IO;
using Client.Scripts.React.Enums;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Newtonsoft.Json;
using Severex.Core.DataManager;
using Severex.Core.Tools;
using Tmtxt.StaticHelpers;
using UnityEngine;

namespace Client.Scripts.React.Data
{
	[UsedImplicitly]
	public class AndroidLocalStorage : IAsyncLocalStorage
	{
#if REACT_LOCAL_STORAGE_MORE_LOGS
		private readonly LocalStorageMoreLogger _moreLogger;

		public AndroidLocalStorage()
		{
			_moreLogger = new LocalStorageMoreLogger(nameof(AndroidLocalStorage));
		}
#endif
		private string GetFullPath(TypeReactFolder folder, string file, bool createFolder = false)
		{
			var path = string.Empty;

			switch (folder)
			{
				case TypeReactFolder.Persist:
					path = ReactConstants.ApplicationReactPath;

					break;
				case TypeReactFolder.Backup:
					path = ReactConstants.ApplicationReactBackupPath;

					break;
				case TypeReactFolder.Data:
					path = ReactConstants.ApplicationReactDataPath;

					break;
			}

			var fullPath = Path.Combine(path, file);

			if (!createFolder) return fullPath;
			var dir = Path.GetDirectoryName(fullPath);
			Directory.CreateDirectory(dir!);

			return fullPath;
		}

		// public async UniTask SaveAsync<T>(TypeReactFolder folder, string file, T data)
		// {
		// 	var pathFile = GetFullPath(folder, file, true);
		// 	var result = await SaveFileAsync(folder, pathFile, data);
		// }

		public async UniTask<T> LoadAsync<T>(TypeReactFolder folder, string file, bool isMoreLog = false)
		{
			var pathFile = GetFullPath(folder, file);

#if REACT_LOCAL_STORAGE_MORE_LOGS
			_moreLogger.AddContext(folder + "/" + file);
			_moreLogger.Step(1, "Start. type=" + typeof(T).Name);
			_moreLogger.Step(2, "Resolved full path: " + pathFile);
			var exists = File.Exists(pathFile);
			var size = exists ? new FileInfo(pathFile).Length : -1;
			_moreLogger.Step(3, "File exists=" + exists + ", size=" + size);
#endif
			var result = await GetFileAsync<T>(folder, pathFile);
#if REACT_LOCAL_STORAGE_MORE_LOGS
			_moreLogger.Step(7, "Result: " + (result == null ? "null" : "not null"));
#endif

			return result;
		}

		private async UniTask<T> GetFileAsync<T>(TypeReactFolder folder, string file)
		{
			switch (folder)
			{
				case TypeReactFolder.Persist:
					return await DM.Files.LoadJsonAsync<T>(file);

				case TypeReactFolder.Data:
				case TypeReactFolder.Backup:
					var fileEncrypted = await DM.Files.LoadStringAsync(file);

					if (fileEncrypted == null)
					{
						DDebug.Log($"[AndroidLocalStorage] GetFileAsync: fileEncrypted is null for file {file}");

						return default;
					}

					var decrypted = AESHelper.DecryptTheme(fileEncrypted);

					if (TryDeserialize(decrypted, out T decryptedObject))
					{
#if REACT_LOCAL_STORAGE_MORE_LOGS
						_moreLogger.Step(6, "Parse status: decrypted=ok, raw=skip");
#endif

						return decryptedObject;
					}

					DDebug.Log(
						$"[AndroidLocalStorage] Failed to deserialize decrypted data. Trying plain JSON fallback for file {file}");

					if (TryDeserialize(fileEncrypted, out T plainObject))
					{
#if REACT_LOCAL_STORAGE_MORE_LOGS
						_moreLogger.Step(6, "Parse status: decrypted=fail, raw=ok");
#endif

						return plainObject;
					}

#if REACT_LOCAL_STORAGE_MORE_LOGS
					_moreLogger.Step(6, "Parse status: decrypted=fail, raw=fail");
#endif

					DDebug.Log(
						$"[AndroidLocalStorage] Failed to deserialize both encrypted and plain JSON for file {file}");

					return default;

				default:
					return default(T);
			}
		}

		private bool TryDeserialize<T>(string json, out T result)
		{
			result = default;

			if (string.IsNullOrWhiteSpace(json))
			{
				return false;
			}

			try
			{
				result = JsonConvert.DeserializeObject<T>(json);

				return !ReferenceEquals(result, null);
			}
			catch (Exception ex)
			{
				Debug.LogException(
					new Exception($"[LocalStorage] JsonConvert.DeserializeObject error:{nameof(T)} - {ex}"));

				return false;
			}
		}

		private async UniTask<bool> SaveFileAsync<T>(TypeReactFolder folder, string path, T data)
		{
			switch (folder)
			{
				case TypeReactFolder.Persist:
					var jsonData = JsonConvert.SerializeObject(data, Formatting.Indented);

					return await DM.Files.SaveStringAsync(path, jsonData);

				case TypeReactFolder.Data:
				case TypeReactFolder.Backup:
					var encrypted = JsonConvert.SerializeObject(data);
					var fileEncrypted = AESHelper.EncryptTheme(encrypted);
					var result = await DM.Files.SaveStringAsync(path, fileEncrypted);

					return result;

				default:
					return false;
			}
		}

		public UniTask<bool> ExistsAsync(TypeReactFolder folder, string file) =>
			UniTask.FromResult(File.Exists(GetFullPath(folder, file)));

		public UniTask DeleteAsync(TypeReactFolder folder, string file)
		{
			try
			{
				var path = GetFullPath(folder, file);

				if (File.Exists(path))
					File.Delete(path);
			}
			catch (Exception e)
			{
				DDebug.Log($"[AndroidLocalStorage] DeleteAsync failed: {e}");
			}

			return UniTask.CompletedTask;
		}

		public UniTask<List<string>> GetAllLanguagesBackupAsync()
		{
			var result = new List<string>();

			if (Directory.Exists(ReactConstants.ApplicationReactDataPath))
			{
				var dirs = Directory.GetDirectories(ReactConstants.ApplicationReactDataPath);

				foreach (var dir in dirs)
				{
					result.Add(Path.GetFileName(dir));
				}
			}

			return UniTask.FromResult(result);
		}
	}
}
