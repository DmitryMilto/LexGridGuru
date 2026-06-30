using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Tutorials
{
	[System.Serializable]
	public class TutorShadowController
	{
		[SerializeField]
		private Image[] _images;

		private float[] _defaultAlphas;

		private Tween _tween;
		private float _visibility;

		public void SetVisible(bool visible, bool doAnim = true, float duration = 0.175f)
		{
			if (_defaultAlphas == null)
			{
				InitDefaultAlphas();
			}
			
			_tween?.Kill();

			if (!doAnim)
			{
				SetVisibility(visible ? 1 : 0);
				return;
			}
			
			_tween = DOVirtual.Float(_visibility, visible ? 1 : 0, duration, SetVisibility);
		}

		private void SetVisibility(float v)
		{
			_visibility = v;
			
			for (var i = 0; i < _images.Length; i++)
			{
				var color = _images[i].color;
				color.a = _visibility * _defaultAlphas[i];
				_images[i].color = color;
			}
		}

		private void InitDefaultAlphas()
		{
			_defaultAlphas = new float[_images.Length];

			for (var i = 0; i < _images.Length; i++)
			{
				_defaultAlphas[i] = _images[i].color.a;
			}
		}
	}
}
