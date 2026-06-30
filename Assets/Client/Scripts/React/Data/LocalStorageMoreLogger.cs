#if REACT_LOCAL_STORAGE_MORE_LOGS
using Severex.Core.Tools;

namespace Client.Scripts.React.Data
{
	public sealed class LocalStorageMoreLogger
	{
		public const string DefineName = "REACT_LOCAL_STORAGE_MORE_LOGS";

		private readonly string _owner;
		private string _context = string.Empty;

		public LocalStorageMoreLogger(string owner)
		{
			_owner = owner;
		}

		public void AddContext(string context)
		{
			_context = context;
		}

		public void Step(int step, string message)
		{
			DDebug.Log($"[{_owner}][MoreLog]{GetContextPart()} [Step {step}] {message}");
		}

		private string GetContextPart() =>
			string.IsNullOrEmpty(_context) ? string.Empty : $"[{_context}]";
	}
}
#endif
