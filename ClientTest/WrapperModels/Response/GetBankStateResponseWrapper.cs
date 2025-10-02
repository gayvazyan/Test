using System;

namespace ClientTest.WrapperModels.Response
{
    public class GetBankStateResponseWrapper
    {
        public DateTime Today { get; set; }

        public DateTime Workday { get; set; }

        public string State { get; set; }

        public int ErrorCode { get; set; }
    }
}
