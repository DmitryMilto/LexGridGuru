using System.Threading;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Tutorials
{
	public class TutorialBackgroundWithVoid : MonoBehaviour // TODO: extend TutorialBackground
	{
		private struct BringToFrontState
		{
			public Canvas Canvas;
			public GraphicRaycaster GraphicRaycaster;
			public int SortingOrder;
			public bool OverrideSorting;
			public bool HadCanvas;
			public bool HadGraphicRaycaster;
		}

		[SerializeField]
		private RectTransform _voidT;

		[SerializeField]
		private CanvasGroup _baseCanvasGroup;

		public RectTransform VoidT => _voidT;

		private Tween _voidTween;
		private float _voidVisibility;
		private readonly Dictionary<RectTransform, BringToFrontState> _bringToFrontStates = new();

		public Transform BaseT => _baseCanvasGroup.transform;

		public void SetEnableVoid(bool enable, bool anim = true, float duration = 0.175f)
		{
			_voidTween?.Kill();

			if (!anim)
			{
				SetVoidVisibility(enable ? 1 : 0);

				return;
			}

			_voidTween = DOVirtual.Float(_voidVisibility, enable ? 1 : 0, duration, SetVoidVisibility);
		}

		private void SetVoidVisibility(float v)
		{
			_voidVisibility = v;
		}

		public async UniTask HideAsync(float duration, CancellationToken cancellationToken)
		{
			await _baseCanvasGroup.DOFade(0, duration).ToUniTask(cancellationToken: cancellationToken);
		}

		public async UniTask ShowAsync(float duration, CancellationToken cancellationToken)
		{
			await _baseCanvasGroup.DOFade(1, duration).ToUniTask(cancellationToken: cancellationToken);
		}

		public void BringToFront(Canvas parentCanvas, RectTransform obj, int sortingOrderIncrease = 1)
		{
			if (parentCanvas == null || obj == null)
				return;

			var gameObject = obj.gameObject;
			var hadCanvas = gameObject.TryGetComponent<Canvas>(out var canvas);
			var hadGraphicRaycaster = gameObject.TryGetComponent<GraphicRaycaster>(out var graphicRaycaster);

			if (!hadCanvas)
				canvas = gameObject.AddComponent<Canvas>();

			if (!hadGraphicRaycaster)
				graphicRaycaster = gameObject.AddComponent<GraphicRaycaster>();

			var targetSortingOrder = parentCanvas.sortingOrder + sortingOrderIncrease;

			if (!_bringToFrontStates.ContainsKey(obj))
			{
				_bringToFrontStates[obj] = new BringToFrontState
				{
					Canvas = canvas,
					GraphicRaycaster = graphicRaycaster,
					SortingOrder = canvas.sortingOrder,
					OverrideSorting = canvas.overrideSorting,
					HadCanvas = hadCanvas,
					HadGraphicRaycaster = hadGraphicRaycaster
				};
			}

			canvas.overrideSorting = true;
			canvas.sortingOrder = Mathf.Max(canvas.sortingOrder, targetSortingOrder);
		}

		public void SendToBack(RectTransform obj)
		{
			if (obj == null || !_bringToFrontStates.TryGetValue(obj, out var state))
				return;

			var gameObject = obj.gameObject;
			var canvas = state.Canvas != null ? state.Canvas : gameObject.GetComponent<Canvas>();
			var graphicRaycaster = state.GraphicRaycaster != null
									   ? state.GraphicRaycaster
									   : gameObject.GetComponent<GraphicRaycaster>();
			
			if (!state.HadGraphicRaycaster && graphicRaycaster != null)
				Object.Destroy(graphicRaycaster);
			
			if (state.HadCanvas)
			{
				if (canvas != null)
				{
					canvas.sortingOrder = state.SortingOrder;
					canvas.overrideSorting = state.OverrideSorting;
				}
			}
			else if (canvas != null)
			{
				Object.Destroy(canvas);
			}
			

			_bringToFrontStates.Remove(obj);
		}
	}
}
