using System;
using System.Collections.Generic;
using System.IO;
using Client.Extensions;
using Client.Localizations;
using Client.Scripts.React.Data;
using Client.Scripts.React.Data.Backups;
using Client.Scripts.React.Enums;
using Client.Scripts.React.Extensions;
using Client.Scripts.React.Models;
using Client.Scripts.React.Models.PersistFiles;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.DataManager;
using Severex.Core.Localizations;
using Severex.Core.Tools;
using Random = UnityEngine.Random;

namespace Client.Scripts.React.Providers.Migrations
{
	[UsedImplicitly]
	public class MigrationLeaderboardProvider
	{
		private const string LEADERBOARD_PROGRESS_PATH_TEMPLATE = "leaderboard_{0}.bin";

		
		public string UserName { get; private set; }
		private string SavesPath =>
			Path.Combine(DM.PersistentPath, DM.MAIN_FOLDER, GameConstants.FileName.SAVES_FOLDER);

		private readonly IAsyncLocalStorage _localStorage;

		private Dictionary<SystemLanguageSeverex, LeaderBoardDataProgress> LeaderboardData { get; set; } =
			new Dictionary<SystemLanguageSeverex, LeaderBoardDataProgress>();

		public MigrationLeaderboardProvider(IAsyncLocalStorage localStorage)
		{
			_localStorage = localStorage;
		}

		public async UniTask GetLeaderboardDataAsync(
			TypeReactFolder folder, SystemLanguageSeverex language, int currentThemes = 0)
		{
			var file = await GetLeaderboardFile(folder, language);
			var (leaderboardData, userName) = SyncLeaderboardData(file, currentThemes);

			if (folder == TypeReactFolder.Persist)
			{
				UserName = userName;
			}
			
			LeaderboardData[language] = leaderboardData ?? new LeaderBoardDataProgress();
		}

		private async UniTask<ReactLeaderboard> GetLeaderboardFile(TypeReactFolder folder,
																   SystemLanguageSeverex language)
		{
			switch (folder)
			{
				case TypeReactFolder.Persist:

					var leaderBoard = await _localStorage.LoadAsync<PersistLeaderBoard>(TypeReactFolder.Persist,
										  ReactConstants.Persists.REACT_LEADERBOARD);

					return leaderBoard.ToReactLeaderboard();

				case TypeReactFolder.Backup:
					var localization = AppLocalization.GetLanguageString(language);

					var fileGoalsPath = Path.Combine(localization, ReactConstants.Backups.BackupLeaderboard);

					var leaderboardBackup =
						await _localStorage.LoadAsync<BackupLeaderboard>(TypeReactFolder.Backup, fileGoalsPath);

					return leaderboardBackup.LeaderBoard;

				case TypeReactFolder.Data:
				default:
					return null;
			}
		}

		private (LeaderBoardDataProgress, string) SyncLeaderboardData(ReactLeaderboard file, int currentThemes = 0)
		{
			DDebug.Log(
				$"[SyncLeaderboardData] Input file: UserName={file?.UserName}, UserPoints={file?.UserPoints}, LastLeaderboardUpdate={file?.LastLeaderboardUpdate}, LeaderboardUsersCount={file?.LeaderboardUsers?.Count}");

			var progress = new LeaderBoardDataProgress();
			progress.User ??= new LeaderBoardUserData();
			progress.LastUpdateLocal = UnixTimeStampToDateTime(file.LastLeaderboardUpdate);
			progress.User.Score = file.UserPoints;
			progress.User.Rank = currentThemes.GetRankByTopics();
			progress.User.CurrentTopics = currentThemes;

			if (file.LeaderboardUsers == null) return (progress, file.UserName);

			var bots = new List<LeaderBoardBotData>(file.LeaderboardUsers.Count);
			var botIds = new HashSet<int>();

			foreach (var leaderboardUser in file.LeaderboardUsers)
			{
				int id;

				do
				{
					id = Random.Range(1, 151);
				} while (botIds.Contains(id));

				var currentTopics = GetCurrentTopicFromPoints(leaderboardUser.Points);
				var rank = currentTopics.GetRankByTopics();

				var userData = new LeaderBoardBotData
				{
					MaxTopics = leaderboardUser.MaxLevel,
					Score = leaderboardUser.Points,
					CurrentTopics = currentTopics,
					Id = id,
					Rank = rank
				};

				bots.Add(userData);
			}

			progress.Bots.AddRange(bots);

			DDebug.Log(
				$"[SyncLeaderboardData] Progress: {{UserScore={progress.User.Score}, UserRank={progress.User.Rank}, UserCurrentTopics={progress.User.CurrentTopics}, BotsCount={progress.Bots.Count}}}, UserName: {file.UserName}");

			return (progress, file.UserName);
		}

		private int GetCurrentTopicFromPoints(int points)
		{
			int[] levelPoints = { 100, 100, 200 };
			var levels = 0;

			for (var i = 0; i < levelPoints.Length && points >= levelPoints[i]; i++)
			{
				points -= levelPoints[i];
				levels++;
			}

			if (points > 0)
			{
				levels += points / 500;
			}

			return levels;
		}

		private DateTime UnixTimeStampToDateTime(long? unixTimeStamp)
		{
			if (unixTimeStamp == null) return DateTime.MinValue;
			var dateTime = DateTimeOffset.FromUnixTimeMilliseconds(unixTimeStamp.Value).ToLocalTime().DateTime;

			return dateTime;
		}

		public async UniTask SaveLeaderboardData()
		{
			DDebug.Log($"[MigrationReactToUnityState] Save leaderboard data to files");

			var themesProgressFolder = Path.Combine(SavesPath, GameConstants.FileName.PROGRESS_SAVE_FOLDER);

			DM.InitFolder(SavesPath);
			DM.InitFolder(themesProgressFolder);

			var leaderboardSavePathTemplate = Path.Combine(themesProgressFolder, LEADERBOARD_PROGRESS_PATH_TEMPLATE);

			foreach (var leaderboardData in LeaderboardData)
			{
				DDebug.Log($"[MigrationReactToUnityState] Save leaderboard data for language {leaderboardData.Key}");
				var path = string.Format(leaderboardSavePathTemplate, leaderboardData.Key);

				await DM.Files.SaveProtobufAsync(leaderboardData.Value, path);
			}

			DDebug.Log($"[MigrationReactToUnityState] Leaderboard data saved to files");
		}
	}
}
