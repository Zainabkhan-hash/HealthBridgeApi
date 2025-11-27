	using System;
	using System.Text.Json;
	using System.Text.Json.Serialization;
	using System.Globalization;


namespace HealthBridgeApi
{
	public class DateTimeConverterUsingDateTimeParse : JsonConverter<DateTime>
	{
		public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			string value = reader.GetString();

			// Try parsing with expected format
			if (DateTime.TryParseExact(value,
					"M/d/yyyy, h:mm:ss tt", // format like 4/14/2025, 12:00:00 AM
					CultureInfo.InvariantCulture,
					DateTimeStyles.None,
					out var date))
			{
				return date;
			}

			// Try general parsing fallback
			return DateTime.Parse(value, CultureInfo.InvariantCulture);
		}

		public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
		{
			// Output in ISO 8601 format
			writer.WriteStringValue(value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"));
		}
	}

}
