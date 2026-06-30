using Severex.Core.Editor.Tools;
using Severex.Core.Tools.TMPro;
using UnityEditor;

namespace Client.Editor
{
    [CustomPropertyDrawer(typeof(FontsSystem.FontsForLanguagesSeverex))]
    public class AnySerializableDictionaryPropertyDrawer : SerializableDictionaryPropertyDrawer { }
}