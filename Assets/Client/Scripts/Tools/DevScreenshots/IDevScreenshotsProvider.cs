#if RT_DEV && CHEATS
using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Client.Scripts.Tools
{
	public interface IDevScreenshotsProvider
	{
		string SectionName { get; }
		int Priority { get; }
		Func<IDevScreenshotsExecutor, UniTask> CustomTakeScreenshotsAction { get; }
		IReadOnlyList<ScreenshotSettings> ScreenshotSettings { get; }
	}
}
#endif
