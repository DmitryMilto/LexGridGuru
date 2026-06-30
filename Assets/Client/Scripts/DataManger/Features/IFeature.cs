using Client.Scripts.Data.Features;
using JetBrains.Annotations;

namespace Client.Scripts.DataManger
{
	public interface IFeature
	{
		public FeatureType FeatureType { get; }

#if RT_DEV && CHEATS
		public void CheatSetState(bool? state);
		public void CheatSetGroupKey([CanBeNull] string groupKey);
#endif
	}
}
