using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Editor.NPMPublisher.Extensions;

namespace Editor.NPMPublisher.Models
{
    public class GitChangesModel
    {
        public bool Expanded;
        public readonly List<GitChangeExntry> Changes;
        
        public bool HasChanges => Changes is { Count: > 0 };
        
        public GitChangesModel (string path)
        {
            Changes = new List<GitChangeExntry>();
            Changes = GetGitChanges(path);
        }
        
        private List<GitChangeExntry> GetGitChanges(string modulePath)
        {
            var output = Terminal.RunGitCommand($"status --porcelain -- \"{modulePath}\"");

            return output
                .Split('\n')
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(ParseGitStatusLine)
                .Where(entry => entry != null)
                .ToList();
        }
        
        private GitChangeExntry ParseGitStatusLine(string line)
        {
            if (string.IsNullOrWhiteSpace(line) || line.Length < 4)
                return null;

            var code = line[..2].Trim();
            var path = line[3..].Trim().Replace("\\", "/");

            var type = code switch
            {
                "M" or " M" or "MM" => "Modified",
                "A" or "A " => "Added",
                "D" or " D" => "Deleted",
                "R" or " R" => "Renamed",
                "??" => "Untracked",
                _ => "Other"
            };

            return new GitChangeExntry { Path = path, Type = type };
        }
    }
    
    public class GitChangeExntry
    {
        public string Path;
        public string Type;
    }
}