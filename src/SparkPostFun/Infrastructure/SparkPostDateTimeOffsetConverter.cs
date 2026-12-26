using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SparkPostFun.Infrastructure;

/// <summary>
/// Writes timestamps as YYYY-MM-DDTHH:MM:SS+HH:MM (no fractional seconds), the format SparkPost documents
/// for start_time and similar request fields.
/// </summary>
public sealed class SparkPostDateTimeOffsetConverter : JsonConverter<DateTimeOffset>
{
    private const string Format = "yyyy-MM-ddTHH:mm:sszzz";

    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString() ?? throw new JsonException("Expected a non-null DateTimeOffset string.");
        return DateTimeOffset.Parse(value, CultureInfo.InvariantCulture);
    }

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToString(Format, CultureInfo.InvariantCulture));
}
