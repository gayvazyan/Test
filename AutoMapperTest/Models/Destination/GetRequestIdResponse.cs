using System.Text.Json.Serialization;

namespace AutoMapperTest.Models.Responses
{
    public class GetRequestIdResponse : BaseResponse
    {
        [JsonPropertyName("requestId")]
        public string RequestId { get; set; }
    }

}
