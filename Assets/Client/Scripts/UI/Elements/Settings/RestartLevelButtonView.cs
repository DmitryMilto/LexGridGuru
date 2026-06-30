using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Settings
{
	public class RestartLevelButtonView : MonoBehaviour
	{
		[SerializeField] private Button _button;
		[SerializeField] private GameObject _additionalContentObject;

		public Button Button => _button;

		private void Awake()
		{
			_button ??= GetComponent<Button>();
		}

		public void SetAdditionalContentEnabled(bool isEnabled)
		{
			_additionalContentObject.SetActive(isEnabled);
		}
	}
}
