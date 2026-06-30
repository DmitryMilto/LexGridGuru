using Client.Scripts.Gameplay.Mistakes;
using Client.Scripts.Windows.Popovers;
using ClientMigration.Scripts.UI.Elements;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI.Elements.TopPanels
{
	[RequireComponent(typeof(CanvasGroup))]
	public class GameTopPanel : ATopPanel
	{
		[SerializeField] private Button _backButton;
		[SerializeField] private MistakeWidget _mistakeWidget;
		[SerializeField] private LivesCurrencyPanel _livesCurrencyPanel;
		[SerializeField] private ForwardedWidgetsProxy _livesWidgetsToFront;

		public MistakeWidget MistakeWidget => _mistakeWidget;
		public Button BackButton => _backButton;
		public LivesCurrencyPanel LivesCurrencyPanel => _livesCurrencyPanel;
		public ForwardedWidgetsProxy LivesWidgets => _livesWidgetsToFront;

		protected override void RemoveAllListeners()
		{
			KillAnimations();
			base.RemoveAllListeners();
			_backButton?.onClick.RemoveAllListeners();
		}

		private void KillAnimations()
		{
			CanvasGroup?.DOKill();
			ContainerRectTransform?.DOKill();
		}
	}
}
