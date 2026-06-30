using Google.Protobuf;
using UnityEngine;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Severex.Core.Tools;

namespace Client.Scripts.Cheats.CheatsExtensions
{
	public static class ProtobufLogExtensions
	{
		private static string ToReadableJson(this IMessage message, bool includeDefaultValues = false)
		{
			if (message == null) return null;

			var settings = new JsonFormatter.Settings(formatDefaultValues: includeDefaultValues);
			var rawJson = new JsonFormatter(settings).Format(message);

			// Pretty-print через Newtonsoft.Json
			try
			{
				var token = JToken.Parse(rawJson);
				return token.ToString(Formatting.Indented);
			}
			catch
			{
				// Возврат сырого JSON если парсинг не удался
				return rawJson;
			}
		}

		public static string ToDiagnostic(this IMessage message)
			=> message == null ? "<null>" : JsonFormatter.ToDiagnosticString(message);

		public static void LogReadable(this IMessage message, bool includeDefaultValues = false)
		{
			var pretty = message.ToReadableJson(includeDefaultValues);
			DDebug.Log(pretty);
		}
	}
}
