using Severex.Core.Tools;
using UnityEngine;

namespace Client.UI.DynamicLibrary
{
    public class DynamicScrollSwapper : AScrollSwapper
    {
        protected float _cellHeight;
        protected float _fullHeight;
        protected float _poolHeight;
        protected float _viewportHeight;

        protected override float GridPosition => _gridRectTransform.anchoredPosition.y / _gridRectTransform.localScale.y;
        protected override float MaxGridPosition => _fullHeight - _viewportHeight;

        protected override void OnDimensionsViewportChange(RectTransform viewport)
        {
            _viewportHeight = viewport.rect.height / _gridRectTransform.localScale.y;
        }

        public override void Initialize(int rawCount, float cellSpacing, int poolRows, int currentIndex, float topOffset,
            float buttonOffset, float cellHeight)
        {
            _currentIndex = currentIndex;
            _count = rawCount;
            _cellSpacing = cellSpacing;
            _startOffset = topOffset;
            _endOffset = buttonOffset;

            OnDimensionsViewportChange(_dimensionEvents.GetRect);

            _cellHeight = cellHeight;
            _poolHeight = GetH(poolRows);
            _fullHeight = GetH(rawCount) + _startOffset + _endOffset;

            _gridRectTransform.sizeDelta = new Vector2(_gridRectTransform.sizeDelta.x, _fullHeight);
            _gridRectTransform.anchoredPosition = _lastScrollPosition;

            CoroutineManager.StartCoroutineStatic(CoWaitAndScrolled());
        }

        protected float GetH(int raws)
        {
            float offset = raws * _cellHeight;
            if (raws > 1) offset += (raws - 1) * _cellSpacing;
            return offset;
        }

        protected override void Scrolled(Vector2 _)
        {
            if (_count == 0) return;

            int delta = 0;
            float gridPosition = _gridRectTransform.anchoredPosition.y / _gridRectTransform.localScale.y;

            // Debug.Log($"[Dynamic] grid pos {_gridRectTransform.anchoredPosition.y} - GetH {GetH(_currentIndex)}");
            while (gridPosition - _viewportHeight - GetH(_currentIndex) - _startOffset - _endOffset < 0)
            {
                if (!GoBack()) break;
                delta--;
                if (delta < -100)
                {
                    Debug.LogError("[Dynamic] GoUp fail");
                    return;
                }
            }

            // Debug.Log($"[Dynamic] grid pos bot {_gridRectTransform.anchoredPosition.y + _viewportHeight} - GetH-h {GetH(_currentIndex) + _poolHeight}");
            while (gridPosition + _viewportHeight - (GetH(_currentIndex) + _poolHeight) + _startOffset + _endOffset > 0)
            {
                if (!GoNext()) break;
                delta++;
                if (delta > 100)
                {
                    Debug.LogError("[Dynamic] GoDown fail");
                    return;
                }
            }

            OnScrolledInvoke(delta);

            _isValueChanged = true;
        }

        public override void MoveToStart()
        {
            _currentIndex = 0;
            ResetScrollPosition();
            _scroll.normalizedPosition = new Vector2(_scroll.normalizedPosition.x, 1);
        }
    }
}