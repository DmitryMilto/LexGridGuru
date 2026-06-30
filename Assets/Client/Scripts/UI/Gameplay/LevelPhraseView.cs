using System;
using System.Collections.Generic;
using Client.Scripts.Data;
using Client.Windows;
using ClientMigration.Scripts.UI.Elements;
using Cysharp.Threading.Tasks;
using Severex.Core.Tools.Extensions;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using UIExtensions = Client.Tools.Extensions.UIExtensions;

namespace Client.Scripts.Gameplay
{
	public class LevelPhraseView : MonoBehaviour
	{
		private int _maxCountOfRowsInPhraseWithoutScroll = 3;

		[SerializeField] private ScrollRect _scrollRect;
		[SerializeField] private DynamicShadowForScroll _dynamicShadowForScroll;
		[SerializeField] private List<LevelPhraseRow> _rows;
		[SerializeField] private PhraseWordViewContainer _wordViewPrefab;
		[SerializeField] private RectTransform _rawsOffset;
		[SerializeField] private RectTransform _simpleOffset;
		[SerializeField] private RectTransform _topOffsetForBigSolution;
		[SerializeField] private VerticalLayoutGroup _currentContentVerticalLg;

		[SerializeField] private LevelPhraseRow _levelPhraseRowPrefab;
		[SerializeField] private LayoutElement _rowLayoutElementPrefab;

		[SerializeField] private LayoutElement _phraseLayoutElement;
		[SerializeField] private LayoutElement _fakeLevelPhraseViewLayoutElement;

		[SerializeField] private GameObject _scrollRectForBigSolution;
		[SerializeField] private GameObject _scrollRectForDefaultSolution;

		[SerializeField] private VerticalLayoutGroup _contentVerticalLgBigSolution;

		private WordViewFabric _wordViewFabric;
		private List<PhraseWordViewContainer> _allWordsViewContainers;
		private List<RectTransform> _allRawsRectTransforms;
		private List<WordLetterView> _allLetters;
		private PhraseWordViewContainer _currentWordContainer;
		private int _countOfWords;

		public List<PhraseWordViewContainer> AllWordsViewContainers => _allWordsViewContainers;
		public List<WordLetterView> AllLetters => _allLetters;
		public RectTransform RectTransform => transform as RectTransform;
		public int CountOfWords => _countOfWords;

		public event Action<IWordContainer> OnWordSelected;
		public event Action<WordLetterView> OnLetterSelected;
		public event Action<IWordContainer> OnWordFilled;
		public event Action OnPlayTapSound;

		public void Init(List<List<WordData>> solution, int keyboardRowsCount)
		{
			_maxCountOfRowsInPhraseWithoutScroll = keyboardRowsCount > 3 && ElementSizeHelper.ScaleFactor > 1
													   ? 2
													   : _maxCountOfRowsInPhraseWithoutScroll;

			PrepareContentValues(solution.Count);
			_wordViewPrefab.CorrectSizeIfRequired(ElementSizeHelper.ScaleFactor);
			_wordViewFabric = new WordViewFabric(_wordViewPrefab);
			CreateRowsWithWords(solution, ElementSizeHelper.ScaleFactor);
			FillAllLetters();

			SetHeightForPhraseIfRowsMoreThanAllowed(solution.Count);
		}

		private void PrepareContentValues(int rowsCount)
		{
			if (rowsCount <= _maxCountOfRowsInPhraseWithoutScroll) return;

			_currentContentVerticalLg = _contentVerticalLgBigSolution;
			_scrollRectForDefaultSolution.gameObject.SetActive(false);
			_scrollRectForBigSolution.gameObject.SetActive(true);
		}

		private void SetHeightForPhraseIfRowsMoreThanAllowed(int rowsCount)
		{
			if (rowsCount <= _maxCountOfRowsInPhraseWithoutScroll) return;
			_scrollRect.enabled = true;
			_dynamicShadowForScroll.gameObject.SetActive(true);

			var rowHeight = _rowLayoutElementPrefab.minHeight;
			var maxAvailableHeight = rowHeight * _maxCountOfRowsInPhraseWithoutScroll;

			maxAvailableHeight +=
				_currentContentVerticalLg.spacing * _maxCountOfRowsInPhraseWithoutScroll; // without - 1 cause offset

			maxAvailableHeight += ((RectTransform)_scrollRectForBigSolution.transform).offsetMin.y;
			maxAvailableHeight += _topOffsetForBigSolution.rect.height;

			var phraseRectTransform = _phraseLayoutElement.transform as RectTransform;

			phraseRectTransform.anchorMin = new Vector2(0f, 1f); // Левый верхний
			phraseRectTransform.anchorMax = new Vector2(1f, 1f); // Правый верхний
			phraseRectTransform.pivot = new Vector2(0.5f, 1f); // Пивот вверху по центру

			phraseRectTransform.SetHeight(maxAvailableHeight);
			_phraseLayoutElement.ignoreLayout = true;

			_fakeLevelPhraseViewLayoutElement.minHeight = maxAvailableHeight;
			_fakeLevelPhraseViewLayoutElement.gameObject.SetActive(true);
		}

