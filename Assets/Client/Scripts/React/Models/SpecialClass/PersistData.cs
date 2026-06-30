using System;
using Client.Scripts.React.Serialization;
using Newtonsoft.Json;

namespace Client.Scripts.React.Models.SpecialClass
{
	[Serializable]
	public class PersistData
	{
		/// <summary>
		///     Служебная информация о состоянии сериализации.
		/// </summary>
		[JsonProperty("_persist"), JsonConverter(typeof(PersistStateConverter))]
		public PersistState Persist { get; set; } = new();
	}

	[Serializable]
	public class PersistState
	{
		[JsonProperty("version")] public int Version { get; set; } = -1;

		[JsonProperty("rehydrated")] public bool Rehydrated { get; set; } = true;
		
		public override string ToString() => JsonConvert.SerializeObject(this);
	}
}