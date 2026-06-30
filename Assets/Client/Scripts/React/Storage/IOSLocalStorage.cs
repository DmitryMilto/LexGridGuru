using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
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
	public class IOSLocalStorage : IAsyncLocalStorage
	{
#if REACT_LOCAL_STORAGE_MORE_LOGS
		private readonly LocalStorageMoreLogger _moreLogger;
#endif
		private readonly string _manifestPath;

		private const int MaxManifestValueSize = 1024; // Максимальный размер значения в манифесте

		// Кеш манифеста
		private Dictionary<string, string> _manifestCache;
		private bool _manifestCacheLoaded;

		// Словарь для кеширования ключей с null-значениями: ключ -> MD5
		private readonly Dictionary<string, string> _externalPersists = new();
		private bool _externalPersistsCacheLoaded;

		public IOSLocalStorage()
		{
			_manifestPath = Path.Combine(ReactConstants.ApplicationReactPath, "manifest.json");
#if REACT_LOCAL_STORAGE_MORE_LOGS
			_moreLogger = new LocalStorageMoreLogger(nameof(IOSLocalStorage));
#endif
		}

		/// <summary>
		/// Инициализирует кеш внешних persist-файлов (ключи с null в манифесте)
		/// </summary>
		private async UniTask InitializeExternalPersistsCacheAsync()
		{
			if (_externalPersistsCacheLoaded)
			{
				return;
			}

			var manifest = await LoadManifestAsync();

			foreach (var kvp in manifest)
			{
				if (string.IsNullOrEmpty(kvp.Value) || kvp.Value == "null")
				{
					var hash = GetMD5Hash(kvp.Key);
					_externalPersists[kvp.Key] = hash;
					DDebug.Log($"[IOSLocalStorage] Cached external persist: {kvp.Key} -> {hash}");
				}
			}

			_externalPersistsCacheLoaded = true;
		}

		private string GetFullPath(TypeReactFolder folder, string file, bool createFolder = false)
		{
			var basePath = folder switch
			{
				TypeReactFolder.Persist => ReactConstants.ApplicationReactPath,
				TypeReactFolder.Backup => ReactConstants.ApplicationReactBackupPath,
				TypeReactFolder.Data => ReactConstants.ApplicationReactDataPath,
				_ => string.Empty
			};

			var fullPath = Path.Combine(basePath, file);

			if (createFolder)
			{
				var dir = Path.GetDirectoryName(fullPath);

				if (!string.IsNullOrEmpty(dir))
				{
					Directory.CreateDirectory(dir);
				}
			}

			return fullPath;
		}

		/// <summary>
		/// Вычисляет MD5-хеш строки
		/// </summary>
		private string GetMD5Hash(string input)
		{
			using var md5 = MD5.Create();
			var inputBytes = Encoding.UTF8.GetBytes(input);
			var hashBytes = md5.ComputeHash(inputBytes);

			return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
		}

		/// <summary>
		/// Загружает и кеширует манифест
		/// </summary>
		private async UniTask<Dictionary<string, string>> LoadManifestAsync()
		{
			if (_manifestCacheLoaded && _manifestCache != null)
			{
				return _manifestCache;
			}

			try
			{
				if (!File.Exists(_manifestPath))
				{
					DDebug.Log($"[IOSLocalStorage] Manifest not found: {_manifestPath}");
					_manifestCache = new Dictionary<string, string>();
					_manifestCacheLoaded = true;

					return _manifestCache;
				}

				var manifestJson = await DM.Files.LoadStringAsync(_manifestPath);

				_manifestCache = JsonConvert.DeserializeObject<Dictionary<string, string>>(manifestJson)
								 ?? new Dictionary<string, string>();

				_manifestCacheLoaded = true;

				DDebug.Log($"[IOSLocalStorage] Manifest loaded and cached");

				return _manifestCache;
			}
			catch (Exception ex)
			{
				DDebug.Log($"[IOSLocalStorage] LoadManifestAsync error: {ex}");
				_manifestCache = new Dictionary<string, string>();
				_manifestCacheLoaded = true;

				return _manifestCache;
			}
		}

		public async UniTask SaveAsync<T>(TypeReactFolder folder, string file, T data)
		{
			if (folder == TypeReactFolder.Persist)
			{
				await SaveToManifestAsync(file, data);

				return;
			}

			var path = GetFullPath(folder, file, true);
			await SaveFileAsync(folder, path, data);
		}

		public async UniTask<T> LoadAsync<T>(TypeReactFolder folder, string file, bool isMoreLog = false)
		{
#if REACT_LOCAL_STORAGE_MORE_LOGS
			_moreLogger.AddContext(folder + "/" + file);
			_moreLogger.Step(1, "Start. type=" + typeof(T).Name);
#endif

			if (folder == TypeReactFolder.Persist)
			{
				var persistResult = await LoadFromManifestAsync<T>(file);

				return persistResult;
			}

			var path = GetFullPath(folder, file);
#if REACT_LOCAL_STORAGE_MORE_LOGS
			_moreLogger.Step(2, "Resolved full path: " + path);
			var exists = File.Exists(path);
			var size = exists ? new FileInfo(path).Length : -1;
			_moreLogger.Step(3, "File exists=" + exists + ", size=" + size);
#endif

			var result = await GetFileAsync<T>(folder, path);
#if REACT_LOCAL_STORAGE_MORE_LOGS
			_moreLogger.Step(7, "Result: " + (result == null ? "null" : "not null"));
#endif

			return result;
		}

		private async UniTask<T> GetFileAsync<T>(TypeReactFolder folder, string path)
		{
			switch (folder)
			{
				case TypeReactFolder.Data:
				case TypeReactFolder.Backup:
					var fileEncrypted = await DM.Files.LoadStringAsync(path);

					if (fileEncrypted == null)
					{
						DDebug.Log($"[IOSLocalStorage] GetFileAsync: fileEncrypted is null for file {path}");

						return default;
					}

					var decrypted = AESHelper.DecryptTheme(fileEncrypted);
#if REACT_LOCAL_STORAGE_MORE_LOGS
					_moreLogger.Step(4, "Decrypted length=" + (decrypted?.Length ?? 0));
#endif

					if (TryDeserialize(decrypted, out T decryptedObject))
					{
#if REACT_LOCAL_STORAGE_MORE_LOGS
						_moreLogger.Step(5, "Parse status: decrypted=ok, raw=skip");
#endif

						return decryptedObject;
					}

					DDebug.Log(
						$"[IOSLocalStorage] Failed to deserialize decrypted data. Trying plain JSON fallback for file {path}");

					if (TryDeserialize(fileEncrypted, out T plainObject))
					{
#if REACT_LOCAL_STORAGE_MORE_LOGS
						_moreLogger.Step(6, "Parse status: decrypted=fail, raw=ok");
#endif

						DDebug.Log($"[IOSLocalStorage] Plain JSON fallback succeeded for file {path}");

						return plainObject;
					}

#if REACT_LOCAL_STORAGE_MORE_LOGS
					_moreLogger.Step(6, "Parse status: decrypted=fail, raw=fail");
#endif

					DDebug.Log(
						$"[IOSLocalStorage] Failed to deserialize both encrypted and plain JSON for file {path}");

					return default;

				default:
					return default;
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
				case TypeReactFolder.Data:
				case TypeReactFolder.Backup:
					var encrypted = JsonConvert.SerializeObject(data);
					var fileEncrypted = AESHelper.EncryptTheme(encrypted);

					return await DM.Files.SaveStringAsync(path, fileEncrypted);

				default:
					return false;
			}
		}

		/// <summary>
		/// Загружает данные из manifest.json по ключу
		/// </summary>
		private async UniTask<T> LoadFromManifestAsync<T>(string key)
		{
			try
			{
				await InitializeExternalPersistsCacheAsync();

				if (_externalPersists.TryGetValue(key, out var cachedHash))
				{
					DDebug.Log($"[IOSLocalStorage] Loading from cached external file: {key} -> {cachedHash}");
					var pathFile = GetFullPath(TypeReactFolder.Persist, cachedHash);

					if (File.Exists(pathFile))
					{
						return await DM.Files.LoadJsonAsync<T>(pathFile);
					}

					DDebug.Log($"[IOSLocalStorage] Cached external file not found for key: {key}");

					return default;
				}

				var manifest = await LoadManifestAsync();

				if (manifest.TryGetValue(key, out var valueStr))
				{
					if (string.IsNullOrEmpty(valueStr) || valueStr == "null")
					{
						DDebug.Log($"[IOSLocalStorage] Value is null for key: {key}, loading from external file");

						var hash = GetMD5Hash(key);
						var pathFile = GetFullPath(TypeReactFolder.Persist, hash);

						_externalPersists[key] = hash;

						if (File.Exists(pathFile))
						{
							return await DM.Files.LoadJsonAsync<T>(pathFile);
						}

						DDebug.Log($"[IOSLocalStorage] External file not found for key: {key}");

						return default;
					}

					return JsonConvert.DeserializeObject<T>(valueStr);
				}

				DDebug.Log($"[IOSLocalStorage] Key not found in manifest: {key}");

				return default;
			}
			catch (Exception ex)
			{
				DDebug.Log($"[IOSLocalStorage] LoadFromManifestAsync error: {ex}");

				return default;
			}
		}

		/// <summary>
		/// Сохраняет данные в manifest.json
		/// </summary>
		private async UniTask<bool> SaveToManifestAsync<T>(string key, T data)
		{
			try
			{
				var manifestDir = Path.GetDirectoryName(_manifestPath);

				if (!string.IsNullOrEmpty(manifestDir) && !Directory.Exists(manifestDir))
				{
					Directory.CreateDirectory(manifestDir);
					DDebug.Log($"[IOSLocalStorage] Created manifest directory: {manifestDir}");
				}

				var manifest = await LoadManifestAsync();
				var manifestChanged = false;

				if (data == null)
				{
					if (!manifest.ContainsKey(key) || manifest[key] != null)
					{
						manifest[key] = null;
						manifestChanged = true;
					}
				}
				else
				{
					// Сериализуем объект в JSON-строку
					var jsonData = JsonConvert.SerializeObject(data);
					var dataSize = Encoding.UTF8.GetByteCount(jsonData);

					if (dataSize > MaxManifestValueSize)
					{
						var hash = GetMD5Hash(key);
						var pathFile = GetFullPath(TypeReactFolder.Persist, hash, true);
						await DM.Files.SaveStringAsync(pathFile, jsonData);

						_externalPersists[key] = hash;

						if (!manifest.ContainsKey(key) || manifest[key] != null)
						{
							manifest[key] = null;
							manifestChanged = true;
						}

						DDebug.Log(
							$"[IOSLocalStorage] SaveToManifestAsync: {key} saved to external file (size: {dataSize} bytes)");
					}
					else
					{
						if (!manifest.ContainsKey(key) || manifest[key] != jsonData)
						{
							manifest[key] = jsonData;
							manifestChanged = true;

							// Удаляем из кеша внешних файлов, если был там
							if (_externalPersists.ContainsKey(key))
							{
								var oldHash = _externalPersists[key];
								var oldPathFile = GetFullPath(TypeReactFolder.Persist, oldHash);

								if (File.Exists(oldPathFile))
								{
									File.Delete(oldPathFile);
									DDebug.Log($"[IOSLocalStorage] Deleted old external file for key: {key}");
								}

								_externalPersists.Remove(key);
							}
						}

						DDebug.Log(
							$"[IOSLocalStorage] SaveToManifestAsync: {key} saved to manifest (size: {dataSize} bytes)");
					}
				}

				if (manifestChanged)
				{
					var updatedJson = JsonConvert.SerializeObject(manifest, Formatting.Indented);
					var result = await DM.Files.SaveStringAsync(_manifestPath, updatedJson);

					if (result)
					{
						DDebug.Log($"[IOSLocalStorage] Manifest saved successfully");
					}

					return result;
				}

				return true;
			}
			catch (Exception ex)
			{
				DDebug.Log($"[IOSLocalStorage] SaveToManifestAsync error: {ex}");

				return false;
			}
		}

		public async UniTask<bool> ExistsAsync(TypeReactFolder folder, string file)
		{
			if (folder == TypeReactFolder.Persist)
			{
				await InitializeExternalPersistsCacheAsync();

				if (_externalPersists.TryGetValue(file, out var hash))
				{
					var path = GetFullPath(folder, hash);

					return File.Exists(path);
				}

				var manifest = await LoadManifestAsync();

				if (manifest.ContainsKey(file))
				{
					if (string.IsNullOrEmpty(manifest[file]) || manifest[file] == "null")
					{
						var md5Hash = GetMD5Hash(file);
						var pathFile = GetFullPath(folder, md5Hash);

						_externalPersists[file] = md5Hash;

						return File.Exists(pathFile);
					}

					return true;
				}

				return false;
			}

			var filePath = GetFullPath(folder, file);

			return File.Exists(filePath);
		}

		public async UniTask DeleteAsync(TypeReactFolder folder, string file)
		{
			try
			{
				if (folder == TypeReactFolder.Persist)
				{
					await InitializeExternalPersistsCacheAsync();

					if (_externalPersists.TryGetValue(file, out var hash))
					{
						var path = GetFullPath(folder, hash);

						if (File.Exists(path))
						{
							File.Delete(path);
							DDebug.Log($"[IOSLocalStorage] Deleted external file: {path}");
						}

						_externalPersists.Remove(file);
					}

					var manifest = await LoadManifestAsync();

					if (manifest.ContainsKey(file))
					{
						manifest.Remove(file);

						var updatedJson = JsonConvert.SerializeObject(manifest, Formatting.Indented);
						await DM.Files.SaveStringAsync(_manifestPath, updatedJson);
						DDebug.Log($"[IOSLocalStorage] Removed key from manifest: {file}");
					}

					return;
				}

				var filePath = GetFullPath(folder, file);

				if (File.Exists(filePath))
				{
					File.Delete(filePath);
					DDebug.Log($"[IOSLocalStorage] Deleted file: {filePath}");
				}
			}
			catch (Exception e)
			{
				DDebug.Log($"[IOSLocalStorage] DeleteAsync failed: {e}");
			}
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
