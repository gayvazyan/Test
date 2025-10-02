using System.Text.Json.Serialization;

namespace AutoMapperTest.Models.Responses
{
    public class InternationalTransferResponse : BaseResponse
    {
        [JsonPropertyName("documentId")]
        public string DocumentId { get; set; }

        [JsonPropertyName("commission")]
        public string Commission { get; set; }

        [JsonPropertyName("commissionCurrency")]
        public string CommissionCurrency { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("errorCode")]
        public string ErrorCode { get; set; }

        [JsonPropertyName("nDoc")]
        public string NDoc { get; set; }
    }
}
