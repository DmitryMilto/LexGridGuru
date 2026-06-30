#if RT_DEV && CHEATS
using System;
using Cysharp.Threading.Tasks;

namespace Client.Scripts.Tools
{
	public class ScreenshotSettings
	{
		public string DisplayName;
		public string WindowName;
		public Action OpenWindowAction;
		public Func<bool> WaitForReadyCondition;
		public string WaitActionName = "open";
		public float DelayBeforeScreenshot = -1f;
		public Func<IDevScreenshotsExecutor, UniTask> CustomScreenshotAction;
		public Func<IDevScreenshotsExecutor, UniTask> PrepareWindowAction;
		public Func<IDevScreenshotsExecutor, UniTask> AfterScreenshotAction;
	}
}
#endif
