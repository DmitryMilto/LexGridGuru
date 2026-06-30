using System;
using Client.Protobuf;
using Client.Scripts.Data.Levels;
using Client.Windows;
using UnityEngine;

namespace Client.GameLifecycle.Data
{
    public struct WinArgs
    {
        public Action OnShowed;
        public ThemeLevel Level;
        public GameWindow GameWindow;
		public Texture2D FactImageTexture;
		public bool IsTutorial;
		public bool IsNineOrMoreSymbolsInAnswer;
	}
}