using System.Text.Json.Serialization;

namespace AutoMapperTest.Models.Shared
{
    public class LanguageValueTranslation
    {
        [JsonPropertyName("Language")]
        public string Language { get; set; }

        [JsonPropertyName("Value")]
        public string Value { get; set; }
    }
}
