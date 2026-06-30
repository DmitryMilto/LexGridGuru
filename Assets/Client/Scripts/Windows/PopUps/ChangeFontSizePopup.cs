using System;
using System.Collections.Generic;
using System.Linq;
using Client.Protobuf;
using Client.Scripts.Data;
using Client.Scripts.Gameplay;
using Client.Windows;
using ClientMigration.Scripts.UI.Elements.Settings;
using Severex.Core.Windows;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Game
{
	public class ChangeFontSizePopup : BaseWindowAnimatedPos
	{
		[SerializeField] private Button _closeAllButton;
		[SerializeField] private FontSetButton defaultFontButton;
		[SerializeField] private FontSetButton middleFontButton;
		[SerializeField] private FontSetButton bigFontButton;
		[SerializeField] private TMP_Text templateText;
		[SerializeField] private WordView wordView;
		[SerializeField] private Button _acceptAndCloseButton;
		private List<FontSetButton> _allButtons;

		public event Action<FontSize> OnFontSizeChanged;
		private FontSize _appFontSize;
		private FontSize _currentFontSize;
		public Button AcceptAndCloseButton => _acceptAndCloseButton;
		public Button CloseAllButton => _closeAllButton;

		public void Init(ThemeLevelWord themeLevelWordData, FontSize fontSize)
		{
			InitButtons(fontSize);
			_appFontSize = fontSize;
			_currentFontSize = fontSize;

			void SetFontSize(FontSize size) => _appFontSize = size;
			void ChangeFontSizeOnDefault() => SetFontSize(FontSize.Default);
			void ChangeFontSizeOnMiddle() => SetFontSize(FontSize.Middle);
			void ChangeFontSizeOnBig() => SetFontSize(FontSize.Large);

			FillWordView(themeLevelWordData);

			defaultFontButton.onClick.AddListener(ChangeFontSizeOnDefault);
			middleFontButton.onClick.AddListener(ChangeFontSizeOnMiddle);
			bigFontButton.onClick.AddListener(ChangeFontSizeOnBig);
			_acceptAndCloseButton.onClick.AddListener(CallFontSizeChanged);
		}

		private void FillWordView(ThemeLevelWord themeLevelWordData)
		{
			templateText.text = themeLevelWordData.Question;
			templateText.fontSize = ChangeFontHelper.FONT_SIZE_MAPPING[_currentFontSize];

			WordData wordData = new() { LettersData = new List<LetterData>(themeLevelWordData.Word.Length) };
			Dictionary<char, int> mapping = new();
			var counter = 1;

			foreach (var symbol in themeLevelWordData.Word)
			{ 
				wordData.LettersData.Add(new LetterData()
				{
					Index = mapping.GetValueOrDefault(symbol, counter),
					Symbol = counter > 3 ? '\0' : symbol
				});

				var success = mapping.TryAdd(symbol, counter);
				if (success) counter++;
			}

			wordView.Init(wordData, ElementSizeHelper.ScaleFactor);

			for (var i = 0; i < 3; i++)
				wordView.LetterViews[i].SetLetterSymbol(themeLevelWordData.Word[i]);

			wordView.LetterViews[0].SetComplete();
			wordView.LetterViews[1].SetComplete();
			wordView.LetterViews[2].HighlightEmptyForFontPopup();
		}

		private void InitButtons(FontSize fontSize)
		{
			_allButtons = new List<FontSetButton>
			{
				defaultFontButton,
				middleFontButton,
				bigFontButton
			};

			for (int i = 0; i < _allButtons.Count; i++)
			{
				var button = _allButtons[i];
				button.Init((FontSize)i);
				button.onClick.AddListener(() => HandleButtonClick(button));
			}

			_allButtons.FirstOrDefault(x => x.FontSize == fontSize)?.HighLight();
		}

		private void HandleButtonClick(FontSetButton selectedButton)
		{
			if (selectedButton.FontSize == _currentFontSize) return;
			_currentFontSize = selectedButton.FontSize;
			templateText.fontSize = ChangeFontHelper.FONT_SIZE_MAPPING[_currentFontSize];

			foreach (var button in _allButtons)
			{
				if (selectedButton == button)
				{
					button.HighLight();
				}
				else
					button.UnhighLight();
			}
		}

		private void CallFontSizeChanged() => OnFontSizeChanged?.Invoke(_appFontSize);

		private void OnDestroy()
		{
			defaultFontButton.onClick.RemoveAllListeners();
			middleFontButton.onClick.RemoveAllListeners();
			bigFontButton.onClick.RemoveAllListeners();
			_acceptAndCloseButton.onClick.RemoveAllListeners();
			_closeAllButton.onClick.RemoveAllListeners();
			OnFontSizeChanged = null;
		}
	}
}
