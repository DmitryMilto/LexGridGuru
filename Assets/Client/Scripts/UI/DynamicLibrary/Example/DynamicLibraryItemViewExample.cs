using System;
using Client.UI.DynamicLibrary;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI.ImageView
{
    public class DynamicLibraryItemViewExample : AInfoView<IInfoKey>
    {
        [SerializeField] protected Button _button;
        [SerializeField] protected RectTransform _rectTransform;

        private void Start()
        {
            _button.onClick.AddListener(OnClick);
        }

        public override void Init(IInfoKey info, int index, Func<bool> loadStartPredicate = null)
        {
            Info = info;
            Index = index;
            Initialize(info.Key, loadStartPredicate);
        }

        public override void SetPosition(Vector2 pos)
        {
            _rectTransform.anchoredPosition = pos;
        }

        public override void SetSize(Vector2 size)
        {
            _rectTransform.sizeDelta = size;
        }

        protected override void LoadTextureInner(long key, Action<Texture2D> onComplete)
        {
            // Add logic to load texture from DM
            var texture = new Texture2D(1024, 1024);
            texture.name = key.ToString();
            onComplete?.Invoke(texture);
        }

		protected override void StopLoadingTextureInner(long key, Action<Texture2D> onComplete) { }

		protected override void UnloadTextureInner(long key, bool force) { }

		public override void Deactivate()
        {
            Dispose();
        }
    }
}