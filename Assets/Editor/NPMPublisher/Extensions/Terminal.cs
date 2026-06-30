using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Editor.NPMPublisher.Commands;

namespace Editor.NPMPublisher.Extensions
{
    public abstract class Terminal
    {
        public static string ExecuteCommand(ICommandPayload command)
        {
            var commandString = command.BuildCommand();
            var startInfo = new ProcessStartInfo()
            {
                FileName = "/bin/bash",
                UseShellExecute = false,
                RedirectStandardError = true,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                CreateNoWindow = true,
                Arguments = $"--login -c '{commandString}'",
            };
            if (command is IWorkingDirectoryProvider workingDirectoryProvider)
            {
                var workingDirectory = workingDirectoryProvider.GetWorkingDirectory();
                if (string.IsNullOrEmpty(workingDirectory))
                {
                    throw new InvalidOperationException("Working directory is null or empty.");
                }

                if (!Directory.Exists(workingDirectory))
                {
                    throw new InvalidOperationException($"Working directory does not exist: {workingDirectory}");
                }

                startInfo.WorkingDirectory = workingDirectory;
            }
            else
            {
                var workingDirectory = Environment.CurrentDirectory;
                startInfo.WorkingDirectory = workingDirectory;
            }
            
            var myProcess = new Process
            {
                StartInfo = startInfo,
                EnableRaisingEvents = true
            };

            var outputBuilder = new StringBuilder();
            var errorBuilder = new StringBuilder();

            myProcess.OutputDataReceived += (sender, args) =>
            {
                if (args.Data != null)
                {
                    outputBuilder.AppendLine(args.Data);
                }
            };

            myProcess.ErrorDataReceived += (sender, args) =>
            {
                if (args.Data != null)
                {
                    errorBuilder.AppendLine(args.Data);
                }
            };

            myProcess.Start();
            myProcess.BeginOutputReadLine();
            myProcess.BeginErrorReadLine();

            myProcess.WaitForExit();

            if (myProcess.ExitCode != 0)
            {
                throw new InvalidOperationException(outputBuilder.ToString() + errorBuilder.ToString());
            }

            var output = outputBuilder.ToString();
            UnityEngine.Debug.Log(output);
            return output;
        }
        
        public static async UniTask<string> ExecuteCommandAsync(ICommandPayload command, int timeoutSeconds = 10)
        {
            var commandString = command.BuildCommand();
            var startInfo = new ProcessStartInfo
            {
                FileName = "/bin/bash",
                UseShellExecute = false,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                RedirectStandardInput = true,
                CreateNoWindow = true,
                Arguments = $"--login -c \"{commandString}\""
            };

            if (command is IWorkingDirectoryProvider workingDirectoryProvider)
            {
                var workingDirectory = workingDirectoryProvider.GetWorkingDirectory();
                if (string.IsNullOrEmpty(workingDirectory) || !Directory.Exists(workingDirectory))
                    throw new InvalidOperationException("Invalid working directory.");

                startInfo.WorkingDirectory = workingDirectory;
            }
            else
            {
                startInfo.WorkingDirectory = Environment.CurrentDirectory;
            }

            var outputBuilder = new StringBuilder();
            var errorBuilder = new StringBuilder();

            var tcs = new UniTaskCompletionSource<string>();

            var process = new Process
            {
                StartInfo = startInfo,
                EnableRaisingEvents = true
            };

            process.OutputDataReceived += (_, args) =>
            {
                if (args.Data != null)
                    outputBuilder.AppendLine(args.Data);
            };

            process.ErrorDataReceived += (_, args) =>
            {
                if (args.Data != null)
                    errorBuilder.AppendLine(args.Data);
            };

            process.Exited += (_, _) =>
            {
                if (process.ExitCode == 0)
                {
                    tcs.TrySetResult(outputBuilder.ToString());
                }
                else
                {
                    tcs.TrySetException(new InvalidOperationException($"ExitCode: {process.ExitCode}\n{outputBuilder}\n{errorBuilder}"));
                }
            };
            
            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            
            return await tcs.Task.Timeout(TimeSpan.FromSeconds(timeoutSeconds));
        }

        public static string RunGitCommand(string args)
        {
            var psi = new ProcessStartInfo("git", args)
            {
                WorkingDirectory = Directory.GetCurrentDirectory(),
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            return process?.StandardOutput.ReadToEnd();
        }
    }
}