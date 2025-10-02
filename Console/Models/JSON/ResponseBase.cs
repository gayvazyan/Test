using System.Text.Json.Serialization;

namespace Console.Models.JSON
{
    public class ResponseBase
    {
        [JsonRequired]
        [JsonPropertyName("code")]
        public ErrorCode Code { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }
    }
}
