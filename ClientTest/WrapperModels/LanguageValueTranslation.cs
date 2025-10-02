using System.Text.Json.Serialization;

namespace ClientTest.WrapperModels
{
    public class LanguageValueTranslation
    {
        [JsonPropertyName("Language")]
        public string Language { get; set; }

        [JsonPropertyName("Value")]
        public string Value { get; set; }
    }
}
