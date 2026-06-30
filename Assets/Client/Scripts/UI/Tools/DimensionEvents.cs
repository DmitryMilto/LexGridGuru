using System;
using UnityEngine;

namespace Client.UI.Tools
{
    [RequireComponent(typeof(RectTransform))]
    public class DimensionEvents : MonoBehaviour
    {
        public event Action<RectTransform> OnDimensionsChange = _ => { };

        private RectTransform _rect;

        public RectTransform GetRect
        {
            get
            {
                _rect ??= GetComponent<RectTransform>();
                return _rect;
            }
        }

        private void OnRectTransformDimensionsChange()
        {
            OnDimensionsChange(GetRect);
        }
    }
}