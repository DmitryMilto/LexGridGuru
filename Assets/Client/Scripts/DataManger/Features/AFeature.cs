using System;
using Client.Scripts.Data.Features;
using JetBrains.Annotations;

namespace Client.Scripts.DataManger
{
	// TODO: delete interface and generic after change way to get features from firebase to server
	public abstract class AFeature<T> : IFeature
	{
		private string _groupKey;
		public abstract FeatureType FeatureType { get; }
		public abstract bool IsEnabled { get; }

		public string GroupKey
		{
			get
			{
				return
#if RT_DEV && CHEATS
					CheatGroupKey ??
#endif
					_groupKey;
			}
			protected set => _groupKey = value;
		}

#if RT_DEV && CHEATS
		[CanBeNull] protected string CheatGroupKey { get; set; }
		protected bool? CheatEnabled { get; set; }

#endif
		public abstract void HandleFeatureStateChange();
		public abstract bool TrySetNewValue(T newValue);

#if RT_DEV && CHEATS
		public void CheatSetState(bool? state) => CheatEnabled = state;
		public void CheatSetGroupKey(string groupKey) => CheatGroupKey = groupKey;
#endif
	}
}
