using System;
using System.Collections.Generic;
using Severex.Core.Tools;
using UnityEngine;

namespace Client.UI.DynamicLibrary
{
    public abstract class AInfoMultipleView<T> : MonoBehaviour, IDynamicItem
    {
        public List<T> Infos { get; protected set; }
        public int Index { get; protected set; }
        public virtual int Count { get; }

        protected event Action<AInfoMultipleView<T>, int> _onUpdateView;
        
        public virtual void SetAction(Action<AInfoMultipleView<T>, int> onUpdateView)
        {
            _onUpdateView = onUpdateView;
        }
        
        public void OnSetView(int index)
        {
            Index = index;
            _onUpdateView?.Invoke(this, index);
        }

        public abstract void Init(List<T> info, int index);
        public abstract void SetPosition(Vector2 pos);
        public abstract void Deactivate();
    }
}