namespace ClientTest.WrapperModels.Response
{
    public class SetContractResponseWrapper
    {
        public int ResultCode { get; set; }

        public int ErrorCode { get; set; }

        public string ErrorMessage { get; set; }

        public string ContractId { get; set; }

        public double EffRate { get; set; }

        public string DocumentId { get; set; }

        public string AccountNumber { get; set; }

        public string OpenAccount { get; set; }

        public string GroupId { get; set; }
    }
}
