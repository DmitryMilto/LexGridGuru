using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI.Statistics
{
	public class StatisticView : MonoBehaviour
	{
		public struct ViewData
		{
			public Color Color;
			public string Title;
			public string CompletedText;
			public string SolvedText;
			public int CompletedCounter;
			public int SolvedCounter;
		}

		[Header("ForColors")]
		[SerializeField] private Image _containerImage;

		[SerializeField] private Image _completedImage;
		[SerializeField] private Image _solvedImage;

		[Header("ForText")]
		[SerializeField] private TextMeshProUGUI _titleText;

		[SerializeField] private TextMeshProUGUI _completedCounterText;
		[SerializeField] private TextMeshProUGUI _solvedCounterText;

		[SerializeField] private TextMeshProUGUI _completedText;
		[SerializeField] private TextMeshProUGUI _solvedText;

		public void Initialize(ViewData viewData)
		{
			_containerImage.color = viewData.Color;
			_completedImage.color = viewData.Color;
			_solvedImage.color = viewData.Color;

			_titleText.text = viewData.Title;
			_completedCounterText.text = viewData.CompletedText;
			_solvedCounterText.text = viewData.SolvedText;
			_completedText.text = viewData.CompletedCounter.ToString();
			_solvedText.text = viewData.SolvedCounter.ToString();
		}
	}
}
