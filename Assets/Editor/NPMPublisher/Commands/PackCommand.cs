using System;
using VContainer;

namespace Editor.NPMPublisher.Commands
{
    [InjectIgnore]
    public class PackCommand : CommandBase, IWorkingDirectoryProvider
    {
        private readonly string _packagePath;
        private readonly string _outputPath;
        
        public PackCommand(string packagePath, string outputPath)
        {
            _packagePath = packagePath;
            _outputPath = outputPath;
        }

        public override string BuildCommand()
        {
            var command = $"{Constants.PublisherConstants.NpmCommand} {Constants.PublisherConstants.PackCommand}" +
                          $" --pack-destination {_outputPath}";
            return command;
        }

        public string GetWorkingDirectory()
        {
            return _packagePath;
        }
    }

}