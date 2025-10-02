using AutoMapperTest.Models.BankClientWrapper.Enums;

namespace AutoMapperTest.Models.BankClientWrapper.Shared
{
    public class BaseErrorResponseWrapper
    {
        public int ErrorCode { get; set; }

        public ErrorType ErrorType { get; set; }

        public Dictionary<Language, string> ErrorText { get; set; }
    }
}
