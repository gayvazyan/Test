using Grpc.Core.Interceptors;
using Grpc.Net.Client;
using Grpc.Net.Client.Web;
using GrpcISToto_IS;
using IDT.Common.Exceptions;
using IDT.Grpc.Interceptors;

namespace gRPC_Client.Clients
{
    public static class ISTotoClient
    {
        public static void Run()
        {

            //var grpcServiceEndpoint = "http://istoto.t05-dev.idt.local";
            var grpcServiceEndpoint = "http://192.168.21.132:8080";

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
                var test = client.CheckStatus(new CheckStatusRequest
                {
                    //TransactionId = "12121212121",
                    // TransactionId = "9999999",
                    TransactionId = "2020202",
                },
                new Grpc.Core.Metadata
                        {
                           { "X-Partner-Id", "TOTOGAMING" },
                           { "X-Language", "HY" }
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
