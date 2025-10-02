using System.Text.Json.Serialization;

namespace AutoMapperTest.Models.Requests
{
    public class InternationalTransferRequest : BaseRequest
    {
        [JsonPropertyName("userId")]
        public string UserId { get; set; }

        [JsonPropertyName("client")]
        public string Client { get; set; }

        [JsonPropertyName("lang")]
        public string Lang { get; set; }

        [JsonPropertyName("date")]
        public string Date { get; set; }

        [JsonPropertyName("value")]
        public string Value { get; set; }

        [JsonPropertyName("currencyCode")]
        public string CurrencyCode { get; set; }

        [JsonPropertyName("receiverBankSwift")]
        public string ReceiverBankSwift { get; set; }

        [JsonPropertyName("receiverName")]
        public string ReceiverName { get; set; }

        [JsonPropertyName("receiverBankName")]
        public string ReceiverBankName { get; set; }

        [JsonPropertyName("receiverAccount")]
        public string ReceiverAccount { get; set; }

        [JsonPropertyName("purpose")]
        public string Purpose { get; set; }

        [JsonPropertyName("sourceProductType")]
        public string SourceProductType { get; set; }

        [JsonPropertyName("sourceProductId")]
        public string SourceProductId { get; set; }

        [JsonPropertyName("mediatorBankSwift")]
        public string MediatorBankSwift { get; set; }

        [JsonPropertyName("commissionOnly")]
        public string CommissionOnly { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }

        [JsonPropertyName("trfSphere")]
        public string TrfSphere { get; set; }

        [JsonPropertyName("infoForRec")]
        public string InfoForRec { get; set; }

        [JsonPropertyName("page")]
        public string Page { get; set; }

        [JsonPropertyName("nDoc")]
        public string NDoc { get; set; }

        [JsonPropertyName("commissionAccount")]
        public string CommissionAccount { get; set; }

        [JsonPropertyName("mediatorAcc")]
        public string MediatorAcc { get; set; }

        [JsonPropertyName("rId")]
        public string RId { get; set; }

        [JsonPropertyName("rubvo")]
        public string Rubvo { get; set; }

        [JsonPropertyName("f59Pkind")]
        public string F59Pkind { get; set; }

        [JsonPropertyName("paymentPurposeCode")]
        public string PaymentPurposeCode { get; set; }
    }
}
