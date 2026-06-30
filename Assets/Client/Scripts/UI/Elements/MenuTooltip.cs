using System;
using System.Collections.Generic;
using System.Threading;
using Client;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Audio;
using Severex.Core.UI.Elements.Tooltip;
using Severex.Core.UI.Elements.Tooltip.Data;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace ClientMigration.Scripts.UI.Elements
{
	public class MenuTooltip : KitTooltipStatic
	{
		[SerializeField] private Button _closeButton;

		[SerializeField] private Image _infoIcon;

		private Sequence _sequence;
		
		public event Action OnPlayClickSound;

		public void InitClose()
		{
			_closeButton.onClick.AddListener(CloseWithSound);
		}

		public async UniTask ShowAsync<T>(KitTooltipDynamicData<T> data, CancellationToken token = default)
			where T : Component
		{
			_sequence?.Kill();
			Show(data);

			_sequence = DOTween.Sequence();

			_sequence
				.AppendInterval(8f)
				.AppendCallback(CLose);

			await _sequence.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
		}

		private void CLose()
		{
			_sequence?.Kill();
			gameObject.SetActive(false);
			_closeButton.onClick.RemoveAllListeners();
		}
		private void CloseWithSound()
		{
			OnPlayClickSound?.Invoke();
			CLose();
		}

		private void OnDestroy()
		{
			OnPlayClickSound = null;
		}
	}
}
