using System.Text.Json.Serialization;

namespace ClientTest.Models.Request
{
    public class SetContractRequest : BaseRequest
    {
        [JsonPropertyName("productType")]
        public string ProductType { get; set; }

        [JsonPropertyName("customerId")]
        public string CustomerId { get; set; }

        [JsonPropertyName("agreementDate")]
        public string AgreementDate { get; set; }

        [JsonPropertyName("agreementId")]
        public string AgreementId { get; set; }

        [JsonPropertyName("productId")]
        public string ProductId { get; set; }

        [JsonPropertyName("loanSource")]
        public string LoanSource { get; set; }

        [JsonPropertyName("loanDestination")]
        public string LoanDestination { get; set; }

        [JsonPropertyName("contractType")]
        public string ContractType { get; set; }

        [JsonPropertyName("lineType")]
        public string LineType { get; set; }

        [JsonPropertyName("branch")]
        public string Branch { get; set; }

        [JsonPropertyName("receiptAccount")]
        public string ReceiptAccount { get; set; }

        [JsonPropertyName("receiptCard")]
        public string ReceiptCard { get; set; }

        [JsonPropertyName("contractAmount")]
        public string ContractAmount { get; set; }

        [JsonPropertyName("providingAmount")]
        public string ProvidingAmount { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; }

        [JsonPropertyName("interestRate")]
        public string InterestRate { get; set; }

        [JsonPropertyName("contractStartDate")]
        public string ContractStartDate { get; set; }

        [JsonPropertyName("contractEndDate")]
        public string ContractEndDate { get; set; }

        [JsonPropertyName("periodKind")]
        public string PeriodKind { get; set; }

        [JsonPropertyName("periodCount")]
        public string PeriodCount { get; set; }

        [JsonPropertyName("region")]
        public string Region { get; set; }

        [JsonPropertyName("firstPayDate")]
        public string FirstPayDate { get; set; }

        [JsonPropertyName("target")]
        public string Target { get; set; }

        [JsonPropertyName("attractType")]
        public string AttractType { get; set; }

        [JsonPropertyName("owner")]
        public string Owner { get; set; }

        [JsonPropertyName("processType")]
        public string ProcessType { get; set; }

        [JsonPropertyName("note")]
        public string Note { get; set; }

        [JsonPropertyName("dispute")]
        public string Dispute { get; set; }
    }
}
