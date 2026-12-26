using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SparkPostFun.Infrastructure;

public static class NameValueCollectionExtensions
{
    private const string DateTimeFormat = "yyyy-MM-ddTHH:mm:ss";

    public static string NameValueCollectionToQueryString(NameValueCollection collection)
    {
        return string.Join('&', collection.AllKeys
            .Where(key => key is not null)
            .Select(key => $"{WebUtility.UrlEncode(key)}={WebUtility.UrlEncode(collection[key])}"));
    }

    /// <summary>
    /// Appends "?query" to the path when the collection is not empty.
    /// </summary>
    public static string WithQueryString(string path, NameValueCollection collection) =>
        collection.Count == 0 ? path : $"{path}?{NameValueCollectionToQueryString(collection)}";

    public static NameValueCollection AddIfNotNull(string key, string? value, NameValueCollection collection)
    {
        if (value is not null)
        {
            collection.Add(key, value);
        }
        return collection;
    }

    public static NameValueCollection AddIfNotNull(string key, DateTime? value, NameValueCollection collection)
    {
        if (value is not null)
        {
            collection.Add(key, ToApiValue(value.Value));
        }
        return collection;
    }

    public static NameValueCollection AddIfNotNull(string key, bool? value, NameValueCollection collection)
    {
        if (value is not null)
        {
            collection.Add(key, ToApiValue(value.Value));
        }
        return collection;
    }

    public static NameValueCollection AddIfNotNull(string key, int? value, NameValueCollection collection)
    {
        if (value is not null)
        {
            collection.Add(key, value.Value.ToString(CultureInfo.InvariantCulture));
        }
        return collection;
    }

    public static NameValueCollection AddIfNotNull<TEnum>(string key, TEnum? value, NameValueCollection collection)
        where TEnum : struct, Enum
    {
        if (value is not null)
        {
            collection.Add(key, ToApiValue(value.Value));
        }
        return collection;
    }

    public static NameValueCollection AddIfNotNull(string key, object? value, NameValueCollection collection)
    {
        if (value is not null)
        {
            collection.Add(key, Convert.ToString(value, CultureInfo.InvariantCulture));
        }
        return collection;
    }

    /// <summary>
    /// Adds a comma separated list when the sequence is not null or empty.
    /// </summary>
    public static NameValueCollection AddIfNotEmpty<TEnum>(string key, IEnumerable<TEnum>? values, NameValueCollection collection)
        where TEnum : struct, Enum
    {
        var items = values?.Select(ToApiValue).ToList();
        if (items is { Count: > 0 })
        {
            collection.Add(key, string.Join(",", items));
        }
        return collection;
    }

    public static NameValueCollection AddIfNotEmpty(string key, IEnumerable<int>? values, NameValueCollection collection)
    {
        var items = values?.Select(v => v.ToString(CultureInfo.InvariantCulture)).ToList();
        if (items is { Count: > 0 })
        {
            collection.Add(key, string.Join(",", items));
        }
        return collection;
    }

    public static NameValueCollection AddIfNotEmpty(string key, IEnumerable<string>? values, NameValueCollection collection)
    {
        var items = values?.Where(v => !string.IsNullOrEmpty(v)).ToList();
        if (items is { Count: > 0 })
        {
            collection.Add(key, string.Join(",", items));
        }
        return collection;
    }

    public static string ToApiValue(bool value) => value ? "true" : "false";

    public static string ToApiValue(DateTime value) => value.ToString(DateTimeFormat, CultureInfo.InvariantCulture);

    /// <summary>
    /// Converts an enum to the value SparkPost expects. Honours <see cref="JsonStringEnumMemberNameAttribute"/>,
    /// otherwise uses snake_case, the same as the JSON serializer.
    /// </summary>
    public static string ToApiValue<TEnum>(TEnum value) where TEnum : struct, Enum
    {
        var name = value.ToString();
        var member = typeof(TEnum).GetField(name, BindingFlags.Public | BindingFlags.Static);
        var attribute = member?.GetCustomAttribute<JsonStringEnumMemberNameAttribute>();
        return attribute?.Name ?? JsonNamingPolicy.SnakeCaseLower.ConvertName(name);
    }

    /// <summary>
    /// Escapes a value used as a URL path segment, e.g. an email address or an id.
    /// </summary>
    public static string EscapePath(string? value) => Uri.EscapeDataString(value ?? string.Empty);
}
