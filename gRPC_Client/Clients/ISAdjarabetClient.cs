using Grpc.Core.Interceptors;
using Grpc.Net.Client;
using Grpc.Net.Client.Web;
using GrpcISAdjarabet_IS;
using IDT.Common.Exceptions;
using IDT.Grpc.Interceptors;

namespace gRPC_Client.Clients
{
    public static class ISAdjarabetClient
    {
        public static void Run()
        {

            //var grpcServiceEndpoint = "http://isadjarabet.t05-dev.idt.local";
            var grpcServiceEndpoint = "http://192.168.21.66:8080";

            var options = new GrpcChannelOptions
            {
                HttpClient = new HttpClient(new GrpcWebHandler(GrpcWebMode.GrpcWeb, new HttpClientHandler())
                {
                    HttpVersion = new Version(1, 1)
                })
            };

            using var channel = GrpcChannel.ForAddress(grpcServiceEndpoint, options);

            var callInvoker = channel.Intercept(new RpcExceptionToClientExceptionConverter());

            var client = new IntegrationService.IntegrationServiceClient(callInvoker);

            try
            {
                var test = client.NotifyPayment(new NotifyPaymentRequest
                {
                    TransactionId = "2020202",
                    Amount = new DecimalValue { Units = 100 },
                    Channel = PartnerChannel.Mobile,
                    CustomerId = "123456"
                },
                new Grpc.Core.Metadata
                        {
                           { "X-Language", "AM" },
                           { "X-Partner-Id", "AdjarabetSport" },
                           { "X-Client-Ip", "ClientIp" }
                        });

            }
            catch (BusinessException ex)
            {
            }
            catch (NullReferenceException ex)
            {
            }
            catch (ValidationException)
            {
            }

            catch (UnknownErrorException ex)
            {
            }
            catch (Exception ex)
            {
            }

        }

    }
}
