using System.Text.Json.Serialization;

namespace AutoMapperTest.Models.Requests
{
    public class GetClientByIdRequest : BaseRequest
    {
        [JsonPropertyName("clientId")]
        public string ClientId { get; set; }
    }
}
