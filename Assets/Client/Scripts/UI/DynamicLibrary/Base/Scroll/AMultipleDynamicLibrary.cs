using System;
using System.Collections;
using System.Collections.Generic;
using Severex.Core.VContainer;
using Severex.Core.Tools;
using UnityEngine;

namespace Client.UI.DynamicLibrary
{
    public class AMultipleDynamicLibrary<TInfo, TView> : MonoBehaviour, IAutoInjectable
        where TInfo : IInfoKey
        where TView : AInfoMultipleView<TInfo>
    {
        [SerializeField] protected RectTransform _rectTransform;
        
        [Header("Links")] 
        [SerializeField] protected AScrollSwapper _dynamicScrollSwapper;
        [SerializeField] protected TView _viewPrefab;

        [Header("Settings")] 
        [SerializeField] protected int _poolSize = 5;
        [SerializeField] protected float _topOffset = 0;
        [SerializeField] protected float _buttonOffset = 0;
        [SerializeField] protected float _cellSpacing = 0;
        [SerializeField] protected float _cellsOffset = 0;
        [SerializeField] protected bool _enableDynamicScroll = true;

        protected List<TView> PoolImageViews;
        protected DynamicList<TView> InfoViews;
        protected List<TInfo> Infos;
        
        public bool Inited { get; protected set; }
        public virtual Vector2 CellSize { get; protected set; }
        protected virtual int PoolSize => _poolSize;

        private void Awake()
        {
            _dynamicScrollSwapper.OnScrolled += Scrolled;
        }
        
        public virtual void Initialize(List<TInfo> infos)
        {
            Infos = infos ?? new List<TInfo>();

            CoroutineManager.StartCoroutineStatic(CoWaitRectSize());
        }
        
        private IEnumerator CoWaitRectSize()
        {
            if (Infos.Count > 0)
            {
                yield return new WaitUntil(() => _rectTransform.rect.width > 0);

                InitializeView();
            }

            // OnInited?.Invoke();
            Inited = true;
        }

        protected virtual void InitializeView()
        {
            var startIndex = _dynamicScrollSwapper.CurrentIndex;
            if (startIndex < 0) startIndex = 0;
            
            CellSize = ((RectTransform)_viewPrefab.transform).sizeDelta;

            var rawCount = Mathf.CeilToInt(1f * Infos.Count / _viewPrefab.Count);

            _dynamicScrollSwapper.Initialize(rawCount, _cellSpacing, PoolSize, startIndex,
                _topOffset, _buttonOffset, CellSize.y);
            
            InitializePoolImageViews();

            InfoViews ??= new DynamicList<TView>(PoolImageViews, rawCount);
            InfoViews.Initialize(startIndex, rawCount);
        }

        protected virtual void InitializePoolImageViews()
        {
            if (PoolImageViews != null) return;

            PoolImageViews = new List<TView>(PoolSize);

            for (var i = 0; i < PoolSize; i++)
            {
                var newElement = InstantiateManager.InstantiateAndInject(_viewPrefab, _viewPrefab.transform.parent);
                newElement.SetAction(OnSetViewImage);
                PoolImageViews.Add(newElement);
            }
        }

        protected virtual void OnSetViewImage(AInfoMultipleView<TInfo> view, int index)
        {
            var rawCount = Mathf.CeilToInt(1f * Infos.Count / _viewPrefab.Count);
            if (index >= rawCount)
            {
                view.Deactivate();
                view.gameObject.SetActive(false);
                return;
            }

            view.Init(Infos, index);
            
            var y = _buttonOffset + (CellSize.y + _cellSpacing) * index;
            view.SetPosition(new Vector2(0, y));
            
            view.gameObject.SetActive(true);
        }

        protected virtual void Scrolled(int delta)
        {
            if (InfoViews == null) return;
            if (!_enableDynamicScroll) return;

            while (delta < 0)
            {
                InfoViews.FromEndToStart();
                delta++;
            }

            while (delta > 0)
            {
                InfoViews.FromStartToEnd();
                delta--;
            }

            // OnScrolled?.Invoke();
        }
        
        public void UpdateAll()
        {
            InfoViews.UpdateViews();
        }
        
        public void Deactivate()
        {
            foreach (var view in InfoViews.Items)
            {
                view.Deactivate();
            }
        }
    }
}