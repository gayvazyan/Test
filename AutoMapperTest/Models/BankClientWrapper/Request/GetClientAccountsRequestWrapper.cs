using AutoMapperTest.Models.BankClientWrapper.Enums;

namespace AutoMapperTest.Models.BankClientWrapper.Request
{
    public class GetClientAccountsRequestWrapper
    {
        public int UserId { get; set; }
        public Language Lang { get; set; }
        public int ClientId { get; set; }
    }
}
