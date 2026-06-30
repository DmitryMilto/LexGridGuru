using Severex.Modules.Base;
using UnityEngine;

namespace Severex.RateUs
{
    [CreateAssetMenu(fileName = "RateUsConfig", menuName = "Severex/Modules/RateUsConfig")]
    public class RateUsConfig : AModuleConfig
	{
		public int DefaultLevelsValue = 10;
		public int DefaultRepeatIntervalValue = 20;
		
        public override IModuleInstaller GetModuleInstaller() => new RateUsModuleInstaller(this);
    }
}