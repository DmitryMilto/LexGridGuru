using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Editor.NPMPublisher.Commands;
using Editor.NPMPublisher.Extensions;
using Newtonsoft.Json.Linq;

namespace Editor.NPMPublisher.Models
{
    [Serializable]
    public class PackageInfoModel
    {
        public string name;
        public string version;
        public string displayName;
        public string description;
        public string unity;
        public string unityRelease;
        public string documentationUrl;
        public string changelogUrl;
        public string licensesUrl;
        public Dictionary<string, string> dependencies;
        public string[] keywords;
        public PackageAuthor author;
        public UpmInfo _upm;
        public bool hideInEditor;
    }

    [Serializable]
    public class PackageAuthor
    {
        public string name;
        public string email;
        public string url;
    }

    [Serializable]
    public class UpmInfo
    {
        public string changelog;
    }

    public class PackageViewModel
    {
        public readonly PackageInfoModel InfoModel;
        public string Path;
        
        public readonly SemanticVersion NewVersion;
        public readonly List<SemanticVersion> ServerVersions;
        
        public ChangelogViewModel Changelog => _changelog ??= new ChangelogViewModel(Path + "/CHANGELOG.md");
        private ChangelogViewModel _changelog;
        
        public GitChangesModel GitChanges => _gitChanges ??= new GitChangesModel(Path);
        private GitChangesModel _gitChanges;
        
        public DependenciesViewModel DependencyViewModel => _dependencies ??= new DependenciesViewModel();
        private DependenciesViewModel _dependencies;
        
        public List<PackageViewModel> ReverseDependencies => _reverseDependencies;
        private List<PackageViewModel> _reverseDependencies;
        
        public Dictionary<PackageViewModel, bool> SelectedReverseDependencies => _selectedReverseDependencies;
        private Dictionary<PackageViewModel, bool> _selectedReverseDependencies = new();

        public Dictionary<string, bool> FieldsStates { get; } = new();
        public Dictionary<string, bool> FoldoutStates { get; } = new();

        public PackageViewModel(PackageInfoModel infoModelModel)
        {
            InfoModel = infoModelModel;
            InfoModel._upm = null;

            NewVersion = new SemanticVersion(InfoModel.version);
            ServerVersions = new List<SemanticVersion>();
            LoadServerVersionsAsync().Forget();
        }

        private async UniTaskVoid LoadServerVersionsAsync()
        {
            ServerVersions.Clear();

            string versionsJson;
            try
            {
                var viewCommand = new ViewCommand(InfoModel.name);
                versionsJson = await Terminal.ExecuteCommandAsync(viewCommand);
            }
            catch (Exception e)
            {
                return;
            }

            var json = JObject.Parse(versionsJson);

            if (json["versions"] is not JArray versionsArray) return;
            
            foreach (var version in versionsArray)
            {
                var semanticVersion = new SemanticVersion(version.ToString());
                ServerVersions.Add(semanticVersion);
            }
        }

        public bool ValidateNewVersion()
        {
            if (ServerVersions.Count == 0)
            {
                return true;
            }
            else
            {
                foreach (var serverVersion in ServerVersions)
                {
                    if (string.Compare(serverVersion.ToString(), NewVersion.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public void LoadReverseDependencies(List<PackageViewModel> allPackages)
        {
            _reverseDependencies = allPackages
                .Where(p => p.InfoModel.dependencies?.ContainsKey(InfoModel.name) == true)
                .ToList();
            _selectedReverseDependencies = _reverseDependencies.ToDictionary(p => p, _ => false);
        }
        
        public void SaveDependencies()
        {
            if (DependencyViewModel == null) return;

            InfoModel.dependencies = DependencyViewModel.Dependencies
                .Where(d => !string.IsNullOrWhiteSpace(d.Name))
                .ToDictionary(d => d.Name, d => d.Version);
        }
    }
    
    public class SemanticVersion
    {
        public int Major;
        public int Minor;
        public int Patch;
        public string Postfix;

        public SemanticVersion(string version)
        {
            var parts = version.Split('-', 2);
            var numbers = parts[0].Split('.');

            Major = int.Parse(numbers[0]);
            Minor = int.Parse(numbers[1]);
            Patch = int.Parse(numbers[2]);
            Postfix = parts.Length > 1 ? parts[1] : null;
        }
        
        public void BumpPatch()
        {
            Patch++;
        }

        public void BumpMinor()
        {
            Minor++;
            Patch = 0;
        }

        public void BumpMajor()
        {
            Major++;
            Minor = 0;
            Patch = 0;
        }

        public override string ToString()
        {
            return $"{Major}.{Minor}.{Patch}" + (string.IsNullOrEmpty(Postfix) ? "" : $"-{Postfix}");
        }
    }
}