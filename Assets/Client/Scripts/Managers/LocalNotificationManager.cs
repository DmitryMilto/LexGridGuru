using System;
using System.Collections.Generic;
using System.Linq;
using Client.Scripts.Data.Notifications;
using Client.Scripts.DataManger.Services;
using Client.Scripts.DataManger.Services.Interfaces;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Severex.Analytics;
using Severex.Core.Lives;
using Severex.Core.Localizations;
using Severex.Core.Session;
using Severex.RemoteConfig;
using Severex.Notifications;
using Severex.Core.Tools;
using Severex.Core.Tools.Extensions;
using Severex.Core.Versions;
using Severex.Localizations;
using Severex.Notifications;
using SeverexModules.Core.RemoteConfigs;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Client.Managers
{
	[UsedImplicitly]
	public class LocalNotificationManager : IGlobalReInitable, IDisposable
	{
		private readonly TimeSpan NightStart = new TimeSpan(22, 0, 0);
		private readonly TimeSpan NightEnd = new TimeSpan(10, 0, 0);

		private const int PLANING_TIMEOUT_NEW_SESSION = 5;
		private const int RANDOM_INTERVAL_FOR_NOTIFICATION = 15;
		private const int PLANING_TIMEOUT_ACTIVE_EVENTS = 5;
		private const int COUNT_DAYS_ONBOARDING_NOTIFICATIONS = 14;

		private readonly UserDataService _userDataService;
		private readonly HintNotificationHelper _hintNotificationHelper;
		private readonly ShopService _shopService;
		private readonly LivesController _livesController;

		private readonly List<NotificationInfo> _notifiactionsPlan = new List<NotificationInfo>();

		private readonly HashSet<int> REPEAT_IDS = new HashSet<int>
		{
			(int)NotificationId.Infinity + 0,
			(int)NotificationId.Infinity + 1,
			(int)NotificationId.Infinity + 2,
			(int)NotificationId.Infinity + 3,
			(int)NotificationId.Infinity + 4,
			(int)NotificationId.Infinity + 5,
			(int)NotificationId.Infinity + 6
		};

		private readonly string[] _titleInfinityNotification = new[]
		{
			LockitKey.NOTIFICATION_5_TITLE,
			LockitKey.NOTIFICATION_6_TITLE,
			LockitKey.NOTIFICATION_7_TITLE,
			LockitKey.NOTIFICATION_8_TITLE
		};

		private readonly string[] _bodiesInfinityNotification = new[]
		{
			LockitKey.NOTIFICATION_5_BODY,
			LockitKey.NOTIFICATION_6_BODY,
			LockitKey.NOTIFICATION_7_BODY,
			LockitKey.NOTIFICATION_8_BODY
		};

		private readonly string[] _titlesOnboardingNotification = new[]
		{
			LockitKey.NOTIFICATION_1_TITLE,
			LockitKey.NOTIFICATION_2_TITLE,
			LockitKey.NOTIFICATION_3_TITLE,
			LockitKey.NOTIFICATION_4_TITLE
		};

		private readonly string[] _bodiesOnboardingNotification = new[]
		{
			LockitKey.NOTIFICATION_1_BODY,
			LockitKey.NOTIFICATION_2_BODY,
			LockitKey.NOTIFICATION_3_BODY,
			LockitKey.NOTIFICATION_4_BODY
		};

		private readonly string[] _titlesHelperNotification = new[]
		{
			LockitKey.PROMT_NOTIFICATION_1_TITLE,
			LockitKey.PROMT_NOTIFICATION_2_TITLE,
			LockitKey.PROMT_NOTIFICATION_3_TITLE,
			LockitKey.PROMT_NOTIFICATION_4_TITLE
		};
		
		private readonly string[] _bodiesHelperNotification = new[]
		{
			LockitKey.PROMT_NOTIFICATION_1_BODY,
			LockitKey.PROMT_NOTIFICATION_2_BODY,
			LockitKey.PROMT_NOTIFICATION_3_BODY,
			LockitKey.PROMT_NOTIFICATION_4_BODY
		};

		private bool _isPlaningNotificationInProgress;
		private bool _isPlaningNotificationCompleted;

		private Coroutine _planingCoroutine;

		public event Action CallPermissionEvent;

		public LocalNotificationManager(UserDataService userDataService, HintNotificationHelper hintNotificationHelper,
										ShopService shopService, LivesController livesController)
		{
			_userDataService = userDataService;
			_hintNotificationHelper = hintNotificationHelper;
			_shopService = shopService;
			_livesController = livesController;
		}

		public void LoadData()
		{
			GlobalReinitService.AddReinitableEntity(this);

			if (_userDataService.TutorialCompleted)
			{
				DDebug.Log($"[LocalNotificationManager] Initializing notifications...");
				InitializeNotification();
			}
		}

		public void InitializeNotification()
		{
			DDebug.Log($"[LocalNotificationManager] Initializing Notifications Manager...");
			NotificationsManager.Instance.Initialize("crostic-guru-unity");

			NotificationsManager.Instance.DeleteNotificationChannel(
				"default_notification_channel_id"); // remove react native created channel

			PlaningAllNotifications();

#if UNITY_EDITOR
			CallPermissionEvent?.Invoke();
#endif
		}

		public void AddListener()
		{
			SessionManager.OnNewSession += PlaningAllNotifications;
			ApplicationPauseExecute.OnApplicationPauseEvent += OnAppPause;
			ApplicationPauseExecute.OnApplicationUnpauseEvent += OnAppUnpause;

			NotificationsManager.Instance.OnPermission += AcceptPermission;
			_shopService.OnChangeFreeHint += CreateFreeHintNotification;
			_livesController.VisibleValueChanged += OnLivesValueChanged;
		}

		public void Dispose()
		{
			SessionManager.OnNewSession -= PlaningAllNotifications;
			ApplicationPauseExecute.OnApplicationPauseEvent -= OnAppPause;
			ApplicationPauseExecute.OnApplicationUnpauseEvent -= OnAppUnpause;

			NotificationsManager.Instance.OnPermission -= AcceptPermission;
			_shopService.OnChangeFreeHint -= CreateFreeHintNotification;
			_livesController.VisibleValueChanged -= OnLivesValueChanged;
		}

		public UniTask ReInit(SystemLanguageSeverex language)
		{
			PlaningAllNotifications();
			CancelHelperNotification(true);

			return UniTask.CompletedTask;
		}

		private void PlaningAllNotifications()
		{
			ClearDisplayedNotifications();
			CancelAll();

			OnNewSession().Forget();
		}

		private void AcceptPermission(bool active)
		{
			CallPermissionEvent?.Invoke();

			if (!PlayerPrefs.HasKey("local_notification_permission_sent"))
			{
				PlayerPrefs.SetInt("local_notification_permission_sent", 1);

				AnalyticsManager.SendNotificationPermissionAction(
					NotificationsManager.Instance.IsNotificationsAllowed() ? "ok" : "cancel");
			}
		}

		private void OnAppUnpause()
		{
			ClearDisplayedNotifications();
			CancelHelperNotification();
		}

		private void OnAppPause()
		{
			CreateHelperNotification();
		}

		private async UniTask OnNewSession()
		{
			if (_isPlaningNotificationInProgress) return;

			_isPlaningNotificationInProgress = true;
			_isPlaningNotificationCompleted = false;

			await UniTask.Delay(PLANING_TIMEOUT_NEW_SESSION);

			CreateAppNotifications();

			_isPlaningNotificationCompleted = true;
			_isPlaningNotificationInProgress = false;
		}

		private void CreateAppNotifications()
		{
			var infinityNotifications = CreateInfinityNotifications();
			var baseNotification = CreateOnboardingNotifications();
			var hintNotification = CreateHintNotification();

			if (_notifiactionsPlan.Count != 0)
				_notifiactionsPlan.Clear();

#if RT_DEV && CHEATS
			_notifiactionsPlan.AddRange(CreateTestNotifications());
#endif
			_notifiactionsPlan.AddRange(infinityNotifications);
			_notifiactionsPlan.AddRange(baseNotification);

			if (hintNotification != null)
				_notifiactionsPlan.Add(hintNotification);

			InternalCreateNotificationsCoroutine(_notifiactionsPlan).Forget();
			ReplanLivesNotification();
		}

		private void OnLivesValueChanged(int _)
		{
			ReplanLivesNotification();
		}

		private void ReplanLivesNotification()
		{
			if (!TryGetFullRestoreTime(out var fullRestoreTime))
			{
				CancelLivesNotification();

				return;
			}

			CreateLivesNotification(fullRestoreTime);
		}

		private bool TryGetFullRestoreTime(out DateTime fullRestoreTime)
		{
			fullRestoreTime = default;

			if (!_livesController.IsActivated) return false;
			if (_livesController.Count >= _livesController.MaxLives) return false;
			if (_livesController.RestoreTimer is not { TotalSeconds: > 0 }) return false;

			var restoreTimePerLife = RemoteConfigManager.GetInt(CoreModuleRemoteKey.lives_restore_time);

			if (restoreTimePerLife <= 0) return false;

			var missingLives = _livesController.MaxLives - _livesController.Count;

			if (missingLives <= 0) return false;

			var totalRestoreTime = _livesController.RestoreTimer.Value +
								   TimeSpan.FromSeconds((missingLives - 1) * restoreTimePerLife);

			fullRestoreTime = DateTime.Now.Add(totalRestoreTime);

			return true;
		}

#if RT_DEV && CHEATS

		private List<NotificationInfo> CreateTestNotifications()
		{
			var list = new List<NotificationInfo>();
			var now = DateTime.Now;

			var titles = new[]
			{
				"Test Notification Shop",
				"Test Notification Game",
			};

			var bodies = new[]
			{
				"Body for Test Notification Shop",
				"Body for Test Notification Game",
			};

			var keys = new[]
			{
				GameConstants.DeepLinks.SHOP,
				GameConstants.DeepLinks.HELPERS
			};

			for (var i = 0; i < 2; i++)
			{
				var dataNotification =
					DateTime.Now.AddMinutes((i + 1) * 2);

				if (dataNotification > now)
				{
					var nofitication = CreateBaseNotification(NotificationId.Test + i, dataNotification,
						titles[i % titles.Length], bodies[i % bodies.Length], keys[i % bodies.Length]);

					list.Add(nofitication);
				}
			}

			return list;
		}

#endif

		private void ClearDisplayedNotifications()
		{
			if (_planingCoroutine != null) CoroutineManager.StopCoroutineStatic(_planingCoroutine);

			NotificationsManager.Instance.ClearAll();
		}

		private void CancelNotifications(params int[] ids)
		{
			for (var i = 0; i < ids.Length; i++)
			{
				DDebug.Log($"[Notification] CancelID: id = {ids[i]}, repeat = {IsRepeatById(ids[i])}");
				NotificationsManager.Instance.CancelID(ids[i], IsRepeatById(ids[i]));
			}
		}

		private void CancelAll()
		{
#if RT_DEV && CHEATS
			for (var i = (int)NotificationId.Test; i < (int)NotificationId.Test + 2; i++)
			{
				CancelNotifications(i);
			}
#endif
			CancelInfinityNotifications();
			CancelOnboardingNotifications();
			CancelHintNotification();
			CancelHelperNotification();
		}

		private async UniTask InternalCreateNotificationsCoroutine(List<NotificationInfo> notifications)
		{
			var nowTime = DateTime.Now;

			var innerNotifications = notifications.Where(notificationData =>
				notificationData.Time >= nowTime).ToList();

			for (var i = 0; i < innerNotifications.Count; i++)
			{
				InternalCreateNotification(innerNotifications[i]);
				await UniTask.Yield();
			}
		}

		private void InternalCreateNotification(NotificationInfo notification)
		{
#if FAST_NOTIFY
        double delta = (notification.Notification.TargetTime - DateTime.Now).TotalSeconds;
        if (delta > 10)
        {
            notification.Notification.TargetTime = DateTime.Now.AddSeconds(delta / 1440);
        }

        if (notification.Notification.RepeatIntervalType.HasValue)
        {
            notification.Notification.RepeatIntervalType = Notification.EnumTimeType.Minutes;
            notification.Notification.RepeatInterval = 1;
        }
#endif

			CancelNotifications(notification.Id);
			NotificationsManager.Instance.SendNotification(notification.Notification);

			if (NotificationsManager.Instance.IsNotificationsAllowed())
				DDebug.Log($"{notification.Id}: {notification}");
		}

		private bool IsRepeatById(int id) => REPEAT_IDS.Contains(id);

		private List<NotificationInfo> CreateInfinityNotifications()
		{
			var list = new List<NotificationInfo>();
			var now = DateTime.Now.Date;

			for (var day = 0; day < 7; day++)
			{
				var dataNotification =
					now.AddDays(day).AddHours(12).AddMinutes(UnityEngine.Random.Range(06, 16));

				var index = day % _titleInfinityNotification.Length;

				var infinity = CreateInfinityNotification(NotificationId.Infinity + day, dataNotification,
					_titleInfinityNotification[index].Translate(), _bodiesInfinityNotification[index].Translate(),
					_titleInfinityNotification[index]);

				list.Add(infinity);
			}

			return list;
		}

		private void CancelInfinityNotifications()
		{
			for (var day = 0; day < 7; day++)
			{
				var id = (int)NotificationId.Infinity + day;

				CancelNotifications(id);
			}
		}

		private List<NotificationInfo> CreateOnboardingNotifications()
		{
			var installData = VersionManager.InstallDateTime.Date;
			var list = new List<NotificationInfo>();
			var now = DateTime.Now.Date;

			// Получаем количество дней от установки
			var daysSinceInstall = (int)(now - installData).TotalDays;

			// Вычисляем текущий индекс уведомления
			var currentNotificationIndex = 0;

			for (var day = 0; day < daysSinceInstall && day < COUNT_DAYS_ONBOARDING_NOTIFICATIONS; day++)
			{
				currentNotificationIndex += day < 2 ? 1 : 2;
			}

			// Планируем уведомления только на сегодня
			var titleBodyIndex = currentNotificationIndex % _titlesOnboardingNotification.Length;

			for (var day = 0; day < COUNT_DAYS_ONBOARDING_NOTIFICATIONS; day++)
			{
				var baseDate = now.AddDays(day);

				if (day < 2)
				{
					var notifTime = baseDate.AddHours(20).AddMinutes(UnityEngine.Random.Range(6, 16));

					if (notifTime > now)
					{
						var index = titleBodyIndex % _titlesOnboardingNotification.Length;

						list.Add(CreateBaseNotification(NotificationId.Onboarding + day,
							notifTime, _titlesOnboardingNotification[index].Translate(),
							_bodiesOnboardingNotification[index].Translate(),
							_titlesOnboardingNotification[index]));
					}

					titleBodyIndex++;
				}
				else
				{
					for (var hourIdx = 0; hourIdx < 2; hourIdx++)
					{
						var hour = hourIdx == 0 ? 16 : 20;
						var notifTime = baseDate.AddHours(hour).AddMinutes(UnityEngine.Random.Range(6, 16));

						if (notifTime > now)
						{
							var index = titleBodyIndex % _titlesOnboardingNotification.Length;

							list.Add(CreateBaseNotification(NotificationId.Onboarding + day * 2 + hourIdx,
								notifTime, _titlesOnboardingNotification[index].Translate(),
								_bodiesOnboardingNotification[index].Translate(),
								_titlesOnboardingNotification[index]));
						}

						titleBodyIndex++;
					}
				}
			}

			return list;
		}

		private void CancelOnboardingNotifications()
		{
			for (var day = 0; day < COUNT_DAYS_ONBOARDING_NOTIFICATIONS; day++)
			{
				if (day < 2)
				{
					var id = (int)NotificationId.Onboarding + day;
					CancelNotifications(id);

					continue;
				}

				for (var hourIdx = 0; hourIdx < 2; hourIdx++)
				{
					var id = (int)NotificationId.Onboarding + day * 2 + hourIdx;

					CancelNotifications(id);
				}
			}
		}

		private void CreateFreeHintNotification(bool isAvailable)
		{
			if (isAvailable) return;

			var notification = CreateHintNotification();

			if (notification == null)
			{
				return;
			}

			CancelHintNotification();
			InternalCreateNotificationsCoroutine(new List<NotificationInfo>(1) { notification }).Forget();
		}

		private NotificationInfo CreateHintNotification()
		{
			var notificationTime = GetScheduledTime(_shopService.FreeHintLastAcceptDate, GameConstants.DeepLinks.SHOP);

			if (!notificationTime.HasValue)
			{
				DDebug.Log("[LocalNotificationManager] Hint notification not scheduled due to night time.");

				return null;
			}

			var title = LockitKey.NOTIFICATION_FREE_HINT_TITLE;
			var body = LockitKey.NOTIFICATION_FREE_HINT_BODY.Translate();

			var notification = CreateBaseNotification(NotificationId.Hint, notificationTime.Value,
				title.Translate(), body, title);

			return notification;
		}

		private void CancelHintNotification()
		{
			var id = (int)NotificationId.Hint;
			NotificationsManager.Instance.CancelID(id, false);
		}

		public void CreateHelperNotification()
		{
			if (_hintNotificationHelper.HasEmptyFields()) return;

			var notificationTime = GetScheduledTime(DateTime.Now.AddHours(2), GameConstants.DeepLinks.HELPERS);

			if (!notificationTime.HasValue)
			{
				DDebug.Log("[LocalNotificationManager] Helper notification not scheduled due to night time.");

				return;
			}

			var index = UnityEngine.Random.Range(0, 4);

			var body = string.Format(_bodiesHelperNotification[index].Translate(), _hintNotificationHelper.Letter,
				_hintNotificationHelper.Question);

			var notification = CreateBaseNotification(NotificationId.Helper, notificationTime.Value,
				_titlesHelperNotification[index].Translate(), body, _titlesHelperNotification[index]);

			CancelHelperNotification(true);
			InternalCreateNotificationsCoroutine(new List<NotificationInfo>(1) { notification }).Forget();
		}

		public void CancelHelperNotification(bool force = false)
		{
			if (!force && _hintNotificationHelper.HasEmptyFields()) return;
			var id = (int)NotificationId.Helper;
			NotificationsManager.Instance.CancelID(id, false);
		}

		// todo: детальнее пересмотреть условия отправки этой нотификации
		// чтобы не отправялось другие нотификации за/до 30 минут после этой 
		private void CreateLivesNotification(DateTime fullRestoreTime)
		{
			var notification = CreateLiveNotification(fullRestoreTime);

			if (notification == null)
			{
				return;
			}

			InternalCreateNotificationsCoroutine(new List<NotificationInfo>(1) { notification }).Forget();
		}

		private NotificationInfo CreateLiveNotification(DateTime fullRestoreTime)
		{
			var notificationTime = GetLivesScheduledTime(fullRestoreTime);

			var title = LockitKey.LIVE_NOTIFICATION_TITLE;
			var body = LockitKey.LIVE_NOTIFICATION_BODY.Translate();

			var notification = CreateBaseNotification(NotificationId.Live, notificationTime,
				title.Translate(), body, title);

			return notification;
		}

		public void CancelLivesNotification()
		{
			var id = (int)NotificationId.Live;
			NotificationsManager.Instance.CancelID(id, false);
		}

		// ----------- Private Methods ----------
		private NotificationInfo CreateInfinityNotification(NotificationId id, DateTime time, string title,
															string message, string key)
		{
			var data = new NotificationInfo()
			{
				Date = time.Date,
				Time = time,
				NotificationId = id,
				Id = (int)id,
				Notification = new Notification()
				{
					Id = (int)id,
					Title = title,
					Message = message,
					TargetTime = time,
					RepeatIntervalType = Notification.EnumTimeType.Weeks,
					InterruptionLevel = Notification.EnumInterruptionLevel.TimeSensitive,
					RepeatInterval = 1,
					Data = new Dictionary<string, string>()
					{
						{ "key", key },
						{ "notification_time", time.ToString("u") }
					}
				},
			};

			return data;
		}

		private NotificationInfo CreateBaseNotification(NotificationId id, DateTime time, string title,
														string message, string key)
		{
			var data = new NotificationInfo()
			{
				Date = time.Date,
				Time = time,
				NotificationId = id,
				Id = (int)id,
				Notification = new Notification()
				{
					Id = (int)id,
					Title = title,
					Message = message,
					TargetTime = time,
					InterruptionLevel = Notification.EnumInterruptionLevel.TimeSensitive,
					Data = new Dictionary<string, string>()
					{
						{ "key", key },
						{ "notification_time", time.ToString("u") }
					}
				},
			};

			return data;
		}

		private DateTime? GetScheduledTime(DateTime nowLocal, string scheduleType)
		{
			return scheduleType switch
			{
				GameConstants.DeepLinks.SHOP => GetHintScheduledTime(nowLocal),
				_ => GetDefaultScheduledTime(nowLocal)
			};
		}
		// ---------- Общие проверки ----------

		private bool IsInNightPeriod(TimeSpan timeOfDay) => timeOfDay >= NightStart || timeOfDay < NightEnd;

		// ---------- Правило по умолчанию ----------

		private DateTime? GetDefaultScheduledTime(DateTime nowLocal)
		{
			var current = nowLocal.TimeOfDay;

			if (IsInNightPeriod(current))
			{
				return null;
			}

			return nowLocal;
		}

		private DateTime? GetHintScheduledTime(DateTime targetTime)
		{
			var current = targetTime.TimeOfDay;

			if (!IsInNightPeriod(current))
			{
				return targetTime;
			}

			var target = GetMorningTimeAfterNight(targetTime, 10, 16, 20, useSameDayIfBeforeMorning: false);

			return target;
		}

		private DateTime GetLivesScheduledTime(DateTime fullRestoreTime)
		{
			var current = fullRestoreTime.TimeOfDay;

			if (!IsInNightPeriod(current))
			{
				return fullRestoreTime;
			}

			return GetMorningTimeAfterNight(fullRestoreTime, 10, 1, 10, useSameDayIfBeforeMorning: true);
		}

		private DateTime GetMorningTimeAfterNight(DateTime baseTime, int hour, int minMinuteInclusive,
												  int maxMinuteInclusive, bool useSameDayIfBeforeMorning)
		{
			var minutes = GetRandomMinuteInclusive(minMinuteInclusive, maxMinuteInclusive);
			var date = baseTime.Date;

			if (useSameDayIfBeforeMorning && baseTime.TimeOfDay < NightEnd)
			{
				return date.AddHours(hour).AddMinutes(minutes);
			}

			return date.AddDays(1).AddHours(hour).AddMinutes(minutes);
		}

		private int GetRandomMinuteInclusive(int minMinuteInclusive, int maxMinuteInclusive)
		{
			var min = Mathf.Min(minMinuteInclusive, maxMinuteInclusive);
			var max = Mathf.Max(minMinuteInclusive, maxMinuteInclusive);

			return UnityEngine.Random.Range(min, max + 1);
		}
	}
}
