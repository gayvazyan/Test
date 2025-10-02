using Grpc.Net.Client;
using Grpc.Net.Client.Web;
using GrpcECommerce;

namespace gRPC_Client.Clients
{
    public static class EcommerceClient
    {
        public static void Run()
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


            var client = new ECommerce.ECommerceClient(channel);

            try
            {


                var response = client.GetBoundCards(

                    new GetBoundCardsRequest
                    {
                        ClientId = 10101010
                    },
                    new Grpc.Core.Metadata
                        {
                           { "X-Forwarded-For", "192.168.0.10" },
                           { "X-Language", "HY" }
                        });





                //    //var response = client.Refund(

                //    //    new RefundRequest
                //    //    {
                //    //        ClientId = 1123456789,
                //    //        TerminalId = 1,
                //    //        OrderId = "order test",
                //    //        ReferenceId = "ref test",
                //    //        Amount = new DecimalValue { Units = 100 },
                //    //        Currency = "AMD"
                //    //    },
                //    //    new Grpc.Core.Metadata
                //    //        {
                //    //           { "X-Forwarded-For", "192.168.0.10" },
                //    //           { "X-Language", "HY" }
                //    //        });

                //    //var response = client.Reverse(

                //    //    new ReverseRequest
                //    //    {
                //    //        ClientId = 1123456789,
                //    //        TerminalId = 1,
                //    //        OrderId = "order test",
                //    //        ReferenceId = "ref test"
                //    //    },
                //    //    new Grpc.Core.Metadata
                //    //        {
                //    //           { "X-Forwarded-For", "192.168.0.10" },
                //    //           { "X-Language", "HY" }
                //    //        });


                //var response = client.PaymentWithoutBound(

                //   new PaymentWithoutBoundRequest
                //   {
                //       ReferenceId = "11606806-2988-4fd9-b646-413cd740402c",
                //       Amount = new DecimalValue { Units = 100 },
                //       ClientId = 123456,
                //       PageView = PageView.Mobile,
                //       ReturnUrl = "https://google.com",
                //       TerminalId = 5,
                //       Currency = "051",
                //       FlowType = FlowType.TwoStep,
                //       NotBoundCardInfo = new NotBoundCardIdentifier
                //       {
                //           CVV = "123",
                //           HolderName = "Garegin",
                //           Month = "12",
                //           Pan = "878715451216551",
                //           Year = "2018"
                //       },
                //       CustomerDeviceInfo = new CustomerDeviceInfo
                //       {
                //           IsMobile = true,
                //           UserAgent = "useragent"
                //       }
                //   },
                //   new Grpc.Core.Metadata
                //       {
                //           { "X-Forwarded-For", "192.168.0.10" },
                //           { "X-Language", "HY" }
                //       });

                //    //var response = client.PaymentWithBound(

                //    //   new PaymentWithBoundRequest
                //    //   {
                //    //       ReferenceId = "test ref ID",
                //    //       Amount = new DecimalValue { Units = 100 },
                //    //       ClientId = 123456,
                //    //       PageView = PageView.Mobile,
                //    //       ReturnUrl = "https://google.com",
                //    //       TerminalId = 2,
                //    //       Currency = "051",
                //    //       FlowType = FlowType.TwoStep,
                //    //       BoundCardInfo = new BoundCardIdentifier
                //    //       {
                //    //           CVV = "123",
                //    //           IsBound = true,
                //    //           BindingId = "545454545454"
                //    //       },
                //    //       CustomerDeviceInfo = new CustomerDeviceInfo
                //    //       {
                //    //           IsMobile = true,
                //    //           UserAgent = "useragent"
                //    //       }
                //    //   },
                //    //   new Grpc.Core.Metadata
                //    //       {
                //    //           { "X-Forwarded-For", "192.168.0.10" },
                //    //           { "X-Language", "HY" }
                //    //       });

                //    var response = client.PaymentForBinding(

                //       new PaymentWithoutBoundRequest
                //       {
                //           ReferenceId = "test ref ID",
                //           Amount = new DecimalValue { Units = 100 },
                //           ClientId = 123456,
                //           PageView = PageView.Mobile,
                //           ReturnUrl = "https://google.com",
                //           TerminalId = 2,
                //           Currency = "051",
                //           FlowType = FlowType.TwoStep,
                //           NotBoundCardInfo = new NotBoundCardIdentifier
                //           {
                //               CVV = "123",
                //               HolderName = "Garegin",
                //               Month = "12",
                //               Pan = "878715451216551",
                //               IsBound = true,
                //               Year = "2018"
                //           },
                //           CustomerDeviceInfo = new CustomerDeviceInfo
                //           {
                //               IsMobile = true,
                //               UserAgent = "useragent"
                //           }
                //       },
                //       new Grpc.Core.Metadata
                //           {
                //               { "X-Forwarded-For", "192.168.0.10" },
                //               { "X-Language", "HY" }
                //           });

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }


    }
}
