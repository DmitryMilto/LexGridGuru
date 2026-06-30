using System;
using System.Threading;
using ClientMigration.Scripts.UI.Elements;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI.Elements.TopPanels
{
	[RequireComponent(typeof(CanvasGroup))]
	public class DefaultTopPanel : ATopPanel
	{
		[SerializeField] private Button _backButton;
		[SerializeField] private TMP_Text _titleText;

		public Button BackButton => _backButton;
		public TMP_Text TitleText => _titleText;

		protected override void RemoveAllListeners()
		{
			KillAnimations();
			base.RemoveAllListeners();
			_backButton?.onClick.RemoveAllListeners();
		}

		private void KillAnimations()
		{
			CanvasGroup?.DOKill();
			ContainerRectTransform?.DOKill();
		}
	}
}
