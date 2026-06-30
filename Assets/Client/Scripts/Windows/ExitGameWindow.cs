using System;
using DG.Tweening;
using Severex.Core.Tools.Extensions;
using Severex.Localizations;
using TMPro;
using UnityEngine;

namespace Client.Windows
{
    public class ExitGameWindow : ExitWindow
    {
		[SerializeField] private TextMeshProUGUI _description;
        public void Initialize(Action onExit, Action onCancel)
        {
            base.Initialize(ExitType.Game, onExit, onCancel);
        }

		public override Sequence Close()
		{
			_windowsManager.CloseFast(this);

			return null;
		}

		protected override void ExitApp()
		{
			_description.text = LockitKey.EXIT_TEXT.Translate();
			base.ExitApp();
		}
		
		protected override void ExitGame()
		{
			_description.text = LockitKey.EXIT_TEXT.Translate();
			base.ExitGame();
		}
	}
}