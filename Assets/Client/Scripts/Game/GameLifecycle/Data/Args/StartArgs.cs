using System;

namespace Client.GameLifecycle.Data
{
    public struct StartArgs
    {
        public long LevelId;
		
        public int LevelIndex;
		public int LevelTotalMode;
		
        public string OpenFrom;
		public string ThemeName;
		public string ThemeId;

        public bool IsForceNewGame;

        public Action OnReady;
    }
}