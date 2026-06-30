using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace Client.Scripts.Tools
{
	[UsedImplicitly]
	public class AssetsFabric
	{
		public T Instantiate<T>(T prefab, Transform parent = null) where T : Object
		{
			if (prefab == null)
			{
				Debug.LogError("[AssetsFabric] Prefab is null.");

				return null;
			}

			var instance = Object.Instantiate(prefab, parent);

			if (instance == null)
			{
				Debug.LogError($"[AssetsFabric] Failed to instantiate prefab: {prefab.name}");

				return null;
			}

			instance.name = prefab.name;

			return instance;
		}

		public List<T> Instantiate<T>(T prefab, int count, Transform parent = null) where T : Object
		{
			if (prefab == null)
			{
				Debug.LogError("[AssetsFabric] Prefab is null.");

				return null;
			}

			var instances = new List<T>(count);

			for (int i = 0; i < count; i++)
			{
				var instance = Object.Instantiate(prefab, parent);

				if (instance == null)
				{
					Debug.LogError($"[AssetsFabric] Failed to instantiate prefab: {prefab.name}");

					continue;
				}

				instance.name = prefab.name + $"_{i}";
				instances.Add(instance);
			}

			return instances;
		}
	}
}
