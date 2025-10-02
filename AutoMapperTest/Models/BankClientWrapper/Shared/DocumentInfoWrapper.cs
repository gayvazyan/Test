using AutoMapperTest.Models.BankClientWrapper.Enums;

namespace AutoMapperTest.Models.BankClientWrapper.Shared
{
    public class DocumentInfoWrapper
    {
        public string? DocSeries { get; set; }
        public required string DocNumber { get; set; }
        public DateTime IssueDate { get; set; }
        public int Kind { get; set; }
        public Dictionary<Language, string> DocTypeName { get; set; }
        public string? IssueByCode { get; set; }
        public DateTime? DocTimeUpDate { get; set; }
    }
}
