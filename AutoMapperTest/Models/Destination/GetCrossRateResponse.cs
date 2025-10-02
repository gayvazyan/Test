using System.Text.Json.Serialization;

namespace AutoMapperTest.Models.Responses
{
    public class GetCrossRateResponse : BaseResponse
    {
        [JsonPropertyName("SourceToDestRate")]
        public string SourceToDestRate { get; set; }

        [JsonPropertyName("SourceToAmdRate")]
        public string SourceToAmdRate { get; set; }

        [JsonPropertyName("DestToAmdRate")]
        public string DestToAmdRate { get; set; }
    }
}
