using AutoMapperTest.Extensions;
using System.Text.Json.Serialization;

namespace AutoMapperTest.Models
{
    public class TestSourse
    {
        [JsonPropertyName("errorCode")]
        public int ErrorCode { get; set; }

        [JsonPropertyName("params")]
        [JsonConverter(typeof(JsonExtensions.ListJsonConverter<MerchantOrderParam>))]
        public List<MerchantOrderParam> List { get; set; }
    }

    public class MerchantOrderParam
    {
        public string Value { get; set; }
        public string Name { get; set; }
    }




}
