using AutoMapperTest.Models.BankClientWrapper.Enums;

namespace AutoMapperTest.Models.BankClientWrapper.Request
{
    public class GetClientCardsRequestWrapper
    {
        public int UserId { get; set; }
        public Language Lang { get; set; }
        public int ClientId { get; set; }
        public int[] Profiles { get; set; }
        public bool WithGate { get; set; } = true;
        public bool WithCardRef { get; set; }
    }
}
