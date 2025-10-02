using System.Text.Json.Serialization;

namespace AutoMapperTest.Models.Shared
{
    public class AccountClientInfo
    {
        [JsonPropertyName("accointId")]
        public string AccountId { get; set; }
    }
}
