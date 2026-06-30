using System;
using JetBrains.Annotations;
using Severex.Core.DataModel.PlayerPrefs;

namespace Severex.RateUs
{
	[UsedImplicitly, Serializable]
	public class RateUsDataModel : APlayerPrefsDataModel
	{
		public bool RateUsSubmitted;
		
		public void SetRateUsSubmitted()
		{
			RateUsSubmitted = true;
			Save();
		}
	}
}