		private void CallOnWordFilled(IWordContainer wordView) => OnWordFilled?.Invoke(wordView);
		private void CallOnLetterSelected(WordLetterView wordLetterView) => OnLetterSelected?.Invoke(wordLetterView);
		private void CallOnPlayTapSound() => OnPlayTapSound?.Invoke();

		private void FillAllLetters()
		{
			_allLetters = new List<WordLetterView>();

			foreach (var wordView in _allWordsViewContainers)
			{
				foreach (var letter in wordView.WordView.LetterViews)
				{
					_allLetters.Add(letter);
				}
			}
		}

		private void CreateRowsWithWords(List<List<WordData>> rows, float scaleFactor)
		{
			_allWordsViewContainers = new List<PhraseWordViewContainer>(rows.Count);
			_allRawsRectTransforms = new List<RectTransform>(rows.Count);
			_levelPhraseRowPrefab.CorrectSizeIfRequired(scaleFactor);

			for (var i = 0; i < rows.Count; i++)
			{
				var newRow = Instantiate(_levelPhraseRowPrefab, _currentContentVerticalLg.transform);
				newRow.gameObject.SetActive(true);

				_rows.Add(newRow);
				_allRawsRectTransforms.Add(newRow.transform as RectTransform);
				var row = rows[i];

				for (var j = 0; j < row.Count; j++)
				{
					var rowView = _rows[i];
					var wordData = row[j];
					var wordContainer = _wordViewFabric.GetWordViewContainer(wordData, rowView.Content);

					if (j < row.Count - 1)
					{
						Instantiate(_simpleOffset, rowView.Content).gameObject.SetActive(true);
					}

					void HandleScrollElementSelectedByLetterClick(WordLetterView letterView)
					{
						if (_currentWordContainer == wordContainer) return;
						OnWordSelected?.Invoke(wordContainer);
						wordContainer.Highlight();
						_currentWordContainer = wordContainer;
					}

					wordContainer.OnLetterSelected += CallOnLetterSelected;
					wordContainer.OnPlayTapSound += CallOnPlayTapSound;
					wordContainer.OnLetterSelected += HandleScrollElementSelectedByLetterClick;
					wordContainer.OnWordFilled += CallOnWordFilled;
					_rows[i].WordsContainers.Add(wordContainer);
					_allWordsViewContainers.Add(wordContainer);
					_countOfWords++;
				}

				LayoutRebuilder.ForceRebuildLayoutImmediate(_rows[i].Content);
			}

			_rawsOffset.SetAsLastSibling();
		}

		public void SetCurrentWordToNull()
		{
			_currentWordContainer = null;
		}

		private int GetRowIndex(WordView wordView)
		{
			for (var i = 0; i < _rows.Count; i++)
			{
				foreach (var phraseWordViewContainer in _rows[i].WordsContainers)
				{
					if (phraseWordViewContainer.WordView.WordIndex == wordView.WordIndex)
						return i;
				}
			}

			return 0;
		}

		public void ScrollToSelectedPhraseElementIfRequired(PhraseWordViewContainer phraseWordViewContainer)
		{
			if (phraseWordViewContainer == null) return;

			var rowIndex = GetRowIndex(phraseWordViewContainer.WordView);
			ScrollToElementIfRequired(phraseWordViewContainer, rowIndex);
		}

		private void ScrollToElementIfRequired(PhraseWordViewContainer scrollElement, int indexForScroll)
		{
			if (scrollElement == null) return;

			UIExtensions.MoveScrollToElementAsync(_scrollRect, _currentContentVerticalLg.transform as RectTransform,
				_allRawsRectTransforms,
				indexForScroll, this.GetCancellationTokenOnDestroy(), true).Forget();
		}

		private void OnDestroy()
		{
			OnPlayTapSound = null;
			_allRawsRectTransforms?.Clear();
			_allWordsViewContainers?.Clear();
			_allRawsRectTransforms = null;
			_allWordsViewContainers = null;
		}
	}

	public class WordViewFabric
	{
		private readonly PhraseWordViewContainer _phraseWordViewPrefab;

		public WordViewFabric(PhraseWordViewContainer phraseWordViewPrefab)
		{
			_phraseWordViewPrefab = phraseWordViewPrefab;
		}

		public PhraseWordViewContainer GetWordViewContainer(WordData wordData, RectTransform parent = null)
		{
			var phraseWordView = Object.Instantiate(_phraseWordViewPrefab, parent);
			var position = ((RectTransform)phraseWordView.transform).anchoredPosition;
			((RectTransform)phraseWordView.transform).anchoredPosition = new Vector2(position.x, -2315);

			phraseWordView.Init(wordData);
			phraseWordView.gameObject.SetActive(true);

			return phraseWordView;
		}
	}
}
