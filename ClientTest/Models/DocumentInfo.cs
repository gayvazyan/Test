using ClientTest.WrapperModels;
using System.Text.Json.Serialization;

namespace ClientTest.Models
{
    public class DocumentInfo
    {
        [JsonPropertyName("docSeries")]
        public string DocSeries { get; set; }

        [JsonPropertyName("docNumber")]
        public string DocNumber { get; set; }

        [JsonPropertyName("issueDate")]
        public string IssueDate { get; set; }

        [JsonPropertyName("kind")]
        public string Kind { get; set; }

        [JsonPropertyName("docTypeName")]
        public LangValueTranslations DocTypeName { get; set; }

        [JsonPropertyName("issueByCode")]
        public string IssueByCode { get; set; }

        [JsonPropertyName("docTimeUpDate")]
        public string DocTimeUpDate { get; set; }
    }
}
