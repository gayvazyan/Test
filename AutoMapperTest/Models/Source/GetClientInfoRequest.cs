using System.Text.Json.Serialization;

namespace AutoMapperTest.Models.Requests
{
    public class GetClientInfoRequest : BaseRequest
    {
        [JsonPropertyName("phone")]
        public string Phone { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("socialCardNumber")]
        public string SocialCardNumber { get; set; }

        [JsonPropertyName("documentTypeCode")]
        public string DocumentTypeCode { get; set; }

        [JsonPropertyName("documentTypeNumber")]
        public string DocumentTypeNumber { get; set; }

        [JsonPropertyName("clientId")]
        public string ClientId { get; set; }

        [JsonPropertyName("reqPrcData")]
        public string ReqPrcData { get; set; }
    }
}
