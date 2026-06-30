using Client.Scripts.React.Data;
using Client.Scripts.React.Data.PersistFiles;
using Client.Scripts.React.Enums;
using System;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Gameplay;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Core.Lives;
using Severex.Core.Tools;

namespace Client.Scripts.React.Providers.Migrations
{
	[UsedImplicitly]
	public class MigrationLivesProvider
	{
		private const int MAX_LIVES = 5;
		private const int LIVES_TIMER_MINUTES = 30;
		private const int SECONDS_IN_MINUTE = 60;
		private const int MILLISECONDS_IN_SECOND = 1000;

		private const long ONE_LIFE_RESTORE_MILLISECONDS =
			(long)LIVES_TIMER_MINUTES * SECONDS_IN_MINUTE * MILLISECONDS_IN_SECOND;

		private readonly IAsyncLocalStorage _localStorage;
		private readonly LivesCurrencyManager _livesController;
		private readonly LivesDataModel _livesDataModel;

		public MigrationLivesProvider(IAsyncLocalStorage localStorage, LivesCurrencyManager livesController,
									  LivesDataModel livesDataModel)
		{
			_localStorage = localStorage;
			_livesController = livesController;
			_livesDataModel = livesDataModel;
		}

		public async UniTask SyncLives(UserData userData)
		{
			DDebug.Log($"[MigrationReactToUnityState] [Game Sync] Start migration react game data to unity");

			var file = await _localStorage.LoadAsync<PersistGame>(TypeReactFolder.Persist,
						   ReactConstants.Persists.REACT_GAME);

			if (file == null)
			{
				DDebug.Log($"[MigrationReactToUnityState] [Game Sync] Stop. React game data not found");

				return;
			}

			// TODO: реализовать сохранение жизней и его прогресса
			var lives = file.Lives;
			var livesRecoveryTimestamp = file.LivesRecoveryTimestamp ?? 0;

			var (lastRestoreTimestamp, restoredLives, currentLives) = CalculateLivesRestoreState(lives,
				livesRecoveryTimestamp);

			lives = currentLives;

			if (lives >= MAX_LIVES)
			{
				_livesDataModel.LastRestoreTime = DateTime.MinValue;
			}
			else
			{
				_livesDataModel.LastRestoreTime =
					DateTimeOffset.FromUnixTimeMilliseconds(lastRestoreTimestamp).LocalDateTime;
			}

			_livesDataModel.UnlimitedEndTime = DateTime.MinValue;
			_livesDataModel.SetHasLifeOnDeposit(false);

			_livesDataModel.Save();

			// todo: setting save
			userData.OneHandEnabled = file.OneHandGameplay;
			userData.HighlightCellsSelectionEnabled = file.HighlightCells;

			_livesController.Set(lives);

			DDebug.Log($"[MigrationReactToUnityState] [Game Sync] End migration react game data to unity");
		}

		private (long LastRestoreTimestamp, int RestoredLives, int CurrentLives) CalculateLivesRestoreState(int lives,
			long livesRecoveryTimestamp)
		{
			if (lives < 0)
			{
				lives = 0;
			}

			lives = Math.Min(lives, MAX_LIVES);

			var missingLives = MAX_LIVES - lives;
			var currentTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			var elapsedTime = currentTimestamp - livesRecoveryTimestamp;

			if (elapsedTime <= 0)
			{
				return (livesRecoveryTimestamp, 0, lives);
			}

			var restoredLives = (int)(elapsedTime / ONE_LIFE_RESTORE_MILLISECONDS);

			if (restoredLives > missingLives)
			{
				restoredLives = missingLives;
			}

			var currentLives = Math.Min(lives + restoredLives, MAX_LIVES);
			var lastRestoreTimestamp = livesRecoveryTimestamp + restoredLives * ONE_LIFE_RESTORE_MILLISECONDS;

			return (lastRestoreTimestamp, restoredLives, currentLives);
		}
	}
}
