using System.Text.Json.Serialization;

namespace ClientTest.Models.Response
{
    public class SetContractResponse : BaseResponse
    {
        [JsonPropertyName("resultCode")]
        public string ResultCode { get; set; }

        [JsonPropertyName("errorCode")]
        public string ErrorCode { get; set; }

        [JsonPropertyName("errorMessage")]
        public string ErrorMessage { get; set; }

        [JsonPropertyName("contractId")]
        public string ContractId { get; set; }

        [JsonPropertyName("effRate")]
        public string EffRate { get; set; }

        [JsonPropertyName("documentId")]
        public string DocumentId { get; set; }

        [JsonPropertyName("accountNumber")]
        public string AccountNumber { get; set; }

        [JsonPropertyName("openAccount")]
        public string OpenAccount { get; set; }

        [JsonPropertyName("groupId")]
        public string GroupId { get; set; }
    }
}
