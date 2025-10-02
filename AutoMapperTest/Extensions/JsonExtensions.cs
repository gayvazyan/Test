using System.Text.Json;
using System.Text.Json.Serialization;

namespace AutoMapperTest.Extensions
{
    public static class JsonExtensions
    {
        public class ListJsonConverter<T> : JsonConverter<List<T>>
        {
            public override List<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                if (reader.TokenType == JsonTokenType.StartObject)
                {
                    reader.Skip();
                    return new List<T>();
                }

                return JsonSerializer.Deserialize<List<T>>(ref reader, options) ?? new List<T>();
            }

            public override void Write(Utf8JsonWriter writer, List<T> value, JsonSerializerOptions options)
            {
                JsonSerializer.Serialize(writer, value, options);
            }
        }

    }
}
