using System;
using Severex.Legal;
using Severex.Core.Windows;
using UnityEngine;
using VContainer;

namespace Client.Windows
{
    public class CmpErrorWindowHandler: MonoBehaviour, IErrorView
    {
        [Inject] public WindowsManager WindowsManager;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        public void Show(GdprError error, Action onCloseView)
        {
            // WindowsManager.Open<NoInternetConnectionWindow>().Initialize(GameConstants.Analytics.Params.NoInternetKey);
        }
    }
}