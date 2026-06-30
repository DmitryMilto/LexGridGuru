using System;
using VContainer;

namespace Editor.NPMPublisher.Commands
{
    [InjectIgnore]
    public class WhoAmICommand : CommandBase
    {
        public override string BuildCommand()
        {
            var command = $"{Constants.PublisherConstants.NpmCommand} {Constants.PublisherConstants.WhoamiCommand}" +
                          $" --registry {Constants.PublisherConstants.ServerUrl}";
            return command;
        }
    }
}