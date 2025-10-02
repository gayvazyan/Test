using System.Text.Json.Serialization;
using AutoMapperTest.Models.Shared;

namespace AutoMapperTest.Models.Responses
{
    public class GetCardInfoResponse : BaseResponse
    {
        [JsonPropertyName("agreementDate")]
        public string AgreementDate { get; set; }

        [JsonPropertyName("agreementNumber")]
        public string AgreementNumber { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("number")]
        public string Number { get; set; }

        [JsonPropertyName("issueDate")]
        public string IssueDate { get; set; }

        [JsonPropertyName("expiryDate")]
        public string ExpiryDate { get; set; }

        [JsonPropertyName("main")]
        public string Main { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("amdAccountNumber")]
        public string AmdAccountNumber { get; set; }

        [JsonPropertyName("embossedName")]
        public string EmbossedName { get; set; }

        [JsonPropertyName("state")]
        public string State { get; set; }

        [JsonPropertyName("holdSum")]
        public string HoldSum { get; set; }

        [JsonPropertyName("limit")]
        public string Limit { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; }

        [JsonPropertyName("ownerId")]
        public string OwnerId { get; set; }

        [JsonPropertyName("accountNumber")]
        public string AccountNumber { get; set; }

        [JsonPropertyName("accountOpenDate")]
        public string AccountOpenDate { get; set; }

        [JsonPropertyName("currencyBalance")]
        public CurrencyBalance CurrencyBalance { get; set; }

        [JsonPropertyName("OverdraftCardInfo")]
        public OverdraftCardInfo OverdraftCardInfo { get; set; }

        [JsonPropertyName("errorCode")]
        public string ErrorCode { get; set; }

        [JsonPropertyName("sendsms")]
        public string Sendsms { get; set; }

        [JsonPropertyName("sendemail")]
        public string Sendemail { get; set; }

        [JsonPropertyName("LimCashCnt")]
        public string LimCashCnt { get; set; }

        [JsonPropertyName("LimCashAmo")]
        public string LimCashAmo { get; set; }

        [JsonPropertyName("Srvcamount")]
        public string Srvcamount { get; set; }

        [JsonPropertyName("SrvcPerKind")]
        public string SrvcPerKind { get; set; }

        [JsonPropertyName("commisgroup")]
        public string Commisgroup { get; set; }

        [JsonPropertyName("profName")]
        public string ProfName { get; set; }

        [JsonPropertyName("usdAccountNumber")]
        public string UsdAccountNumber { get; set; }

        [JsonPropertyName("rubAccountNumber")]
        public string RubAccountNumber { get; set; }

        [JsonPropertyName("eurAccountNumber")]
        public string EurAccountNumber { get; set; }

        [JsonPropertyName("profile")]
        public string Profile { get; set; }

        [JsonPropertyName("commissionRate")]
        public string CommissionRate { get; set; }

        [JsonPropertyName("color")]
        public string Color { get; set; }
    }
}
