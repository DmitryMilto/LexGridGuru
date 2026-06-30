using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Editor.NPMPublisher.Commands
{
    public class PublishCommand : CommandBase
    {
        private readonly string _packagePath;
		private readonly string _version;

        public PublishCommand(string packagePath, string version)
		{
			_packagePath = packagePath;
			_version = version;
		}

        public override string BuildCommand()
        {
            var command = $"{Constants.PublisherConstants.NpmCommand} {Constants.PublisherConstants.PublishCommand}" +
                          $" {_packagePath}" +
                          $" --registry {Constants.PublisherConstants.ServerUrl}";
			
			var prereleaseLabel = GetPrereleaseLabel();
			if (!string.IsNullOrEmpty(prereleaseLabel))
			{
				command += $" --tag {prereleaseLabel}";
			}
			
            return command;
        }
		
		private string GetPrereleaseLabel()
		{
			var match = Regex.Match(_version, @"-(?<labels>[0-9A-Za-z\.\-]+)\.+");
			
			return !match.Success ? null : match.Groups["labels"].Value;
		}
    }
}