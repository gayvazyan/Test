using gRPC_Client.Clients;

class Program
{
    static async Task Main(string[] args)
    {

        //EcommerceCRMClient.Run();
        //EcommerceClient.Run();
        // RocketLineInfoClient.Run();
        //EkengAdapterClient.Run();
        await ISArmsoftLoanClient.Run();
        //ISTotoClient.Run();

    }
}


