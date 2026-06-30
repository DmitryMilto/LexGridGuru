using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements
{
	public class OneHandPanel : MonoBehaviour
	{
		[SerializeField] private Button _backButton;
		[SerializeField] private Button _forwardButton;

		private Button BackButton => _backButton;
		private Button ForwardButton => _forwardButton;

		public void AddListeners(UnityAction forwardAction, UnityAction backAction)
		{
			ForwardButton.onClick.AddListener(forwardAction);
			BackButton.onClick.AddListener(backAction);
		}

		private void OnDestroy()
		{
			BackButton.onClick.RemoveAllListeners();
			ForwardButton.onClick.RemoveAllListeners();
		}
	}
}
