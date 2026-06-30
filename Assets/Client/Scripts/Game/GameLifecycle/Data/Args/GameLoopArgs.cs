using System.Collections.Generic;
using Client.Protobuf;
using Client.Scripts.Data;
using Client.Scripts.Data.Levels;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Gameplay;
using Client.Windows;

namespace Client.GameLifecycle.Data
{
	public struct GameLoopArgs
	{
		public bool ContinueGame { get; set; }
		public int LivesCount { get; set; }
		public bool RestoreLive { get; set; }
		public bool IsKeyboardInitialized { get; set; }

		public List<string> ScrollWords { get; set; }
		public List<string> PhraseWords { get; set; }
		public ThemeLevel Level { get; set; }
		public DefaultLevelData LevelData { get; set; }
		public LettersMapping LettersMapping { get; set; }
		public GameWindow GameWindow { get; set; }
	}
}
