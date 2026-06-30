using System;
using DG.Tweening;
using Severex.Core.UI.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Game.Loadings
{
	public class LoadingLevelPopup : BaseLoadingWindow
	{
		[SerializeField] private Button _button;
		public event Action OnClose;

		protected override Sequence CloseNative()
		{
			OnClose?.Invoke();

			return base.CloseNative();
		}

		private void OnDestroy()
		{
			OnClose = null;
		}
	}
}
