using System;
using System.Threading;
using Client.Scripts.Keyboard;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Core.Tools;
using Severex.Core.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Game
{
	public class ChangeUserNamePopup : BaseWindowAnimatedMultiple
	{
		[SerializeField] private TMP_InputField _inputField;
		[SerializeField] private Button _continueButton;
		[SerializeField] private RectTransform _popupTransform;

		public event Action<string> OnChangeName;
		public event Action CloseButtonClicked;

		private Vector2 _originalPopupPosition;
		private bool _keyboardHeightHandled;

		private string _currentInputText = string.Empty;
		private string _originalName = string.Empty;

		private const float KeyboardPollIntervalMs = 100f;
		private const float KeyboardStableWithHeightMs = 1000f;
		private const float KeyboardStableWithoutHeightMs = 3000f;
		private const float PopupMoveDuration = 0.3f;

		private void Start()
		{
			_inputField.shouldHideMobileInput = true;

			_inputField.onValueChanged.AddListener(OnInputFieldValueChanged);
			_inputField.onDeselect.AddListener(OnInputFieldDeselect);
			_inputField.onSelect.AddListener(OnInputFieldSelect);

			_continueButton.onClick.AddListener(OnContinueButtonClicked);

			_originalPopupPosition = _popupTransform.anchoredPosition;
		}

		private void OnDestroy()
		{
			OnChangeName = null;
			CloseButtonClicked = null;

			_continueButton.onClick.RemoveAllListeners();
			_inputField.onValueChanged.RemoveAllListeners();
			_inputField.onDeselect.RemoveAllListeners();
			_inputField.onSelect.RemoveAllListeners();
		}

		public void Initialize(string name)
		{
			_inputField.SetTextWithoutNotify(name);
			_inputField.text = name;

			_currentInputText = name;
			_originalName = name;

			Debug.Log($"[ChangeUserNamePopup] Initialized with: '{name}'");
		}

		public override Sequence Show()
		{
			_keyboardHeightHandled = false;
			_popupTransform.anchoredPosition = _originalPopupPosition;

			return base.Show();
		}

		public override void OnShowed()
		{
			base.OnShowed();
			DDebug.Log($"[ChangeUserNamePopup] Popup showed. Opening keyboard...");
			OpenKeyboardAndAdjustPosition().Forget();
		}

		protected override void OnCloseButtonClicked()
		{
			CloseKeyboard();
			CloseButtonClicked?.Invoke();
			base.OnCloseButtonClicked();
		}

		private void OnContinueButtonClicked()
		{
			var text = _inputField.text;

			if (string.IsNullOrWhiteSpace(text))
			{
				Close();

				return;
			}

			OnChangeName?.Invoke(text);

			CloseKeyboard();
			Close();
		}

		private void OnInputFieldSelect(string text)
		{
			// Убираем выделение текста при открытии клавиатуры
			var length = text.Length;
			_inputField.caretPosition = length;
			_inputField.selectionAnchorPosition = length;
			_inputField.selectionFocusPosition = length;

			Debug.Log($"[ChangeUserNamePopup] Keyboard activated with text: '{text}'");
		}

		private void OnInputFieldValueChanged(string text)
		{
			// Игнорируем откат к исходному имени
			if (_originalName.Equals(text))
			{
				DDebug.Log($"[ChangeUserNamePopup] Ignored change (same as original): '{text}'");

				return;
			}

			Debug.Log($"[ChangeUserNamePopup] Text changed: '{_currentInputText}' → '{text}'");
			_currentInputText = text;
		}

		private void OnInputFieldDeselect(string _)
		{
			_inputField.SetTextWithoutNotify(_currentInputText);
			_originalName = _currentInputText;

			Debug.Log($"[ChangeUserNamePopup] Deselected. Restored: '{_currentInputText}'");
		}

		private async UniTaskVoid OpenKeyboardAndAdjustPosition()
		{
			_inputField.ActivateInputField();

			DDebug.Log($"[ChangeUserNamePopup] Waiting for stable keyboard height...");
			var currentKeyboardHeightPx = await WaitForStableKeyboardHeightAsync(KeyboardHeightProvider.GetProvider());
			SetPopupPosition(currentKeyboardHeightPx);
		}

		private async UniTask<int> WaitForStableKeyboardHeightAsync(IKeyboardHeightProvider provider,
																	float timeoutSeconds = 3f,
																	int stableChecks = 3,
																	int checkIntervalMs = 100)
		{
			var startTime = Time.realtimeSinceStartup;

			var lastHeight = 0;
			var stableCount = 0;

			while (Time.realtimeSinceStartup - startTime < timeoutSeconds)
			{
				var currentHeight = provider.GetKeyboardHeight();

				if (currentHeight > 0)
				{
					if (currentHeight == lastHeight)
					{
						stableCount++;

						if (stableCount >= stableChecks)
						{
							DDebug.Log($"[ChangeUserNamePopup] Stable keyboard height detected: {currentHeight}px");
							return currentHeight;
						}
					}
					else
					{
						DDebug.Log($"[ChangeUserNamePopup] Keyboard height changed: {lastHeight}px → {currentHeight}px");
						lastHeight = currentHeight;
						stableCount = 0;
					}
				}

				await UniTask.Delay(checkIntervalMs, cancellationToken: _canvas.GetCancellationTokenOnDestroy());
			}

			DDebug.Log($"[ChangeUserNamePopup] Timeout reached. Last keyboard height: {lastHeight}px");
			return lastHeight;
		}

		private void SetPopupPosition(int keyboardHeightPx)
		{
			if (_keyboardHeightHandled)
			{
				return;
			}

			_keyboardHeightHandled = true;

			var canvasScale = GetCanvasScaleFactor();
			var heightInUnits = keyboardHeightPx / canvasScale;
			var targetY = _originalPopupPosition.y + heightInUnits;

			Debug.Log(
				$"[ChangeUserNamePopup] Keyboard: {keyboardHeightPx}px, Canvas: {canvasScale}, Unity: {heightInUnits}, Target: {targetY}");

			_popupTransform
				.DOAnchorPosY(targetY, PopupMoveDuration)
				.SetEase(Ease.OutQuad)
				.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait,
					cancellationToken: _canvas.GetCancellationTokenOnDestroy())
				.Forget();
		}

		private void CloseKeyboard()
		{
			_inputField.DeactivateInputField();
			TouchScreenKeyboard.hideInput = true;

			Debug.Log("[ChangeUserNamePopup] Keyboard closed");
		}

		private float GetCanvasScaleFactor() =>
			_canvas != null
				? _canvas.scaleFactor
				: 1f;
	}
}
