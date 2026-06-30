using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Severex.Core.VContainer;
using Severex.Core.Tools;
using UnityEngine;

namespace Client.UI.DynamicLibrary
{
    public abstract class ADynamicLibrary<TInfo, TView> : MonoBehaviour, IAutoInjectable
        where TInfo : IInfoKey
        where TView : AInfoView<TInfo>
    {
        [SerializeField] protected RectTransform _rectTransform;

        [Header("Links")] 
        [SerializeField] protected AScrollSwapper _dynamicScrollSwapper;
        [SerializeField] protected TView _viewPrefab;
        [SerializeField] protected GameObject _emptyLevels;
        [SerializeField] protected GameObject _contentWrapper;

        [Header("Settings")]
        [SerializeField] protected int _rowCount = 2;
        [SerializeField] protected float _topOffset = 0;
        [SerializeField] protected float _buttonOffset = 0;
        [SerializeField] protected float _cellSpacing = 33;
        [SerializeField] protected float _cellsOffset = 30;
        [SerializeField] protected float _cellAspectRatio = 1;
        [SerializeField] protected bool _enableDynamicScroll = true;

        protected List<TView> PoolImageViews;
        protected DynamicList<TView> InfoViews;
        protected List<TInfo> Infos;

        public bool Inited { get; protected set; }
        public virtual Vector2 CellSize { get; protected set; }
        protected virtual int PoolSize { get; } = 40;
        
        public event Action OnEndScrollLength;
        public event Action OnScrollCompleted;
        public event Action OnScrolled;
        public event Action OnInited;
        protected event Action<TInfo, int> ElementClicked;

        private void Awake()
        {
            _dynamicScrollSwapper.OnScrolled += Scrolled;
            _dynamicScrollSwapper.OnEndScrollLength += OnEndScrollLengthVoid;
            _dynamicScrollSwapper.OnScrollCompleted += OnScrollCompletedVoid;
        }

        private void Start()
        {
            _dynamicScrollSwapper.OnScrollCompleted += UpdateAll;
        }

        protected void OnScrolledVoid() => OnScrolled?.Invoke();
        protected void OnEndScrollLengthVoid() => OnEndScrollLength?.Invoke();
        protected void OnScrollCompletedVoid() => OnScrollCompleted?.Invoke();
        protected void OnInitedVoid() => OnInited?.Invoke();
        
        public virtual void Initialize(List<TInfo> images, Action<TInfo, int> elementClicked)
        {
            Infos = images ?? new List<TInfo>();
            ElementClicked = elementClicked;

            var haveLevels = Infos.Count > 0;
            if (_emptyLevels != null)
            {
                _emptyLevels.SetActive(!haveLevels);
            }

            _contentWrapper.SetActive(haveLevels);

            CoroutineManager.StartCoroutineStatic(CoWaitRectSize());
        }
        
        private IEnumerator CoWaitRectSize()
        {
            if (Infos.Count > 0)
            {
                yield return new WaitUntil(() => _rectTransform.rect.width > 0);

                InitializeView();
            }

            OnInited?.Invoke();
            Inited = true;
        }

        protected virtual void InitializeView()
        {
            var width = (_rectTransform.rect.width - _cellsOffset * 2 - _cellSpacing * _rowCount + _cellSpacing) / _rowCount;
            CellSize = new Vector2(width, width * _cellAspectRatio);

            var startIndex = _dynamicScrollSwapper.CurrentIndex;
            if (startIndex < 0) startIndex = 0;

            var imageCount = Infos.Count;

            _dynamicScrollSwapper.Initialize(imageCount / _rowCount + imageCount % _rowCount,
                _cellSpacing, PoolSize / _rowCount, startIndex, _topOffset, _buttonOffset, CellSize.y);
            
            InitializePoolImageViews();

            if (InfoViews == null) InfoViews = new DynamicList<TView>(PoolImageViews, Infos.Count);
            InfoViews.Initialize(startIndex * _rowCount, Infos.Count);
        }

        protected virtual void InitializePoolImageViews()
        {
            if (PoolImageViews != null) return;

            PoolImageViews = new List<TView>(PoolSize);

            for (var i = 0; i < PoolSize; i++)
            {
                var newElement = InstantiateManager.InstantiateAndInject(_viewPrefab, _viewPrefab.transform.parent);
                newElement.SetSize(CellSize);
                newElement.SetActions(OnSetViewImage, ElementClicked);
                PoolImageViews.Add(newElement);
            }
        }

        protected virtual void OnSetViewImage(AInfoView<TInfo> view, int index)
        {
            if (index >= Infos.Count)
            {
                view.Deactivate();
                return;
            }

            view.Init(Infos[index], index, () => !_dynamicScrollSwapper.IsToFast());

            var x = _cellsOffset + (CellSize.x + _cellSpacing) * (index % _rowCount);
            var y = _topOffset + (CellSize.y + _cellSpacing) * (index / _rowCount);
            view.SetPosition(new Vector2(x, -y));

            view.gameObject.SetActive(true);
        }

        protected virtual void Scrolled(int delta)
        {
            if (InfoViews == null) return;
            if (!_enableDynamicScroll) return;

            while (delta < 0)
            {
                CoroutineManager.StartCoroutineStatic(CoFromEndToStart());
                delta++;
            }

            while (delta > 0)
            {
                CoroutineManager.StartCoroutineStatic(CoFromStartToEnd());
                delta--;
            }

            OnScrolled?.Invoke();
        }

        private IEnumerator CoFromEndToStart()
        {
            if (_rowCount < 2)
            {
                InfoViews.FromEndToStart();
            }
            else
            {
                for (var i = 0; i < _rowCount; i++)
                {
                    InfoViews.FromEndToStart();
                    yield return null;
                }
            }
        }
        
        private IEnumerator CoFromStartToEnd()
        {
            if (_rowCount < 2)
            {
                InfoViews.FromStartToEnd();
            }
            else
            {
                for (var i = 0; i < _rowCount; i++)
                {
                    InfoViews.FromStartToEnd();
                    yield return null;
                }
            }
        }

        public Vector2 GetScrollOffset()
        {
            return _dynamicScrollSwapper.GetScrollOffset();
        }

        public void UpdateView(TInfo info)
        {
            if (info == null) return;

            for (var i = 0; i < InfoViews.Items.Count; i++)
            {
                if (InfoViews.Items[i].Info == null) continue;
                if (!InfoViews.Items[i].Info.Equals(info)) continue;

                InfoViews.Items[i].Init(info, InfoViews.Items[i].Index);
            }
        }

        public TView GetView(int index)
        {
            return InfoViews?.Items.FirstOrDefault(view => view.Index == index);
        }

        public void UpdateAll()
        {
            InfoViews.UpdateViews();
        }

        public void Deactivate()
        {
            if (InfoViews == null) return;
            
            foreach (var view in InfoViews.Items)
            {
                view.Deactivate();
            }
        }

        public void MoveToTop()
        {
            if (!Inited) return;
            _dynamicScrollSwapper.MoveToStart();
            // InfoViews.Initialize(0);
        }
    }
}