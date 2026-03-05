using System;
using Newtonsoft.Json;
using System.Globalization;

namespace Model
{
	public class IsoDateTimeConverter : JsonConverter<DateTime?>
	{
		public override DateTime? ReadJson(JsonReader reader, Type objectType, DateTime? existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			if (reader.Value == null)
				return null;
			// Parse the date as UTC and convert to local time
			if (DateTime.TryParse(reader.Value.ToString(), null, DateTimeStyles.RoundtripKind, out DateTime utcDateTime))
				{
					return utcDateTime.ToLocalTime();
				}
			return null;
		}

		public override void WriteJson(JsonWriter writer, DateTime? value, JsonSerializer serializer)
		{
			if (value.HasValue)
			{
				// Convert local time back to UTC and format as ISO 8601
				writer.WriteValue(value.Value.ToUniversalTime().ToString("o"));
			}
			else
			{
				writer.WriteNull();
			}
		}
	}
}
