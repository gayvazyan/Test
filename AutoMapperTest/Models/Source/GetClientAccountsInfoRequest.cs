using System.Text.Json.Serialization;
using AutoMapperTest.Models.Shared;

namespace AutoMapperTest.Models.Requests
{
    public class GetClientAccountsInfoRequest : BaseRequest
    {
        [JsonPropertyName("client")]
        public string Client { get; set; }

        [JsonPropertyName("lang")]
        public string Lang { get; set; }

        [JsonPropertyName("userId")]
        public string UserId { get; set; }

        [JsonPropertyName("clientId")]
        public string ClientId { get; set; }

        [JsonPropertyName("Account")]
        public List<AccountClientInfo> Account { get; set; }
    }
}
