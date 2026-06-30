using System;
using System.Collections.Generic;
using System.Globalization;
using JetBrains.Annotations;
using Severex.Core.Tools;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class DeepLinkDataService
	{
		private string _key;
		private string _notificationTime;
		private string _lastHandledSignature;

		public event Action OnDeepLinkReceived;

		public bool IsAnythingToShow(string placement)
		{
			DDebug.Log($"[DeepLinkDataService] IsAnythingToShow: {placement} and key {_key}");

			if (string.IsNullOrEmpty(_key))
			{
				return false;
			}

			var checking = _key.Contains(placement);

			if (checking)
				_key = string.Empty;

			return checking;
		}

		public DateTime GetNotificationTime()
		{
			if (string.IsNullOrEmpty(_notificationTime) || !DateTime.TryParseExact(_notificationTime,
					"u",
					CultureInfo.InvariantCulture,
					DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
					out var result)) return DateTime.MinValue;

			return result.Date;
		}

		public void OnReceiveDynamicLinkHandle(string deepLinkType, Dictionary<string, string> query)
		{
			if (query == null)
			{
				DDebug.Log("[DeepLinkDataService] OnReceiveDynamicLinkHandle: query is null");
				return;
			}

			DDebug.Log("[DeepLinkDataService] OnReceiveDynamicLinkHandle type: " + deepLinkType);
			query.TryGetValue("key", out var key);
			query.TryGetValue("notification_time", out var notificationTime);
			key = DecodeQueryValue(key);
			notificationTime = DecodeQueryValue(notificationTime);

			if (string.IsNullOrWhiteSpace(key))
			{
				DDebug.Log("[DeepLinkDataService] OnReceiveDynamicLinkHandle: key is empty");
				return;
			}

			var signature = $"{deepLinkType}|{key}|{notificationTime}";

			if (string.Equals(_lastHandledSignature, signature, StringComparison.Ordinal))
			{
				DDebug.Log("[DeepLinkDataService] OnReceiveDynamicLinkHandle: duplicate payload ignored");
				return;
			}

			_lastHandledSignature = signature;
			_key = key;
			_notificationTime = notificationTime;

			DDebug.Log(
				$"[DeepLinkDataService] OnReceiveDynamicLinkHandle: key={key}, notification_time={notificationTime}");

			OnDeepLinkReceived?.Invoke();
			// AnalyticsController.Instance.OpenedByNotification(key, notificationTime);
		}

		private static string DecodeQueryValue(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return value;
			}

			return Uri.UnescapeDataString(value.Replace("+", "%20"));
		}
	}
}
