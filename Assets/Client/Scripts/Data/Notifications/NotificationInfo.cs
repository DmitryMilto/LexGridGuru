using System;
using Severex.Notifications;

namespace Client.Scripts.Data.Notifications
{
	public class NotificationInfo
	{
		public int Id;
		public NotificationId NotificationId;
		public DateTime Time;
		public DateTime Date;
		public Notification Notification;

		public override string ToString() => Notification.ToString();
	}
}
