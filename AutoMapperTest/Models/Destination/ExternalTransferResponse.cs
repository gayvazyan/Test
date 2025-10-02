using System.Text.Json.Serialization;

namespace AutoMapperTest.Models.Responses
{
    public class ExternalTransferResponse : BaseResponse
    {
        [JsonPropertyName("DocumentId")]
        public string DocumentId { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("errorCode")]
        public string ErrorCode { get; set; }

        [JsonPropertyName("ndoc")]
        public string Ndoc { get; set; }

        [JsonPropertyName("Commission")]
        public string Commission { get; set; }

        [JsonPropertyName("CommissionCurrency")]
        public string CommissionCurrency { get; set; }

        [JsonPropertyName("isRealTime")]
        public bool IsRealTime { get; set; }
    }
}
