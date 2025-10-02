using Grpc.Net.Client;
using GrpcCardVerification;

namespace gRPC_Client.Clients
{
    public static class CardVerificationClient
    {
        public static void Run()
        {
            var httpHandler = new HttpClientHandler { ServerCertificateCustomValidationCallback = (httpRequestMessage, certificate, chain, sslPolicyErrors) => { return true; } };

            using var channel = GrpcChannel.ForAddress("https://localhost:8888", new GrpcChannelOptions { HttpHandler = httpHandler });

            var client = new CardVerification.CardVerificationClient(channel);

            try
            {
                var response = client.SSNCheck(new SSNCheckRequest
                {
                    OrderId = "1",
                    SocialNumber = "1",
                    UserName = "1",
                });



            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
