using System.Collections.Generic;
using Client.UI.Statistics;
using Severex.Core.Windows;
using UnityEngine;

namespace Client.Scripts.Game.Statistics
{
	public class StatisticsPopup : BaseWindowAnimatedMultiple
	{
		[SerializeField] private List<StatisticView> _statisticViews;

		public void Initialize(List<StatisticView.ViewData> statistics)
		{
			for (int i = 0; i < _statisticViews.Count; i++)
			{
				if (i < statistics.Count)
				{
					_statisticViews[i].gameObject.SetActive(true);
					_statisticViews[i].Initialize(statistics[i]);
				}
				else
				{
					_statisticViews[i].gameObject.SetActive(false);
				}
			}
		}
	}
}
