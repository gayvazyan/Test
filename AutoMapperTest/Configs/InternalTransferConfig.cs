using AutoMapperTest.Enums;

namespace AutoMapperTest.Configs
{
    public class InternalTransferConfig : BaseConfig
    {
        public int? UserId { get; set; }
        public int? ClientId { get; set; }
        public ProductType? SourceProductType { get; set; }
        public ProductType? DestinationProductType { get; set; }
        public string? SourceProductId { get; set; }
        public string? DestinationProductId { get; set; }
        public string? ReceiverName { get; set; }
        public Dictionary<Language, string>? Purpose { get; set; }
        public bool? IsRealtime { get; set; }
        public string? Page { get; set; }
    }
}
