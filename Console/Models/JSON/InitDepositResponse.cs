using System.Text.Json.Serialization;

namespace Console.Models.JSON
{
    public class InitDepositResponse : ResponseBase
    {
        [JsonRequired]
        [JsonPropertyName("data")]
        public InitDepositTransaction InitDepositTransaction { get; set; }
    }
}
