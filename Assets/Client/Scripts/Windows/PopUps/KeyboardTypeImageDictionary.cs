using System;
using Severex.SerializableDictionary;
using UnityEngine;

namespace Client.Scripts.Game
{
	[Serializable]
	public class KeyboardTypeImageDictionary : SerializableDictionary<KeyboardType, Sprite> { }
}
