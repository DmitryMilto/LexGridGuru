using Client.Scripts.Game;
using Severex.Core.Editor.Tools;
using UnityEditor;

namespace Client.Editor
{
	[CustomPropertyDrawer(typeof(KeyboardTypeImageDictionary))]
	public class KeyboardTypeImageDictionaryPropertyDrawer : SerializableDictionaryPropertyDrawer
	{
	}
}
