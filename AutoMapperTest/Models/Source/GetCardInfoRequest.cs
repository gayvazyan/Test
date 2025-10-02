using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AutoMapperTest.Models.Requests
{
    public class GetCardInfoRequest : BaseRequest
    {
        [Required]
        [JsonPropertyName("cardid")]
        public string CardId { get; set; }

        [JsonPropertyName("lang")]
        public string Lang { get; set; }

        [JsonPropertyName("client")]
        public string Client { get; set; }
    }
}
