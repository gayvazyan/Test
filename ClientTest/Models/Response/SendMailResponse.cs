using System.Text.Json.Serialization;

namespace ClientTest.Models.Response
{
    public class SendMailResponse : BaseResponse
    {
        [JsonPropertyName("errorCode")]
        public string ErrorCode { get; set; }
    }
}
