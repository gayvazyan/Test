namespace AutoMapperTest.Models.BankClientWrapper.Request
{
    public class GetClientAccountsInfoRequestWrapper
    {
        public int? UserId { get; set; }
        public int? ClientId { get; set; }
        public required List<string> AccountIds { get; set; }
    }
}
