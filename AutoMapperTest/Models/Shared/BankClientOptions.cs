namespace AutoMapperTest.Models.Shared
{
    public class BankClientOptions
    {
        public required string Url { get; set; }
        public required string UrlPath { get; set; } = string.Empty;

        /// <summary>
        /// Response wait timeout in seconds.
        /// </summary>
        public int Timeout { get; set; } = 120;
    }
}
