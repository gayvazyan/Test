namespace ClientTest.WrapperModels.Request
{
    public class GetClientInfoRequestWrapper
    {
        public string Phone { get; set; }

        public string Email { get; set; }

        public string SocialCardNumber { get; set; }

        public int? DocumentTypeCode { get; set; }

        public int? DocumentTypeNumber { get; set; }

        public int? ClientId { get; set; }

        public string ReqPrcData { get; set; }
    }
}
