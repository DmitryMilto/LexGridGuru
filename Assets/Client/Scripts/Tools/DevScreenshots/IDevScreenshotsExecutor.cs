#if RT_DEV && CHEATS
using Cysharp.Threading.Tasks;

namespace Client.Scripts.Tools
{
	public interface IDevScreenshotsExecutor
	{
		UniTask TakeAndSaveScreenshot(string fileNamePrefix);
	}
}
#endif
