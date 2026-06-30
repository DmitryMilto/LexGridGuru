using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Color = UnityEngine.Color;

namespace ClientMigration.Scripts.UI.Elements.Keyboard
{
	public class LetterButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler,
								IPointerEnterHandler
	{
		[SerializeField] private TMP_Text _text;

		[SerializeField] protected Image _backgroundImage;

		public event Action OnClick;
		public event Action<string> PointerUp;

		private bool _pressed;
		private bool _outside;
		private bool _isInteractable = true;

		private string _symbol;
		private Color _idleBackgroundColor;
		private Color _idleTextColor;

		private Color _pressedBackground;
		private Color _pressedTextColor; 

		public virtual void Init(KeyboardLetterData letterData)
		{
			_symbol = letterData.Letter.ToUpper();
			_text.text = letterData.Letter.ToUpper();
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (!_isInteractable) return;

			_backgroundImage.color = _pressedBackground;
			_text.color = _pressedTextColor;
			_pressed = true;
			_outside = false;
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			_backgroundImage.color = _idleBackgroundColor;
			_text.color = _idleTextColor;

			if (_pressed == false) return;

			_pressed = false;

			if (_outside) return;

			OnClick?.Invoke();
			PointerUp?.Invoke(_symbol);
		}

		public void RemoveListeners()
		{
			OnClick = null;
			PointerUp = null;
			_symbol = null;
		}

		public void SetBackgroundState(Color backgroundColor, Color pressedColor, Color textColor,
									   Color pressedTextColor)
		{
			_idleBackgroundColor = backgroundColor;
			_idleTextColor = textColor;
			_pressedBackground = pressedColor;
			_pressedTextColor = pressedTextColor;
			ApplyIdleState();
		}

		public void SetBlockedState(Color backgroundColor, Color textColor)
		{
			_idleBackgroundColor = backgroundColor;
			_idleTextColor = textColor;
			ApplyIdleState();
		}

		public void ResetState(Color backgroundColor, Color textColor, Color pressedColor, Color pressedTextColor)
		{
			_idleBackgroundColor = backgroundColor;
			_idleTextColor = textColor;
			_pressedBackground = pressedColor;
			_pressedTextColor = pressedTextColor;

			ApplyIdleState();
		}

		public void SetInteractable(bool isInteractable)
		{
			_isInteractable = isInteractable;

			if (isInteractable) return;

			_pressed = false;
			_outside = false;
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			if (!_pressed) return;
			_outside = true;
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			if (!_pressed) return;
			_outside = false;
		}

		private void ApplyIdleState()
		{
			_backgroundImage.color = _idleBackgroundColor;
			_text.color = _idleTextColor;
		}
	}
}
