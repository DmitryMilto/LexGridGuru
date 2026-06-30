using System;
using JetBrains.Annotations;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class RealTimeNewDayCheckService : IDisposable
	{
		private const string LAST_ACTIVE_DATE_KEY = "lad";
		private DateTime _lastActiveDate;

		public event Action OnNewDayDetectedInRealTime;

		public void Init()
		{
			_lastActiveDate = PlayerPrefsExtensions.GetDate(LAST_ACTIVE_DATE_KEY);

			StartListenNewDayChecking();
			ApplicationPauseExecute.OnApplicationPauseEvent += StopListenNewDayChecking;
			ApplicationPauseExecute.OnApplicationUnpauseEvent += StartListenNewDayChecking;
		}

		private void StartListenNewDayChecking()
		{
			DDebug.Log("[RealTimeNewDayCheckService] Start listening new day checking.");
			MainTimer.EveryRealtimeSecondTime += CheckForNewDay;
			SetTodayDateAndSave();
		}

		private void StopListenNewDayChecking()
		{
			DDebug.Log("[RealTimeNewDayCheckService] Stop listening new day checking.");
			MainTimer.EveryRealtimeSecondTime -= CheckForNewDay;
		}

		private void CheckForNewDay()
		{
			if (_lastActiveDate.Date >= DateTime.Now.Date) return;

			OnNewDayDetectedInRealTime?.Invoke();
			SetTodayDateAndSave();
		}

		private void SetTodayDateAndSave()
		{
			_lastActiveDate = DateTime.Today;
			PlayerPrefsExtensions.SetDate(LAST_ACTIVE_DATE_KEY, _lastActiveDate);
		}

		public void Dispose()
		{
			MainTimer.EveryRealtimeSecondTime -= CheckForNewDay;
			ApplicationPauseExecute.OnApplicationPauseEvent -= StopListenNewDayChecking;
			ApplicationPauseExecute.OnApplicationUnpauseEvent -= StartListenNewDayChecking;
		}

		public void UpdateDateAfterNewSession() => SetTodayDateAndSave();
	}
}
