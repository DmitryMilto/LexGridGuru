using System.Collections.Generic;
using System.IO;
using Client.DataManger.AppDataProvider;
using Client.Scripts.DataManger.Services.Interfaces;
using Client.Scripts.Routing;
using JetBrains.Annotations;
using Severex.Core.DataManager;
using UnityEditor;
using SettingsService = Client.Scripts.Game.SettingsService;

namespace Client.Scripts.DataManger.Services
{
	[UsedImplicitly]
	public class GlobalReinitService
	{
		private static readonly List<IGlobalReInitable> REINITABLE_ENTITIES = new();

		public static List<IGlobalReInitable> ReinitableEntities => REINITABLE_ENTITIES;

		public static void AddReinitableEntity(IGlobalReInitable entity)
		{
			if (!REINITABLE_ENTITIES.Contains(entity)) REINITABLE_ENTITIES.Add(entity);
		}
	}
}
