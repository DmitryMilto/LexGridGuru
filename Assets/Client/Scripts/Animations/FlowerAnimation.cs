using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Severex.Core.UI.Elements;
using UnityEngine;

namespace Client.Scripts.Animations
{
	public class FlowerAnimation : LoaderAnimation
	{
		[SerializeField] private CanvasGroup[] _petals; // лепестки как CanvasGroup
		[SerializeField] private float _cycleDuration = 1f; // полный цикл
		[SerializeField] private bool _clockwise = true;

		private readonly float[] _alphas = { 1f, 0.7f, 0.6f, 0.5f, 0.4f, 0.3f, 0.2f, 0.1f };
		private CancellationTokenSource _cts;

		private void OnEnable()
		{
			_cts = new CancellationTokenSource();
			AnimateLoop(_cts.Token).Forget();
		}

		public override void Play()
		{
			
		}

		public override void Stop()
		{
			
		}

		private void OnDisable()
		{
			_cts?.Cancel();
			_cts?.Dispose();
		}

		private async UniTaskVoid AnimateLoop(CancellationToken token)
		{
			var count = _petals.Length;
			var stepTime = _cycleDuration / count;

			var offset = 0;
			while (!token.IsCancellationRequested)
			{
				for (var i = 0; i < count; i++)
				{
					var alpha = _alphas[(i + offset + count) % count];
					_petals[i].alpha = alpha;
				}

				if (_clockwise)
					offset = (offset + 1) % count;
				else
					offset = (offset - 1 + count) % count;

				await UniTask.Delay(TimeSpan.FromSeconds(stepTime), cancellationToken: token);
			}
		}
	}
}
