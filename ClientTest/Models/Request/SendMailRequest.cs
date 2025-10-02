using System.Text.Json.Serialization;

namespace ClientTest.Models.Request
{
    public class SendMailRequest : BaseRequest
    {
        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("param")]
        public string Param { get; set; }

        [JsonPropertyName("clientId")]
        public string ClientId { get; set; }
    }
}
