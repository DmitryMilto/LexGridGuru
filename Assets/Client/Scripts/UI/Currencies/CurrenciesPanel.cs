using UnityEngine;

namespace Client.UI
{
	public class CurrenciesPanel : MonoBehaviour
	{
		[SerializeField] private CoinsPanel _coinsPanel;
		[SerializeField] private LivesCurrencyPanel _livesCurrencyPanel;

		public void OnActivate()
		{
			_coinsPanel?.OnActivate();
			_livesCurrencyPanel?.OnActivate();
		}

		public void OnDeactivate()
		{
			_coinsPanel?.OnDeactivate();
			_livesCurrencyPanel?.OnDeactivate();
		}
	}
}
