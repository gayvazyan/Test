using System.Text.Json.Serialization;
using AutoMapperTest.Models.Shared;

namespace AutoMapperTest.Models.Requests
{
    public class ExternalTransferRequest : BaseRequest
    {
        [JsonPropertyName("requestId")]
        public long RequestId { get; set; }

        [JsonPropertyName("userid")]
        public string Userid { get; set; }

        [JsonPropertyName("externalTransferParameters")]
        public ExternalTransferParameters ExternalTransferParameters { get; set; }

        [JsonPropertyName("client")]
        public string Client { get; set; }

        [JsonPropertyName("lang")]
        public string Lang { get; set; }

        [JsonPropertyName("isRealTime")]
        public bool IsRealTime { get; set; }
    }
}
