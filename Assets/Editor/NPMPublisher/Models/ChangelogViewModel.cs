using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using System;
using System.Collections.Generic;

namespace Editor.NPMPublisher.Models
{
    public enum ChangeType { Added, Changed, Fixed }

    [Serializable]
    public struct Change
    {
        public ChangeType Type;
        public string Description;

        public Change(ChangeType type, string description)
        {
            Type = type;
            Description = description;
        }
    }
    
    public class ChangelogViewModel
    {
        public string Path { get; }

        public string loadedText;
        public Vector2 scroll;

        public List<Change> changes = new();
        public ReorderableList list;

        public bool Expanded;

        private bool _initialized = false;

        public ChangelogViewModel(string path)
        {
            Path = path;
        }

        public void Init()
        {
            if (_initialized) return;

            loadedText = System.IO.File.Exists(Path)
                ? System.IO.File.ReadAllText(Path)
                : null;

            changes = new List<Change>();
            list = new ReorderableList(changes, typeof(Change), true, true, true, true)
                {
                    drawHeaderCallback = rect =>
                    {
                        EditorGUI.LabelField(rect, "New Changes");
                    },
                    drawElementCallback = (rect, index, _, __) =>
                    {
                        var el = changes[index];
                        float typeWidth = 100;

                        el.Type = (ChangeType)EditorGUI.EnumPopup(
                            new Rect(rect.x, rect.y + 2, typeWidth, EditorGUIUtility.singleLineHeight),
                            el.Type
                        );

                        el.Description = EditorGUI.TextField(
                            new Rect(rect.x + typeWidth + 5, rect.y + 2, rect.width - typeWidth - 5, EditorGUIUtility.singleLineHeight),
                            el.Description
                        );

                        changes[index] = el;
                    }
                };

            _initialized = true;
        }
    }
}