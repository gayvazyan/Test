using Grpc.Core.Interceptors;
using Grpc.Net.Client;
using Grpc.Net.Client.Web;
using GrpcISArmsoftLoan_IS;
using IDT.Common.Exceptions;
using IDT.Grpc.Interceptors;

namespace gRPC_Client.Clients
{
    public static class ISArmsoftLoanClient
    {
        public static async Task Run()
        {
            //var grpcServiceEndpoint = "http://192.168.21.133:5100";
            var grpcServiceEndpoint = "http://isarmsoftloan.t05-dev.idt.local";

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

            while (true)
            {
                try
                {
                    var test = client.CheckPaymentData(new CheckPaymentDataRequest
                    {
                        Identifier = "240730001",
                        IdentifierType = IdentifierType.Agreement,
                    },
                    new Grpc.Core.Metadata
                        {
                           { "X-Language", "AM" },
                           { "X-Partner-Id", "IDLEASING" }
                        });

                    Console.WriteLine("Call succeeded at " + DateTime.Now);
                }
                catch (BusinessException ex)
                {
                    Console.WriteLine($"Business error: {ex.Message}");
                }
                catch (NullReferenceException ex)
                {
                    Console.WriteLine($"NullReference: {ex.Message}");
                }
                catch (ValidationException ex)
                {
                    Console.WriteLine($"Validation error: {ex.Message}");
                }
                catch (UnknownErrorException ex)
                {
                    Console.WriteLine($"Unknown error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected: {ex.Message}");
                }

                await Task.Delay(TimeSpan.FromMinutes(1));
            }
        }
    }
}
