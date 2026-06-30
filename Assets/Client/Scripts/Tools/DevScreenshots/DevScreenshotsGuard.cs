#if RT_DEV && CHEATS
using System;
using Cysharp.Threading.Tasks;
using Severex.Core.Tools;
using UnityEngine;

namespace Client.Scripts.Tools
{
	public static class DevScreenshotsGuard
	{
		public const float TIMEOUT_SECONDS = 3f;

		public static async UniTask<bool> WaitUntilOrLogErrorAsync(Func<bool> predicate, string targetName,
			string actionName, float timeoutSeconds = TIMEOUT_SECONDS)
		{
			var startTime = Time.realtimeSinceStartup;

			while (Time.realtimeSinceStartup - startTime < timeoutSeconds)
			{
				if (predicate())
					return true;

				await UniTask.DelayFrame(1);
			}

			DDebug.LogError($"[DevScreenshots] {targetName}: {actionName} timeout after {timeoutSeconds:0} seconds");

			return false;
		}

		public static async UniTask<bool> WaitWhileOrLogErrorAsync(Func<bool> predicate, string targetName,
			string actionName, float timeoutSeconds = TIMEOUT_SECONDS)
		{
			return await WaitUntilOrLogErrorAsync(() => !predicate(), targetName, actionName, timeoutSeconds);
		}

		public static async UniTask<bool> RunOrLogErrorAsync(Func<UniTask> actionFactory, string targetName,
			string actionName, float timeoutSeconds = TIMEOUT_SECONDS)
		{
			try
			{
				await actionFactory.Invoke().Timeout(TimeSpan.FromSeconds(timeoutSeconds));

				return true;
			}
			catch (TimeoutException)
			{
				DDebug.LogError($"[DevScreenshots] {targetName}: {actionName} timeout after {timeoutSeconds:0} seconds");

				return false;
			}
			catch (Exception e)
			{
				DDebug.LogError($"[DevScreenshots] {targetName}: {actionName} failed with exception {e}");

				return false;
			}
		}
	}
}
#endif
