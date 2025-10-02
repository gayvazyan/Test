using System.Text.Json.Serialization;

namespace ClientTest.Models.Response
{
    public class GetBankStateResponse
    {
        [JsonPropertyName("today")]
        public string Today { get; set; }

        [JsonPropertyName("workday")]
        public string Workday { get; set; }

        [JsonPropertyName("state")]
        public string State { get; set; }

        [JsonPropertyName("errorCode")]
        public string ErrorCode { get; set; }
    }
}
