using System.Text.Json.Serialization;

namespace AutoMapperTest.Models.Shared
{
    public class BaseErrorResponse
    {
        [JsonPropertyName(nameof(ErrorCode))]
        public string ErrorCode { get; set; }

        [JsonPropertyName(nameof(ErrorType))]
        public string ErrorType { get; set; }

        [JsonPropertyName(nameof(ErrorText))]
        public List<LanguageValueTranslation> ErrorText { get; set; }
    }

}
