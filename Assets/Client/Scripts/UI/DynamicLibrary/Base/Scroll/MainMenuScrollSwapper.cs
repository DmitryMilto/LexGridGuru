using System.Collections;
using Severex.Core.Tools;
using UnityEngine;

namespace Client.UI.DynamicLibrary
{
    public class MainMenuScrollSwapper : InvertedDynamicScrollSwapper
    {
        public override void Initialize(int rawCount, float cellSpacing, int poolRaws, int currentIndex, float topOffset, float buttonOffset,
            float cellHeight)
        {
            _currentIndex = currentIndex;
            _count = rawCount;
            _cellSpacing = cellSpacing;
            _startOffset = topOffset;
            _endOffset = buttonOffset;

            OnDimensionsViewportChange(_dimensionEvents.GetRect);

            _cellHeight = cellHeight;
            _poolHeight = GetH(poolRaws);
            _fullHeight = GetH(rawCount) + _startOffset + _endOffset;
            
            _gridRectTransform.sizeDelta = new Vector2(_gridRectTransform.sizeDelta.x, _fullHeight);
            _gridRectTransform.anchoredPosition = _lastScrollPosition;
        }

        public void MoveTo(Vector2 position)
        {
            CoroutineManager.StartCoroutineStatic(CoWaitRectSize(position));
        }
        
        private IEnumerator CoWaitRectSize(Vector2 position)
        {
            yield return new WaitUntil(() => _gridRectTransform.rect.width > 0);

            _scroll.content.anchoredPosition = -position;
        }
    }
}