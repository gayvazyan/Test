using System.Text.Json.Serialization;
using AutoMapperTest.Models.Responses;

namespace AutoMapperTest.Models.Shared
{
    public class ClientAccountInfo : BaseResponse
    {
        [JsonPropertyName("accointId")]
        public string AccountId { get; set; }

        [JsonPropertyName("accountNumber")]
        public string AccountNumber { get; set; }

        [JsonPropertyName("accountType")]
        public LangValueTranslations AccountType { get; set; }

        [JsonPropertyName("accountCategory")]
        public string AccountCategory { get; set; }

        [JsonPropertyName("accountCategoryName")]
        public LangValueTranslations AccountCategoryName { get; set; }

        [JsonPropertyName("openDate")]
        public string OpenDate { get; set; }

        [JsonPropertyName("closeDate")]
        public string CloseDate { get; set; }

        [JsonPropertyName("creditAllowed")]
        public string CreditAllowed { get; set; }

        [JsonPropertyName("debitAllowed")]
        public string DebitAllowed { get; set; }

        [JsonPropertyName("state")]
        public LangValueTranslations State { get; set; }

        [JsonPropertyName("isOpen")]
        public string IsOpen { get; set; }

        [JsonPropertyName("isLocked")]
        public string IsLocked { get; set; }

        [JsonPropertyName("codeCurrency")]
        public string CodeCurrency { get; set; }

        [JsonPropertyName("lastTransactionDate")]
        public string LastTransactionDate { get; set; }

        [JsonPropertyName("clientId")]
        public string ClientId { get; set; }

        [JsonPropertyName("balance")]
        public string Balance { get; set; }

        [JsonPropertyName("eqa")]
        public string Eqa { get; set; }

        [JsonPropertyName("maxdebit")]
        public string Maxdebit { get; set; }

        [JsonPropertyName("ballimit")]
        public string Ballimit { get; set; }

        [JsonPropertyName("cardid")]
        public string CardId { get; set; }

        [JsonPropertyName("accessname")]
        public LangValueTranslations Accesses { get; set; }

        [JsonPropertyName("accessId")]
        public string AccessId { get; set; }

        [JsonPropertyName("accountTypeId")]
        public string AccountTypeId { get; set; }

        [JsonPropertyName("purchaseRate")]
        public string PurchaseRate { get; set; }
    }
}
