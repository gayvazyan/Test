using Grpc.Core.Interceptors;
using Grpc.Net.Client;
using Grpc.Net.Client.Web;
using GrpcConveyorIntegrationService;
using IDT.Common.Exceptions;
using IDT.Grpc.Interceptors;

namespace gRPC_Client.Clients
{
    public static class RocketLineInfoClient
    {
        public static void Run()
        {

            var grpcServiceEndpoint = "http://192.168.21.117:5051";
            //var grpcServiceEndpoint = "http://conveyorintegrationservice.t05-dev.idt.local";

            var options = new GrpcChannelOptions
            {
                HttpClient = new HttpClient(new GrpcWebHandler(GrpcWebMode.GrpcWeb, new HttpClientHandler())
                {
                    HttpVersion = new Version(1, 1)
                })
            };




            using var channel = GrpcChannel.ForAddress(grpcServiceEndpoint, options);

            var callInvoker = channel.Intercept(new RpcExceptionToClientExceptionConverter());

            var client = new RocketLineInfo.RocketLineInfoClient(callInvoker);


            try
            {
                //var test = client.GetRocketLineInfo(new GetRocketLineInfoRequest
                //{

                //    ClientIdentifier = new ClientIdentifier
                //    {
                //        SSN = "5908460071",
                //        PlatformClientId = 162381256,
                //    }

                //},
                //new Grpc.Core.Metadata
                //        {
                //           { "X-Language", "EN" }
                //        }); ;


                //var test = client.GetRocketLineLimitsAndTerms(new GetRocketLineLimitsAndTermsRequest
                //{
                //    ClientIdentifier = new ClientIdentifier
                //    {

                //        BankInfo = new BankInfo { ClientId = 1, UserId = 2 },
                //        PlatformClientId = 123456788
                //    },
                //    PartnerIdentifier = new ClientIdentifier
                //    {
                //        SSN = "1234567890",
                //        PlatformClientId = 123456788,
                //        BankInfo = new BankInfo { ClientId = 1, UserId = 1 }
                //    }
                //});



                var test = client.GetRocketLineAgreementSignMessage(new GetRocketLineAgreementSignMessageRequest
                {
                    Amount = new DecimalValue { Units = 10 },
                    ClientIdentifier = new ClientIdentifier
                    {
                        BankInfo = new BankInfo { ClientId = 1, UserId = 1 },
                        PlatformClientId = 123456788,
                        SSN = "1234567890",
                    },
                    PartnerIdentifier = new ClientIdentifier { PlatformClientId = 123456789 },
                    Duration = 15
                });

            }
            catch (BusinessException ex)
            {
            }
            catch (NullReferenceException ex)
            {
            }
            catch (ValidationException ex)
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
