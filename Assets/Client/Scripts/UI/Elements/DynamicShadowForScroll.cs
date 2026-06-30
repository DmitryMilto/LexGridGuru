using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements
{
	public class DynamicShadowForScroll : MonoBehaviour
	{
		[SerializeField] private RectTransform _topShadowRT;
		[SerializeField] private RectTransform _bottomShadowRT;
		[SerializeField] private ScrollRect _scrollRect;

		private RectTransform _contentRT;

		private void Awake()
		{
			_scrollRect.onValueChanged.AddListener(HandleShadowsState);
		}

		private void Start()
		{
			WaitFrameAndHandleShadowState().Forget();
		}

		private async UniTask WaitFrameAndHandleShadowState()
		{
			await UniTask.NextFrame(this.GetCancellationTokenOnDestroy());
			HandleShadowsState(default);
		}

		private void HandleShadowsState(Vector2 pos)
		{
			var isScrollable = _scrollRect.content.rect.height > _scrollRect.viewport.rect.height;

			if (!isScrollable)
			{
				_topShadowRT.gameObject.SetActive(false);
				_bottomShadowRT.gameObject.SetActive(false);
				return;
			}
			
			if (_scrollRect.normalizedPosition.y >= 0.99f)
				_topShadowRT.gameObject.SetActive(false);
			else if (!_topShadowRT.gameObject.activeInHierarchy)
				_topShadowRT.gameObject.SetActive(true);

			if (_scrollRect.normalizedPosition.y <= 0.05f)
				_bottomShadowRT.gameObject.SetActive(false);
			else if (!_bottomShadowRT.gameObject.activeInHierarchy)
				_bottomShadowRT.gameObject.SetActive(true);
		}

		private void OnDestroy()
		{
			if (_scrollRect != null)
				_scrollRect.onValueChanged.RemoveListener(HandleShadowsState);
		}
	}
}
