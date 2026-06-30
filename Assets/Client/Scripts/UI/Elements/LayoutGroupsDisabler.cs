using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements
{
	public class LayoutGroupsDisabler : MonoBehaviour
	{
		[SerializeField] private List<HorizontalOrVerticalLayoutGroup> _layoutGroups;

		private void OnEnable()
		{
			DisableAfterSetPositions().Forget();
		}

		private async UniTaskVoid DisableAfterSetPositions()
		{
			for (var i = 0; i < _layoutGroups.Count; i++)
			{
				_layoutGroups[i].enabled = false;
			}
		}
	}
}
