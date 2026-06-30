using System;
using UnityEngine;
using VContainer;

namespace Editor.NPMPublisher.Commands
{
    [InjectIgnore]
    public class ViewCommand : CommandBase
    {
        private readonly string _packageName;

        public ViewCommand(string packageName)
        {
            _packageName = packageName;
        }

        public override string BuildCommand()
        {
            var command = $"{Constants.PublisherConstants.NpmCommand} {Constants.PublisherConstants.ViewCommand}" +
                          $" {_packageName} --registry {Constants.PublisherConstants.ServerUrl} --json";
            return command;
        }
    }
}