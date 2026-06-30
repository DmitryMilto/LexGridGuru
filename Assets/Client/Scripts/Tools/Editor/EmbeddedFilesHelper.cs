using System;
using System.IO;
using Client.DataManger.AppDataProvider;
using Client.Protobuf;
using Cysharp.Threading.Tasks;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Modules.Core;
using Severex.Core.Editor.Tools;
using Severex.Core.Tools;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace Client.Tools.Editor
{
    public static class EmbeddedFilesHelper
    {
        [MenuItem("Tools/Update/Embedded Files")]
        public static void UpdateEmbeddedFiles()
        {
            UpdateLevelsList().Forget();

            AssetDatabase.SaveAssets();

            Debug.Log($"[Embedded] Embedded files updated!");
        }

        private static async UniTaskVoid UpdateLevelsList()
        {
            var assetPath = Path.Combine("Assets", "ModuleConfigs", "Modules", "CoreConfig.asset");
            var filePaths = AssetDatabase.LoadAssetAtPath<CoreConfig>(assetPath);
            if (filePaths)
            {
                // var serverPath = Path.Combine(filePaths.ServerDefaultUrls[0], LevelsDataProvider.DebugServerLevelsList);
                // var data = BaseEditorTools.GetBytes(serverPath);

                // if (data == null) return;

                // var lastModified = await GetFileLastModified(serverPath);
                // var levelsList = LevelsList.Parser.ParseFrom(data);
                // levelsList.LastUpdate = lastModified;

                var localPath = Path.Combine(Application.streamingAssetsPath, GameConstants.FileName.EMBEDDED_FOLDER,
                    GameConstants.FileName.LEVELS_FOLDER, "library.bin");

                // SaveProtobufAsync(levelsList, localPath, null);
            }
            else
            {
                DDebug.LogError("CoreConfig is null");
            }
        }

        private static bool LoadAndSaveImage(string loadPath, string savePath)
        {
            var data = BaseEditorTools.GetBytes(loadPath);

            if (data == null || data.Length == 0) return false;

            BaseEditorTools.SaveBytes(savePath, data);
            return true;
        }

        private static async UniTask<Timestamp> GetFileLastModified(string url)
        {
            var result = DateTime.MinValue;
            var timeout = 3;

            using var unityWebRequest = UnityWebRequest.Head(url);

            unityWebRequest.timeout = timeout;
            unityWebRequest.SendWebRequest();

            await UniTask.WaitWhile(() => !unityWebRequest.isDone);

            if (unityWebRequest.result != UnityWebRequest.Result.Success)
            {
                return Timestamp.FromDateTime(result);
            }

            var lastModifiedHeader = unityWebRequest.GetResponseHeader("Last-Modified");
            if (string.IsNullOrEmpty(lastModifiedHeader) ||
                !DateTime.TryParse(lastModifiedHeader, out var parsedResult))
            {
                return Timestamp.FromDateTime(result);
            }

            var utcTime = parsedResult.ToUniversalTime();
            return Timestamp.FromDateTime(utcTime);
        }

        private static void SaveProtobufAsync<T>(T obj, string path, Action<bool> onSaved) where T : IMessage
        {
            var tmpPath = path + ".tmp";
            bool result = true;

            try
            {
                using (var fs = new FileStream(tmpPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    obj.WriteTo(fs);
                }
            }
            catch (Exception e)
            {
                DDebug.LogException(e);
                result = false;
            }

            if (result)
            {
                File.Copy(tmpPath, path, true);
                File.Delete(tmpPath);
            }

            onSaved?.Invoke(result);
        }
    }
}