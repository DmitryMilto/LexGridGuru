using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Client.Scripts.React.Models.PersistFiles;
using Client.Scripts.React.Models.SpecialClass;
using Severex.Core.Tools;

namespace Client.Scripts.React.Serialization
{
	// Persist _persist converters
	public class PersistStateConverter : JsonConverter<PersistState>
	{
		public override PersistState ReadJson(JsonReader reader, Type objectType, PersistState existingValue,
											  bool hasExistingValue, JsonSerializer serializer)
		{
			if (reader.TokenType == JsonToken.Null) return new PersistState();

			try
			{
				var token = JToken.Load(reader);

				if (token.Type == JTokenType.Object)
					return token.ToObject<PersistState>(serializer) ?? new PersistState();

				if (token.Type == JTokenType.String)
				{
					var raw = token.Value<string>();

					if (string.IsNullOrWhiteSpace(raw)) return new PersistState();

					try
					{
						if ((raw.StartsWith("{") && raw.EndsWith("}")) || (raw.StartsWith("\"") && raw.EndsWith("\"")))
						{
							if (raw.Length > 1 && raw[0] == '"' && raw[^1] == '"')
								raw = raw.Substring(1, raw.Length - 2);

							var obj = JsonConvert.DeserializeObject<PersistState>(raw);

							if (obj != null) return obj;
						}
					}
					catch (Exception ex)
					{
						DDebug.LogWarning($"PersistStateConverter parse error: {ex.Message}");
					}

					if (int.TryParse(raw, out var version))
						return new PersistState { Version = version, Rehydrated = true };

					return new PersistState();
				}

				if (token.Type == JTokenType.Integer)
					return new PersistState { Version = token.Value<int>(), Rehydrated = true };
			}
			catch (Exception ex)
			{
				DDebug.LogWarning($"PersistStateConverter read error: {ex.Message}");
			}

			return new PersistState();
		}

		public override void WriteJson(JsonWriter writer, PersistState value, JsonSerializer serializer)
		{
			var obj = new JObject { ["version"] = value?.Version ?? -1, ["rehydrated"] = value?.Rehydrated ?? true };
			// запись как строка JSON
			writer.WriteValue(obj.ToString(Formatting.None));
		}
	}
	
	// Flexible list & dictionary converters
	public class FlexibleListConverter<T> : JsonConverter<List<T>>
	{
		public override List<T> ReadJson(JsonReader reader, Type objectType, List<T> existingValue,
										 bool hasExistingValue, JsonSerializer serializer)
		{
			try
			{
				if (reader.TokenType == JsonToken.Null) return new List<T>();

				// Some legacy React payloads store "openSymbols" as boolean false instead of array.
				// Treat non-null booleans as "no symbols" to keep migration resilient.
				if (reader.TokenType == JsonToken.Boolean) return new List<T>();

				if (reader.TokenType == JsonToken.StartArray)
					return JArray.Load(reader).ToObject<List<T>>(serializer) ?? new List<T>();

				if (reader.TokenType == JsonToken.String)
				{
					var raw = (string)reader.Value;

					if (string.IsNullOrWhiteSpace(raw) || raw == "null" || raw == "[]") return new List<T>();

					raw = raw.Trim();

					if (raw.StartsWith("[") && raw.EndsWith("]"))
					{
						try
						{
							return JsonConvert.DeserializeObject<List<T>>(raw) ?? new List<T>();
						}
						catch
						{
							return new List<T>();
						}
					}

					return new List<T>();
				}

				if (reader.TokenType == JsonToken.StartObject)
				{
					var obj = JObject.Load(reader).ToObject<T>(serializer);

					return obj != null ? new List<T> { obj } : new List<T>();
				}
			}
			catch
			{
				return new List<T>();
			}

			return new List<T>();
		}

		public override void WriteJson(JsonWriter writer, List<T> value, JsonSerializer serializer) =>
			serializer.Serialize(writer, value ?? new List<T>());
	}

	public class FlexibleDictionaryConverter<TKey, TValue> : JsonConverter<Dictionary<TKey, TValue>>
	{
		public override Dictionary<TKey, TValue> ReadJson(JsonReader reader, Type objectType,
														  Dictionary<TKey, TValue> existingValue, bool hasExistingValue,
														  JsonSerializer serializer)
		{
			try
			{
				if (reader.TokenType == JsonToken.Null) return new Dictionary<TKey, TValue>();

				if (reader.TokenType == JsonToken.StartObject)
					return JObject.Load(reader).ToObject<Dictionary<TKey, TValue>>(serializer) ??
						   new Dictionary<TKey, TValue>();

				if (reader.TokenType == JsonToken.String)
				{
					var raw = (string)reader.Value;

					if (string.IsNullOrWhiteSpace(raw) || raw == "null" || raw == "{}")
						return new Dictionary<TKey, TValue>();

					raw = raw.Trim();

					if (raw.StartsWith("{") && raw.EndsWith("}"))
					{
						try
						{
							return JsonConvert.DeserializeObject<Dictionary<TKey, TValue>>(raw) ??
								   new Dictionary<TKey, TValue>();
						}
						catch
						{
							return new Dictionary<TKey, TValue>();
						}
					}

					return new Dictionary<TKey, TValue>();
				}
			}
			catch
			{
				return new Dictionary<TKey, TValue>();
			}

			return new Dictionary<TKey, TValue>();
		}

