using System.Text.Json.Serialization;

namespace AutoMapperTest.Models.Shared
{
    public class ExternalTransferParameters
    {
        [JsonPropertyName("sourceProductType")]
        public string SourceProductType { get; set; }

        [JsonPropertyName("sourceProductId")]
        public string SourceProductId { get; set; }

        [JsonPropertyName("receiverAccount")]
        public string ReceiverAccount { get; set; }

        [JsonPropertyName("receiverName")]
        public string ReceiverName { get; set; }

        [JsonPropertyName("value")]
        public string Value { get; set; }

        [JsonPropertyName("currencyCode")]
        public string CurrencyCode { get; set; }

        [JsonPropertyName("purpose")]
        public string Purpose { get; set; }

        [JsonPropertyName("commissionOnly")]
        public string CommissionOnly { get; set; }

        [JsonPropertyName("page")]
        public string Page { get; set; }

        [JsonPropertyName("rate")]
        public string Rate { get; set; }

        [JsonPropertyName("commissionAccount")]
        public string CommissionAccount { get; set; }
    }
}
