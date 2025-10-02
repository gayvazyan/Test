using AutoMapperTest.Enums;

namespace AutoMapperTest.Configs
{
    public class ExternalTransferConfig : BaseConfig
    {
        public int? UserId { get; set; }
        public int? ClientId { get; set; }
        public ProductType? SourceProductType { get; set; }
        public string? SourceProductId { get; set; }
        public string? DestinationAccountId { get; set; }
        public string? ReceiverName { get; set; }
        public Dictionary<Language, string>? Purpose { get; set; }
        public string? CommissionAccount { get; set; }
        public bool? IsRealtime { get; set; }
        public string? Page { get; set; }
    }
}
