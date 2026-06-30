using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Client.Scripts.Tools
{
	[ExecuteAlways]
	[RequireComponent(typeof(RectTransform))]
	public class AspectRatioLayoutElement : UIBehaviour, ILayoutElement
	{
		[SerializeField] private float _aspectRatio = 1f;
		[SerializeField] private float _minSize = 10f;

		private RectTransform _rectTransform;
		private RectTransform _parentRectTransform;
		private Vector2 _lastParentSize;

		protected RectTransform rectTransform
		{
			get
			{
				if (_rectTransform == null)
					_rectTransform = GetComponent<RectTransform>();

				return _rectTransform;
			}
		}

		private RectTransform parentRectTransform
		{
			get
			{
				if (_parentRectTransform == null && transform.parent != null)
					_parentRectTransform = transform.parent as RectTransform;

				return _parentRectTransform;
			}
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			_parentRectTransform = transform.parent as RectTransform;
			_lastParentSize = _parentRectTransform ? _parentRectTransform.rect.size : Vector2.zero;
			SetDirty();
		}

		protected override void OnTransformParentChanged()
		{
			base.OnTransformParentChanged();
			_parentRectTransform = transform.parent as RectTransform;
			_lastParentSize = _parentRectTransform ? _parentRectTransform.rect.size : Vector2.zero;
			SetDirty();
		}

		protected override void OnRectTransformDimensionsChange()
		{
			base.OnRectTransformDimensionsChange();
			SetDirty();
		}

		private void Update()
		{
			// Проверяем изменение размеров родителя
			var parent = parentRectTransform;

			if (parent != null)
			{
				var size = parent.rect.size;

				if (_lastParentSize != size)
				{
					_lastParentSize = size;
					SetDirty();
				}
			}
		}

#if UNITY_EDITOR
		protected override void OnValidate()
		{
			base.OnValidate();
			SetDirty();
		}
#endif

		public void CalculateLayoutInputHorizontal() { }
		public void CalculateLayoutInputVertical() { }

		public float minWidth => _minSize;
		public float minHeight => _minSize;

		public float preferredWidth
		{
			get
			{
				var parent = parentRectTransform;

				if (parent == null) return _minSize;
				var parentWidth = parent.rect.width;
				var parentHeight = parent.rect.height;

				var widthByAspect = parentHeight * _aspectRatio;

				if (parentWidth >= widthByAspect)
					return Mathf.Clamp(widthByAspect, _minSize, parentWidth);

				return Mathf.Clamp(parentWidth, _minSize, parentWidth);
			}
		}

		public float preferredHeight
		{
			get
			{
				var parent = parentRectTransform;

				if (parent == null) return _minSize;
				var parentWidth = parent.rect.width;
				var parentHeight = parent.rect.height;

				var widthByAspect = parentHeight * _aspectRatio;

				if (parentWidth >= widthByAspect)
					return Mathf.Clamp(parentHeight, _minSize, parentHeight);

				var heightByAspect = parentWidth / _aspectRatio;

				return Mathf.Clamp(heightByAspect, _minSize, parentHeight);
			}
		}

		public float flexibleWidth => 1f;
		public float flexibleHeight => 1f;
		public int layoutPriority => 1;

		private void SetDirty()
		{
			if (!IsActive())
				return;

			LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
		}
	}
}
