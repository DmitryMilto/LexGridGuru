using System;
using System.Collections.Generic;
using UnityEditorInternal;

namespace Editor.NPMPublisher.Models
{
    [Serializable]
    public class Dependency
    {
        public string Name;
        public string Version;
    }
    
    public class DependenciesViewModel
    {
        public List<Dependency> Dependencies = new List<Dependency>();
        public ReorderableList List;
        public bool Initialized = false;
    }
}