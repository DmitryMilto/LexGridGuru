using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Spine;
using UnityEngine;

namespace Client.Scripts.Animations
{
	public class FlagsAnimation : MonoBehaviour
	{
		[Header("Spine флаги (оба)")]
		[SerializeField] private SpineAnimator[] _spineFlags;

		[Header("UI контейнеры флагов")]
		[SerializeField] private RectTransform[] _rectTransforms;

		[SerializeField] private CanvasGroup[] _canvasGroups;

		private Vector2[] _originalPos;
		private Vector2[] _startPos;

		private void Awake()
		{
			var count = _rectTransforms.Length;
			_originalPos = new Vector2[count];
			_startPos = new Vector2[count];

			for (var i = 0; i < count; i++)
			{
				_originalPos[i] = _rectTransforms[i].anchoredPosition;
				_startPos[i] = _originalPos[i] + new Vector2(0, 150f);
			}
		}

		public async UniTask ShowAsync(CancellationToken token)
		{
			var tasks = new UniTask[_rectTransforms.Length];

			for (var i = 0; i < _rectTransforms.Length; i++)
			{
				_rectTransforms[i].anchoredPosition = _startPos[i];
				_canvasGroups[i].alpha = 0;
				_rectTransforms[i].gameObject.SetActive(true);

				tasks[i] = DOTween.Sequence()
								  .Append(_rectTransforms[i].DOAnchorPos(_originalPos[i], 0.5f).SetEase(Ease.OutBack))
								  .Join(_canvasGroups[i].DOFade(1, 0.5f).SetEase(Ease.OutBack))
								  .SetDelay(i * 0.1f)
								  .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
			}
			
			foreach (var spine in _spineFlags)
			{
				spine.SpineObject.enabled = true;
				spine.SetAnimation(0, "loop", true);
			}

			await UniTask.CompletedTask;
		}

		public async UniTask HideAsync(CancellationToken token, float duration = 0.2f)
		{
			var tasks = new UniTask[_rectTransforms.Length];

			for (var i = 0; i < _rectTransforms.Length; i++)
			{
				tasks[i] = DOTween.Sequence()
								  .Append(_rectTransforms[i].DOAnchorPos(_startPos[i], duration).SetEase(Ease.OutBack))
								  .Join(_canvasGroups[i].DOFade(0, duration).SetEase(Ease.OutBack))
								  .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
			}

			await UniTask.WhenAll(tasks);

			foreach (var rect in _rectTransforms)
			{
				rect.gameObject.SetActive(false);
			}

			foreach (var spine in _spineFlags)
			{
				spine.EndAnimations();
				spine.DisposeAnimator();
				spine.SpineObject.enabled = false;
			}
		}

		public Sequence HideSequence()
		{
			var seq = DOTween.Sequence();

			for (var i = 0; i < _rectTransforms.Length; i++)
			{
				seq
					.Append(_rectTransforms[i].DOAnchorPos(_startPos[i], 0.2f).SetEase(Ease.OutBack))
					.Join(_canvasGroups[i].DOFade(0, 0.2f).SetEase(Ease.OutBack));
			}

			foreach (var rect in _rectTransforms)
			{
				seq.AppendCallback(() => rect.gameObject.SetActive(false));
			}

			return seq;
		}
	}
}
