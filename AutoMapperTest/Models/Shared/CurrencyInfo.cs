using System.Text.Json.Serialization;
using AutoMapperTest.Models.Responses;

namespace AutoMapperTest.Models.Shared
{
    public class CurrencyInfo : BaseResponse
    {
        [JsonPropertyName("Code")]
        public string Code { get; set; }

        [JsonPropertyName("Num3")]
        public string Num3 { get; set; }

        [JsonPropertyName("Name")]
        public LangValueTranslations Name { get; set; }

        [JsonPropertyName("SecondaryName")]
        public LangValueTranslations SecondaryName { get; set; }
    }
}
