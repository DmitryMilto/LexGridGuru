using System;
using System.Collections.Concurrent;
using System.Threading;
using Cysharp.Threading.Tasks;
using Severex.Core.Tools;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Client.Managers
{
    public static class TexturesManager
    {
        // Maximum concurrent loads (configurable as needed)
        private const int MAX_CONCURRENT_LOADS = 2;
        private static readonly SemaphoreSlim _semaphore = new(MAX_CONCURRENT_LOADS);

        // Cache of loaded textures
        private static readonly ConcurrentDictionary<string, ImageTexture> _loadedTextures =
            new(Environment.ProcessorCount, 10);

        // Ongoing load tasks to prevent duplicate loads
        private static readonly ConcurrentDictionary<string, AsyncLazy<Texture2D>> _loadingTasks = new();

        public static bool ContainsTexture(string imageId)
        {
            return !string.IsNullOrEmpty(imageId) && _loadedTextures.ContainsKey(imageId);
        }

        public static Texture2D GetTexture(string imageId, bool increment = false)
        {
            if (!ContainsTexture(imageId)) return null;
            
            if (increment)
            {
                _loadedTextures[imageId].Count++;
            }

            return _loadedTextures[imageId].Texture;
        }

        public static async UniTaskVoid LoadTexture(string key,
            byte[] data,
            TextureFormat format,
            Vector2Int size,
            Action<Texture2D> onLoaded,
            FilterMode filterMode = FilterMode.Bilinear,
            bool isRaw = true,
            CancellationToken cancellationToken = default)
        {
            var texture = await LoadTextureAsync(key, data, format, size, filterMode, isRaw, cancellationToken);
            onLoaded?.Invoke(texture);
        }

        /// <summary>
        /// Asynchronously loads a texture from bytes with concurrency limit and optional cancellation.
        /// </summary>
        public static UniTask<Texture2D> LoadTextureAsync(
            string key,
            byte[] data,
            TextureFormat format,
            Vector2Int size,
            FilterMode filterMode = FilterMode.Bilinear,
            bool isRaw = true,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("[TexturesManager] Key must not be null or empty", nameof(key));

            if (cancellationToken.IsCancellationRequested)
                return UniTask.FromCanceled<Texture2D>(cancellationToken);

            // Return cached texture if available
            if (_loadedTextures.TryGetValue(key, out var cached))
            {
                cached.Count++;
                return UniTask.FromResult(cached.Texture);
            }

            // Get or create an AsyncLazy that will run LoadAndCacheAsync only once
            var lazy = _loadingTasks.GetOrAdd(key, _ =>
                new AsyncLazy<Texture2D>(async () =>
                    await LoadAndCacheAsync(key, data, format, size, filterMode, isRaw, cancellationToken))
            );

            // Return the UniTask from AsyncLazy; it can be awaited any number of times
            return lazy.Task;
        }

        private static async UniTask<Texture2D> LoadAndCacheAsync(
            string key,
            byte[] data,
            TextureFormat format,
            Vector2Int size,
            FilterMode filterMode,
            bool isRaw,
            CancellationToken cancellationToken)
        {
            try
            {
                return await LoadInternalAsync(key, data, format, size, filterMode, isRaw, cancellationToken);
            }
            finally
            {
                _loadingTasks.TryRemove(key, out _);
            }
        }

        private static async UniTask<Texture2D> LoadInternalAsync(
            string key,
            byte[] data,
            TextureFormat format,
            Vector2Int size,
            FilterMode filterMode,
            bool isRaw,
            CancellationToken cancellationToken)
        {
            // Wait for an available slot or cancel
            await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (data == null || data.Length == 0)
                {
                    DDebug.LogWarning($"[TexturesManager] Invalid data for key: {key}");
                    return null;
                }

                // Offload data preparation to thread pool
                var buffer = await UniTask.RunOnThreadPool(
                    () => isRaw ? (byte[])data.Clone() : data, cancellationToken: cancellationToken);

                // Switch back to main thread for Unity object creation
                await UniTask.SwitchToMainThread(cancellationToken);

                cancellationToken.ThrowIfCancellationRequested();

                var texture = new Texture2D(size.x, size.y, format, false)
                {
                    filterMode = filterMode,
                    wrapMode = TextureWrapMode.Clamp,
                    name = key
                };

                try
                {
                    if (isRaw)
                        texture.LoadRawTextureData(buffer);
                    else
                        texture.LoadImage(buffer);
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                    Object.Destroy(texture);
                    return null;
                }

                texture.Apply();

                // Cache result
                var entry = new ImageTexture { Texture = texture, Count = 1 };
                _loadedTextures[key] = entry;
                return texture;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public static void StopLoadingTexture(string key, Action<Texture2D> callback = null)
        {
            if (string.IsNullOrEmpty(key)) return;
            
            _loadingTasks.TryRemove(key, out _);
            callback?.Invoke(null);
        }

        public static void UnloadTexture(string key, bool force = false)
        {
            if (string.IsNullOrEmpty(key) || !_loadedTextures.TryGetValue(key, out var entry))
                return;

            if (--entry.Count > 0 && !force) return;

            Object.Destroy(entry.Texture);
            _loadedTextures.TryRemove(key, out _);
        }

        private class ImageTexture
        {
            public int Count;
            public Texture2D Texture;
        }
    }
}