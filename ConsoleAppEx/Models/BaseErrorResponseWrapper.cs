using ConsoleAppEx.Enums;

namespace ConsoleAppEx.Models
{
    public class BaseErrorResponseWrapper
    {
        public int ErrorCode { get; set; }

        public ErrorType ErrorType { get; set; }

        public Dictionary<Language, string> ErrorText { get; set; }
    }
}
