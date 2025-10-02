using Grpc.Core.Interceptors;
using Grpc.Net.Client;
using Grpc.Net.Client.Web;
using GrpcISTeamTelecom_IS;
using IDT.Common.Exceptions;
using IDT.Grpc.Interceptors;

namespace gRPC_Client.Clients
{
    public static class ISTeamTelecomClient
    {
        public static void Run()
        {

            //var grpcServiceEndpoint = "http://istoto.t05-dev.idt.local";
            var grpcServiceEndpoint = "http://192.168.21.66:5000";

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
                var test = client.CheckPaymentData(new CheckPaymentDataRequest
                {
                    PhoneNumber = "32229921",
                    CustomerId = "13048533",
                    ServiceType = 1

                });

            }
            catch (BusinessException ex)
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
