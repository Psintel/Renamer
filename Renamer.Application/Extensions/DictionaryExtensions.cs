public static class DictionaryExtensions
{
    public static int? GetInt(this IDictionary<string, string> dict, string key)
        => dict.TryGetValue(key, out var value) && int.TryParse(value, out var result)
            ? result
            : null;

    public static bool? GetBool(this IDictionary<string, string> dict, string key)
        => dict.TryGetValue(key, out var value) && bool.TryParse(value, out var result)
            ? result
            : null;

    public static TEnum? GetEnum<TEnum>(this IDictionary<string, string> dict, string key)
        where TEnum : struct
        => dict.TryGetValue(key, out var value) && Enum.TryParse<TEnum>(value, out var result)
            ? result
            : null;

    public static string? GetString(this IDictionary<string, string> dict, string key)
        => dict.TryGetValue(key, out var value) ? value : null;
}