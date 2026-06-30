using System;
using Client.Managers;
using Severex.Core.UI.Elements;
using Severex.Core.DataManager.Provider;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI.ImageView
{
    public abstract class AImageView : MonoBehaviour
    {
        [SerializeField] protected RawImage _rawImage;
        [SerializeField] private LoaderAnimation _loader;
        [SerializeField] private bool _useLoader;

        public RectTransform RawImageRectTransform => _rawImage.rectTransform;
        public bool IsReady => _loadedTexture;

        private long _keyInner;
        private Texture2D _texture2D;
        private bool _loadingTexture;
        private bool _loadedTexture;
        private ServerRequestControl _requestControl;
        private Action<Texture2D> _onComplete;
        
        protected bool _subscribeTick = false;
        private Func<bool> _loadStartPredicate;
        protected Func<bool> _customReinitPredicate;

        public virtual void Initialize(long key, Func<bool> loadStartPredicate = null, Func<bool> customReinitPredicate = null)
        {
            if (_customReinitPredicate != null && _customReinitPredicate())
            {
                Dispose();
            }
            _customReinitPredicate = customReinitPredicate;
            
            _keyInner = key;
            _loadStartPredicate = loadStartPredicate;
            
            if (_loadStartPredicate != null)
            {
                if (!_subscribeTick)
                {
                    MainTimer.OnTick += OnTick;
                    _subscribeTick = true;
                }
            }
            else
            {
                ShowLoader();
                LoadTexture(_keyInner, null);
            }
        }

        public virtual void Dispose()
        {
            MainTimer.OnTick -= OnTick;
            _subscribeTick = false;

            if (_rawImage != null)
            {
                _rawImage.gameObject.SetActive(false);
                _rawImage.texture = null;
                _rawImage.SetAlpha(0);
            }

            HideLoader();

            if (_loadingTexture)
            {
                if (_requestControl != null) _requestControl.ShouldCancel = true;
                _requestControl = null;

				StopLoadingTextureInner(_keyInner, OnLoaded);
            }

            if (_loadedTexture)
            {
				UnloadTextureInner(_keyInner, false);
                _texture2D = null;
            }

            _loadingTexture = false;
            _loadedTexture = false;
            _requestControl = null;
        }

        protected virtual void OnTick()
        {
            if (_loadingTexture || _loadedTexture) return;
            
            if (_loadStartPredicate == null || _loadStartPredicate())
            {
                ShowLoader();
                LoadTexture(_keyInner, null);
            }
        }

        private void OnDestroy()
        {
            Dispose();
            _keyInner = -1;
        }


        #region Load Texture

        protected void LoadTexture(long key, Action<Texture2D> onComplete)
        {
            if (_loadingTexture || _loadedTexture) return;

            _loadingTexture = true;
            _onComplete = onComplete;

            _requestControl = new ServerRequestControl();
            LoadTextureInner(key, OnLoaded);
        }

        protected abstract void LoadTextureInner(long key, Action<Texture2D> onComplete);
		
		protected abstract void StopLoadingTextureInner(long key, Action<Texture2D> onComplete);
		
		protected abstract void UnloadTextureInner(long key, bool force);

        protected virtual void OnLoaded(Texture2D tex)
        {
            if (tex == null)
            {
                _loadingTexture = false;
                _loadedTexture = false;
                return;
            }

            _texture2D = tex;
            _loadingTexture = false;
            _loadedTexture = true;

            _rawImage.texture = _texture2D;
            _rawImage.gameObject.SetActive(true);
            _rawImage.SetAlpha(1);

            HideLoader();

            _onComplete?.Invoke(tex);
        }

        #endregion

        #region Loader Animation

        private void ShowLoader()
        {
            if (_loader != null && _useLoader)
            {
                _loader.Play();
            }
        }

        private void HideLoader()
        {
            if (_loader != null && _useLoader)
            {
                _loader.Stop();
            }
        }

        #endregion
    }
}