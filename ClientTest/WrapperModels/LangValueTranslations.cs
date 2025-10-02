using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ClientTest.WrapperModels
{
    public class LangValueTranslations
    {
        [JsonPropertyName("translation")]
        public List<LangValueTranslation> Translation { get; set; }
    }
    public class LangValueTranslation
    {
        [JsonPropertyName("lang")]
        public string Language { get; set; }

        [JsonPropertyName("value")]
        public string Value { get; set; }
    }
}
