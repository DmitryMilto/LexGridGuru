using System.Threading;
using UnityEngine;
using DG.Tweening;
using Cysharp.Threading.Tasks;
using UnityEngine.UI;

namespace TMPro
{
	[AddComponentMenu("UI/TextMeshPro - Text (UI + Animation)", 12)]
	public class TextMeshProUGUIWithAnimation : TextMeshProUGUI
	{
		/// <summary>
		/// Плавная замена текста через fade
		/// </summary>
		public async UniTask SetTextFadeAsync(string newText, CancellationToken token, float duration = 0.3f)
		{
			await this.DOFade(0, duration / 2).ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
			text = newText;
			await this.DOFade(1, duration / 2).ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
		}

		/// <summary>
		/// Плавная замена текста через scale bounce
		/// </summary>
		public async UniTask SetTextScaleAsync(string newText, CancellationToken token, float duration = 0.3f)
		{
			await transform.DOScale(0, duration).SetEase(Ease.InBack)
						   .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);

			text = newText;

			await transform.DOScale(1, duration).SetEase(Ease.OutBack)
						   .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
		}

		/// <summary>
		/// Плавная замена текста с изменением цвета
		/// </summary>
		public async UniTask SetTextColorAsync(string newText, Color color, CancellationToken token,
											   float duration = 0.3f)
		{
			await this.DOColor(color, duration).ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
			text = newText;
			await this.DOColor(Color.white, duration).ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
		}

		/// <summary>
		/// Эффект "печатающей машинки"
		/// </summary>
		public async UniTask SetTextTypingAsync(string newText, CancellationToken token, float duration = 1f)
		{
			text = newText;
			maxVisibleCharacters = 0;

			await DOTween.To(() => maxVisibleCharacters,
				x => maxVisibleCharacters = x,
				newText.Length,
				duration).ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
		}

		/// <summary>
		/// Числовая анимация (например, для счетчиков)
		/// </summary>
		public async UniTask AnimateNumberAsync(int from, int to, CancellationToken token, float duration = 1f,
												string format = "0")
		{
			var value = from;

			await DOTween.To(() => value,
				x =>
				{
					value = x;
					text = value.ToString(format);
				},
				to,
				duration).ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
		}
	}
}
