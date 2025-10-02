using System.Text.Json.Serialization;

namespace Console.Models.JSON
{
    public class InitDepositTransaction
    {
        [JsonPropertyName("transaction_fee")]
        public decimal TransactionFee { get; set; }

        [JsonPropertyName("transaction_session_id")]
        public string TransactionSessionId { get; set; }
    }
}
