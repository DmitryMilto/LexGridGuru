using Severex.Core.Tools;
using UnityEngine;

namespace Client.UI.DynamicLibrary
{
    public class HorizontalDynamicScrollSwapper : AScrollSwapper
    {
        private float _cellWidth;
        private float _fullWidth;
        private float _poolWidth;
        private float _viewportWidth;

        protected override float GridPosition => _gridRectTransform.anchoredPosition.x / _gridRectTransform.localScale.x;
        protected override float MaxGridPosition => _fullWidth - _viewportWidth;

        protected override void OnDimensionsViewportChange(RectTransform viewport)
        {
            _viewportWidth = viewport.rect.width / _gridRectTransform.localScale.x;
        }

        public override void Initialize(int cellCount, float cellSpacing, int poolCells, int currentIndex, float leftOffset,
            float rightOffset, float cellWidth)
        {
            _currentIndex = currentIndex;
            _count = cellCount;
            _cellSpacing = cellSpacing;
            _startOffset = leftOffset;
            _endOffset = rightOffset;

            OnDimensionsViewportChange(_dimensionEvents.GetRect);

            _cellWidth = cellWidth;
            _poolWidth = GetW(poolCells);
            _fullWidth = GetW(cellCount) + _startOffset + _endOffset;

            _gridRectTransform.sizeDelta = new Vector2(_fullWidth, _gridRectTransform.sizeDelta.y);
            _gridRectTransform.anchoredPosition = new Vector2(GetW(currentIndex) * _gridRectTransform.anchoredPosition.x,
                _gridRectTransform.localScale.y);

            CoroutineManager.StartCoroutineStatic(CoWaitAndScrolled());
        }

        private float GetW(int cells)
        {
            var offset = cells * _cellWidth;
            if (cells > 1) offset += (cells - 1) * _cellSpacing;
            return offset;
        }

        protected override void Scrolled(Vector2 _)
        {
            if (_count <= 0) return;

            var delta = 0;
            var gridPosition = _gridRectTransform.anchoredPosition.x / _gridRectTransform.localScale.x;

            while (gridPosition + GetW(_currentIndex) + _startOffset + _endOffset > 0)
            {
                if (!GoBack()) break;
                delta--;
                if (delta < -100)
                {
                    Debug.LogError("[TEST] [Dynamic] GoLeft fail");
                    return;
                }
            }

            while (gridPosition + _cellWidth + GetW(_currentIndex) + _startOffset + _endOffset < 0)
            {
                if (!GoNext()) break;
                delta++;
                if (delta > 100)
                {
                    Debug.LogError("[TEST] [Dynamic] GoRight fail");
                    return;
                }
            }

            OnScrolledInvoke(delta);

            _isValueChanged = true;
        }

        public override void MoveToStart()
        {
            _currentIndex = 0;
            _scroll.normalizedPosition = new Vector2(1, _scroll.normalizedPosition.y);
        }
    }
}