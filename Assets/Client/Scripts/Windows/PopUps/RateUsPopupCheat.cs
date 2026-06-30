using System;
using Severex.Core.Windows;

namespace Client.Scripts.Game
{
	public class RateUsPopupCheat : BaseWindowAnimatedMultiple
	{
		public event Action OnDestroyed;

		private void OnDestroy()
		{
			OnDestroyed?.Invoke();
			OnDestroyed = null;
		}
	}
}
