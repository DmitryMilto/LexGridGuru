using Severex.Core.VContainer;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI
{
	public class CurrencyItemPanel : MonoBehaviour, IAutoInjectable
	{
		[SerializeField] protected string _placement;
		[SerializeField] protected Button _button;
		[SerializeField] protected TextMeshProUGUI _text;

		protected virtual void Start()
		{
			_button.onClick.AddListener(OnClick);
		}

		protected virtual void OnClick() { }

		public virtual void OnActivate()
		{
			UpdateView();
		}

		public virtual void UpdateView() { }

		public virtual void OnDeactivate() { }
	}
}
