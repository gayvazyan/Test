using Grpc.Net.Client;
using Grpc.Net.Client.Web;
using GrpcECommerceCRM;

namespace gRPC_Client.Clients
{
    public static class EcommerceCRMClient
    {
        public static async Task Run()
        {
            var grpcServiceEndpoint = "http://192.168.21.132:5050";
            //var grpcServiceEndpoint = "http://ecommerce.t05-dev.idt.local";


            //var httpHandler = new HttpClientHandler { ServerCertificateCustomValidationCallback = (httpRequestMessage, certificate, chain, sslPolicyErrors) => { return true; } };

            //using var channel = GrpcChannel.ForAddress("http://ecommerce.t05-dev.idt.local", new GrpcChannelOptions { HttpHandler = httpHandler });

            //var client = new ECommerce.ECommerceClient(channel);



            var options = new GrpcChannelOptions
            {
                HttpClient = new HttpClient(new GrpcWebHandler(GrpcWebMode.GrpcWeb, new HttpClientHandler())
                {
                    HttpVersion = new Version(1, 1)
                })
            };

            using var channel = GrpcChannel.ForAddress(grpcServiceEndpoint, options);

            var client = new ECommerceCRM.ECommerceCRMClient(channel);

            try
            {
                var test = client.CreateWhiteListedCard(new CreateWhiteListedCardRequest
                {
                    ClientId = 141414,
                    CardIdentifier = "987654******5555",
                    IsBound = false,
                    RiskFlags = RiskFlags.NotResidentialCard

                }
               );
                //var test = client.UpdateWhiteListedCard(new UpdateWhiteListedCardRequest
                //{
                //    Id = 2,
                //    ClientId = 141414,
                //    CardIdentifier = "987654******5552",
                //    IsBound = false,
                //    RiskFlags = RiskFlags.NotResidentialCard

                //}
                //);


            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
