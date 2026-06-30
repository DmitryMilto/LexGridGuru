using System;
using System.Collections;
using Client.UI.Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI.DynamicLibrary
{
    public abstract class AScrollSwapper : MonoBehaviour
    {
        [Header("Links")]
        [SerializeField] protected ScrollRect _scroll;
        [SerializeField] protected RectTransform _gridRectTransform;
        [SerializeField] protected DimensionEvents _dimensionEvents;
    
        [SerializeField, Tooltip("Max speed for loading images")]
        private int m_speedForLoading = 1000;
    
        protected Vector2 m_prevVelocity = Vector2.zero;

        protected const float ScrollStopMagnitude = 50f;
        public const float ScrollActiveMaxMagnitude = 3000f;
    
        protected float _cellSpacing;
        protected float _startOffset;
        protected float _endOffset;
        protected Vector2 _lastScrollPosition;
    
        protected int _count;
        protected int _currentIndex;

        public int CurrentIndex => _currentIndex;

        protected bool _isValueChanged;

        public event Action<int> OnScrolled = _ => { };
        public event Action OnScrollCompleted;
        public event Action OnEndScrollLength;
        public event Action OnScrollIsReady;

        public float ScrollMagnitude => _scroll.velocity.sqrMagnitude;

        protected abstract float GridPosition { get; }
        protected abstract float MaxGridPosition { get; }
    
        protected abstract void OnDimensionsViewportChange(RectTransform viewport);
        protected abstract void Scrolled(Vector2 _);
        public abstract void Initialize(int rawCount, float cellSpacing, int poolRows, int currentIndex,
            float topOffset, float buttonOffset, float cellHeight);
        public abstract void MoveToStart();

        protected void OnEnable()
        {
            _scroll.StopMovement();
            _scroll.onValueChanged.AddListener(OnScrolledInner);
            _dimensionEvents.OnDimensionsChange += OnDimensionsViewportChange;
        }
        
        protected void OnDisable()
        {
            _scroll.onValueChanged.RemoveListener(OnScrolledInner);
            _scroll.StopMovement();
            _dimensionEvents.OnDimensionsChange -= OnDimensionsViewportChange;
            _isValueChanged = false;
        }

        private void OnScrolledInner(Vector2 value)
        {
            _lastScrollPosition = _scroll.content.anchoredPosition;
            Scrolled(value);
        }

        public bool IsEndScrollLenght()
        {
            if (GridPosition >= MaxGridPosition)
                return true;

            return false;
        }

        public bool IsToFast()
        {
            return _scroll.velocity.y > m_speedForLoading || _scroll.velocity.y < -m_speedForLoading;
        }

        public Vector2 GetScrollOffset() 
        {
            return _scroll.normalizedPosition;
        }

        protected IEnumerator CoWaitAndScrolled() {
            yield return null;
            yield return null;
            Scrolled(default);
            OnScrollIsReady?.Invoke();
        }

        // protected void Update()
        // {
        //     if (!_isValueChanged) return;
        //
        //     if (OnScrollCompleted != null && _scroll.velocity.magnitude < ScrollStopMagnitude)
        //     {
        //         _scroll.StopMovement();
        //         OnScrollCompleted?.Invoke();
        //         _isValueChanged = false;
        //
        //         if (IsEndScrollLenght())
        //         {
        //             OnEndScrollLength?.Invoke();
        //         }
        //     }
        // }
    
        protected virtual void Update()
        {
            // if (m_blockPlane != null)
            //     m_blockPlane.SetActive(m_scrollRect.velocity.y > m_blockSpeed || m_scrollRect.velocity.y < -m_blockSpeed);
        
            if (m_speedForLoading > 0 && m_prevVelocity.y > m_speedForLoading && _scroll.velocity.y < m_speedForLoading
                || m_prevVelocity.y < -m_speedForLoading && _scroll.velocity.y > -m_speedForLoading)
            {
                OnScrollCompleted?.Invoke();
            }
        
            m_prevVelocity = _scroll.velocity;
        }

        protected bool GoBack()
        {
            if (_currentIndex <= 0) return false;
            _currentIndex--;

            return true;
        }

        protected bool GoNext()
        {
            if (_currentIndex >= _count - 1) return false;
            _currentIndex++;
        
            return true;
        }

        protected void OnScrolledInvoke(int index)
        {
            OnScrolled?.Invoke(index);
        }

        protected void ResetScrollPosition()
        {
            _lastScrollPosition = Vector2.zero;
        }
    }
}