using System;
using Client.UI.ImageView;
using Severex.Core.Tools;
using UnityEngine;

namespace Client.UI.DynamicLibrary
{
    public abstract class AInfoView<T> : AImageView, IDynamicItem where T : IInfoKey
    {
        public T Info { get; protected set; }
        public int Index { get; protected set; }

        protected event Action<T, int> _onClick;
        protected event Action<AInfoView<T>, int> _onUpdateView;
        
        public virtual void SetActions(Action<AInfoView<T>, int> onUpdateView, Action<T, int> onClick)
        {
            _onUpdateView = onUpdateView;
            _onClick = onClick;
        }

        public virtual void OnClick()
        {
            _onClick?.Invoke(Info, Index);
        }
        
        public virtual void OnSetView(int index)
        {
            Index = index;
            _onUpdateView?.Invoke(this, index);
        }

        public abstract void Init(T info, int index, Func<bool> loadStartPredicate = null);
        public abstract void SetPosition(Vector2 pos);
        public abstract void SetSize(Vector2 size);
        public abstract void Deactivate();
    }
}