		public override void WriteJson(JsonWriter writer, Dictionary<TKey, TValue> value, JsonSerializer serializer) =>
			serializer.Serialize(writer, value ?? new Dictionary<TKey, TValue>());
	}

	// Primitive flexible converters
	public class FlexibleNullableIntConverter : JsonConverter<int?>
	{
		public override int? ReadJson(JsonReader reader, Type objectType, int? existingValue, bool hasExistingValue,
									  JsonSerializer serializer)
		{
			if (reader.TokenType == JsonToken.Null) return null;
			if (reader.TokenType == JsonToken.Integer) return Convert.ToInt32(reader.Value);

			if (reader.TokenType == JsonToken.String)
			{
				var s = (string)reader.Value;

				if (string.IsNullOrWhiteSpace(s) || s == "null") return null;
				if (int.TryParse(s, out var v)) return v;
			}

			return null;
		}

		public override void WriteJson(JsonWriter writer, int? value, JsonSerializer serializer)
		{
			if (value.HasValue) writer.WriteValue(value.Value);
			else writer.WriteNull();
		}
	}

	public class FlexibleIntConverter : JsonConverter<int>
	{
		public override int ReadJson(JsonReader reader, Type objectType, int existingValue, bool hasExistingValue,
									 JsonSerializer serializer)
		{
			if (reader.TokenType == JsonToken.Null) return 0;
			if (reader.TokenType == JsonToken.Integer) return Convert.ToInt32(reader.Value);

			if (reader.TokenType == JsonToken.String)
			{
				var s = (string)reader.Value;

				if (string.IsNullOrWhiteSpace(s) || s == "null") return 0;
				if (int.TryParse(s, out var v)) return v;
			}

			return 0;
		}

		public override void WriteJson(JsonWriter writer, int value, JsonSerializer serializer) =>
			writer.WriteValue(value);
	}

	public class FlexibleBoolConverter : JsonConverter<bool>
	{
		public override bool ReadJson(JsonReader reader, Type objectType, bool existingValue, bool hasExistingValue,
									  JsonSerializer serializer)
		{
			if (reader.TokenType == JsonToken.Null) return false;
			if (reader.TokenType == JsonToken.Boolean) return reader.Value is bool b && b;
			if (reader.TokenType == JsonToken.Integer) return Convert.ToInt32(reader.Value) != 0;

			if (reader.TokenType == JsonToken.String)
			{
				var raw = reader.Value as string;

				if (string.IsNullOrWhiteSpace(raw) || raw == "null") return false;

				raw = raw.Trim().ToLowerInvariant();

				if (raw == "true" || raw == "1") return true;
				if (raw == "false" || raw == "0") return false;
			}

			return false;
		}

		public override void WriteJson(JsonWriter writer, bool value, JsonSerializer serializer) =>
			writer.WriteValue(value);
	}

	public class FlexibleNullableLongConverter : JsonConverter<long?>
	{
		public override long? ReadJson(JsonReader reader, Type objectType, long? existingValue, bool hasExistingValue,
									   JsonSerializer serializer)
		{
			if (reader.TokenType == JsonToken.Null) return null;
			if (reader.TokenType == JsonToken.Integer) return Convert.ToInt64(reader.Value);

			if (reader.TokenType == JsonToken.String)
			{
				var s = (string)reader.Value;

				if (string.IsNullOrWhiteSpace(s) || s == "null") return null;
				if (long.TryParse(s, out var v)) return v;
			}

			return null;
		}

		public override void WriteJson(JsonWriter writer, long? value, JsonSerializer serializer)
		{
			if (value.HasValue) writer.WriteValue(value.Value);
			else writer.WriteNull();
		}
	}

	// ThemeBooks & BooksProgress converters
	public class NullableLongFlexibleConverter : JsonConverter<long?>
	{
		public override long? ReadJson(JsonReader reader, Type objectType, long? existingValue, bool hasExistingValue,
									   JsonSerializer serializer)
		{
			if (reader.TokenType == JsonToken.Null) return null;
			if (reader.TokenType == JsonToken.Integer) return Convert.ToInt64(reader.Value);

			if (reader.TokenType == JsonToken.String)
			{
				var s = (string)reader.Value;

				if (string.IsNullOrWhiteSpace(s) || s == "null") return null;
				if (long.TryParse(s, out var v)) return v;
			}

			return null;
		}

		public override void WriteJson(JsonWriter writer, long? value, JsonSerializer serializer)
		{
			if (value.HasValue) writer.WriteValue(value.Value);
			else writer.WriteNull();
		}
	}
}
