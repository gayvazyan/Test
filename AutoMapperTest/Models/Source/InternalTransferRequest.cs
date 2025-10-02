using System.Text.Json.Serialization;

namespace AutoMapperTest.Models.Requests
{
    public class InternalTransferRequest : BaseRequest
    {
        [JsonPropertyName("userid")]
        public string UserId { get; set; }

        [JsonPropertyName("client")]
        public string Client { get; set; }

        [JsonPropertyName("lang")]
        public string Lang { get; set; }

        [JsonPropertyName("clientId")]
        public string ClientId { get; set; }

        [JsonPropertyName("rId")]
        public string RId { get; set; }

        [JsonPropertyName("comissionOnly")]
        public string ComissionOnly { get; set; }

        [JsonPropertyName("date")]
        public string Date { get; set; }

        [JsonPropertyName("receiverName")]
        public string ReceiverName { get; set; } //

        [JsonPropertyName("sourceProductType")]
        public string SourceProductType { get; set; }

        [JsonPropertyName("destinationProductType")]
        public string DestinationProductType { get; set; }

        [JsonPropertyName("sourceProductId")]
        public string SourceProductId { get; set; }

        [JsonPropertyName("destinationProductId")]
        public string DestinationProductId { get; set; }

        [JsonPropertyName("purpose")]
        public string Purpose { get; set; }

        [JsonPropertyName("withdrawSum")]
        public string WithdrawSum { get; set; }

        [JsonPropertyName("withdrawCurrencyISOCode")]
        public string WithdrawCurrencyISOCode { get; set; }

        [JsonPropertyName("depositSum")]
        public string DepositSum { get; set; }

        [JsonPropertyName("depositCurrencyISOCode")]
        public string DepositCurrencyISOCode { get; set; }

        [JsonPropertyName("isRealTime")]
        public bool IsRealTime { get; set; }

        [JsonPropertyName("rate")]
        public string Rate { get; set; }

        [JsonPropertyName("repayment")]
        public string Repayment { get; set; }

        [JsonPropertyName("persKind")]
        public string PersKind { get; set; }

        [JsonPropertyName("taxCod")]
        public string TaxCod { get; set; }

        [JsonPropertyName("taxId")]
        public string TaxId { get; set; }

        [JsonPropertyName("page")]
        public string Page { get; set; }

        [JsonPropertyName("transferType")]
        public string TransferType { get; set; }

        [JsonPropertyName("isForaPay")]
        public bool IsForaPay { get; set; }
    }
}
