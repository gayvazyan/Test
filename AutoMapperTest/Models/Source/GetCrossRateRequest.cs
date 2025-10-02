using System.Text.Json.Serialization;

namespace AutoMapperTest.Models.Requests
{
    public class GetCrossRateRequest : BaseRequest
    {
        [JsonPropertyName("SourceCurrency")]
        public string SourceCurrency { get; set; }

        [JsonPropertyName("DestCurrency")]
        public string DestCurrency { get; set; }

        [JsonPropertyName("UserId")]
        public string UserId { get; set; }
    }
}
