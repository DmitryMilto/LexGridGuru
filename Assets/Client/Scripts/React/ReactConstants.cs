using System.IO;
using Severex.Core.DataManager;
#if !UNITY_EDITOR
using UnityEngine;
#endif

namespace Client.Scripts.React
{
	public class ReactConstants
	{
		private static string ApplicationReact
		{
			get
			{
#if UNITY_EDITOR
				return Path.Combine(DM.PersistentPath, DM.MAIN_FOLDER, "ReactContainer");
#elif UNITY_ANDROID
				return Path.Combine("/data/user/0", Application.identifier, "files");

#elif UNITY_IOS
				return Path.Combine(Application.persistentDataPath, "Library", "Application Support",
					Application.identifier, "RCTAsyncLocalStorage_V1");
#endif
			}
		}

		public static string ApplicationReactPath => Path.Combine(ApplicationReact, "persistStore");
		public static string ApplicationReactBackupPath => Path.Combine(ApplicationReact, "backup");
		public static string ApplicationReactDataPath => Path.Combine(ApplicationReact, "data");

		public static class Persists
		{
#if UNITY_ANDROID
			private const string PERSIST_PREFIX = "persist-";
#elif UNITY_IOS
			private const string PERSIST_PREFIX = "persist:";
#endif
			public static string REACT_GAME = $"{PERSIST_PREFIX}game";
			public static string REACT_ANALYTICS = $"{PERSIST_PREFIX}analytics";
			public static string REACT_APP = $"{PERSIST_PREFIX}app";
			public static string REACT_BILLING = $"{PERSIST_PREFIX}billing";
			public static string REACT_LEADERBOARD = $"{PERSIST_PREFIX}leaderBoard";
			public static string REACT_LEVEL = $"{PERSIST_PREFIX}level";
			public static string REACT_REMOTE_CONFIG = $"{PERSIST_PREFIX}remoteConfig";
			public static string REACT_THEMES = $"{PERSIST_PREFIX}themes";
			public static string REACT_TUTORIAL = $"{PERSIST_PREFIX}tutorial";
		}

		public static class Backups
		{
			private const string LEADERBOARD = "leaderboards";
			private const string LEVEL = "level";
			private const string THEMES = "themes";
			
			public static string BackupLeaderboard => string.Format(Formats.FILE_FORMAT_DATA, LEADERBOARD);
			public static string BackupLevel => string.Format(Formats.FILE_FORMAT_DATA, LEVEL);
			public static string BackupThemes => string.Format(Formats.FILE_FORMAT_DATA, THEMES);
		}

		public static class Folders
		{
			public const string PATH_MAIN = "main";
		}

		public static class Formats
		{
			public const string DATE_YMD_FORMAT = "yyyy-MM-dd";
			public const string DATE_DM_FORMAT = "dd-MM";
			public const string DATE_YM_FORMAT = "yyyy-MM";

			public const string FILE_FORMAT_THEME = "{0}.theme";
			public const string FILE_FORMAT_DATA = "{0}.data";
		}
	}
}
