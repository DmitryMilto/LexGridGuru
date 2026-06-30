using Severex.Modules.Base;
using Severex.Core.Tools.Extensions;
using Severex.RateUs.Analytics;
using VContainer;

namespace Severex.RateUs
{
	public class RateUsModuleInstaller : IModuleInstaller
	{
		private readonly RateUsConfig _config;

		public RateUsModuleInstaller(RateUsConfig config)
		{
			_config = config;
		}

		public void Install(IContainerBuilder builder)
		{
			builder.RegisterInstance(_config);
			builder.RegisterSingleton<RateUsModule>();
			builder.RegisterSingleton<LevelsProvider>();
			builder.RegisterSingleton<RateUsInitRemoteConfigLoadingStage>();
			builder.RegisterSingleton<RateUsAnalytics>();
			builder.RegisterSingleton<RateUsLoadingStage>();
			builder.RegisterSingleton<RateUsDataModel>();
#if RT_DEV && CHEATS
			builder.RegisterSingleton<RateUsCheats>();
#endif
		}
	}
}
