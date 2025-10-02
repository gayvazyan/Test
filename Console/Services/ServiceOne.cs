using Console.Models;
using System.Text.Json;

namespace Console.Services
{
    public class ServiceOne
    {
        public string PrintModelFileds(InternalRequest request)
        {
            var serializedData = JsonSerializer.Serialize(request);
            //some logic here
            return serializedData;
        }

        public string PrintModelFiledsGeneric<TRequest>(TRequest request)
        {
            //some logic here
            var serializedData = JsonSerializer.Serialize<TRequest>(request);

            return serializedData;
        }
    }
}
