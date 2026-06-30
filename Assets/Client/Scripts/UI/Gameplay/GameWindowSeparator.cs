using Severex.Core.Tools.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Gameplay
{
	public class GameWindowSeparator : MonoBehaviour
	{
		[SerializeField] private Image _image;
		public Image Image => _image;

		public void EnableA() => _image.SetAlpha(1);
		public void DisableA() => _image.SetAlpha(0);
	}
}
