using AutoMapperTest.Models.BankClientWrapper.Enums;

namespace AutoMapperTest.Models.BankClientWrapper.Shared
{
    public class CurrencyInfoWrapper
    {
        public required string Code { get; set; }
        public required string Num3 { get; set; }
        public Dictionary<Language, string> Name { get; set; }
        public Dictionary<Language, string>? SecondaryName { get; set; }
    }
}
