using System;
using System.Collections.Generic;
using Client.GameLifecycle.Data;
using Client.Scripts.Data;
using Client.Scripts.DataManger;
using Client.Scripts.DataManger.Services;
using Client.Scripts.Game;
using Client.Scripts.Routing;
using Client.Scripts.Services;
using Client.Scripts.Windows;
using Client.Windows;
using JetBrains.Annotations;
using Scripts.UI.Elements.Themes;
using Severex.Core.Signaling.Base;
using Severex.Core.Tools;
using Severex.Core.Windows;
using VContainer;

namespace Client.Routing
{
	[UsedImplicitly]
	public class AppRouting
	{
		[Inject] public GameplayRouting Gameplay;
		[Inject] public DeeplinkRouting Deeplink;
		[Inject] public NotificationsRouting Notifications;
		[Inject] public OpsRouting Ops;
		[Inject] private AlertPopupsBehaviorService _alertPopupsBehaviorService;
		
		private MenuRouting _menuRouting;
		private DailyCompetitionService _dailyCompetitionService;

		[Inject]
		public void Construct(MenuRouting menuRouting, DailyCompetitionService dailyCompetitionService)
		{
			_menuRouting = menuRouting;
			_dailyCompetitionService = dailyCompetitionService;
			_dailyCompetitionService.SetOpenMenuCallback(OpenMainMenu);
		}

		public void OpenMainMenu()
		{
			_menuRouting.OpenMenuWindow();
		}

		public void OpenDailyCompetition(StartArgs args)
		{
			_dailyCompetitionService.OpenDailyCompetitionWindow(args);
		}
	}
}
