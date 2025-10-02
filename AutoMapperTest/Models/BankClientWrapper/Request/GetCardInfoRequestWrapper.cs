using AutoMapperTest.Models.BankClientWrapper.Enums;

namespace AutoMapperTest.Models.BankClientWrapper.Request
{
    public class GetCardInfoRequestWrapper
    {
        public string CardId { get; set; }
        public Language Lang { get; set; }
    }
}
