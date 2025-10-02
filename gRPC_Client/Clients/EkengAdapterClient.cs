using Grpc.Core.Interceptors;
using Grpc.Net.Client;
using Grpc.Net.Client.Web;
using GrpcEkengAdapter;
using IDT.Common.Exceptions;
using IDT.Grpc.Interceptors;

namespace gRPC_Client.Clients
{
    public static class EkengAdapterClient
    {
        public static void Run()
        {

            //var grpcServiceEndpoint = "http://192.168.21.133:8080";
            var grpcServiceEndpoint = "http://ekengadapter.t05-dev.idt.local";

            var options = new GrpcChannelOptions
            {
                HttpClient = new HttpClient(new GrpcWebHandler(GrpcWebMode.GrpcWeb, new HttpClientHandler())
                {
                    HttpVersion = new Version(1, 1)
                })
            };

            using var channel = GrpcChannel.ForAddress(grpcServiceEndpoint, options);

            var callInvoker = channel.Intercept(new RpcExceptionToClientExceptionConverter());

            var client = new EkengAdapter.EkengAdapterClient(callInvoker);


            try
            {

                //var test = client.GetSsnInfoByPassport(new GetSsnInfoByPassportRequest
                //{
                //    PassportNumber = "AF0000000"
                //});



                var test = client.GetCitizenInfoBySSN(new GetCitizenInfoBySsnRequest
                {
                    SocialCardNumber = "1000000001",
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
