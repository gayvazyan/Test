using System.Text.Json.Serialization;
using System.Text.Json;
using System.Text;
using System.Text.Encodings.Web;

namespace QueryParams.Extentions
{
    public static class QueryParamExtensionsArcaClinet
    {
        public static string QueryParams(object request)
        {
            var settings = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            settings.Converters.Add(new JsonStringEnumConverter());
            var pairs = JsonSerializer.Deserialize<Dictionary<string, object>>(JsonSerializer.Serialize(request, settings))
                                      .Where(p => p.Value is not null)
                                      .Select(k => new KeyValuePair<string, string>(k.Key, k.Value.ToString()));
            return Create(pairs);
        }

        public static string Create(IEnumerable<KeyValuePair<string, string>> parameters)
        {
            var builder = new StringBuilder();
            var first = true;
            foreach (var pair in parameters)
            {
                AppendKeyValuePair(builder, pair.Key, pair.Value, first);
                first = false;
            }
            return builder.ToString();
        }

        static void AppendKeyValuePair(StringBuilder builder, string key, string value, bool first)
        {
            builder.Append(first ? '?' : '&');
            builder.Append(UrlEncoder.Default.Encode(key));
            builder.Append('=');
            if (!string.IsNullOrEmpty(value))
                builder.Append(UrlEncoder.Default.Encode(value));
        }
    }
}
