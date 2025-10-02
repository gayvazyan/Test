using ClientTest.Extensions;
using ClientTest.Models;
using ClientTest.Models.Request;
using ClientTest.Models.Response;
using System.Net.Mime;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace ClientTest.Services
{
    public class HttpClientService
    {
        private readonly HttpClient _httpClient;

        public HttpClientService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public Task<GetClientInfoResponse> GetClientInfo(GetClientInfoRequest request) =>
            SendRequest<GetClientInfoRequest, GetClientInfoResponse>(Endpoints.GetClientInfo, request, HttpMethod.Get);

        public Task<GetBankStateResponse> GetBankState(GetBankStateRequest request) =>
            SendRequest<GetBankStateRequest, GetBankStateResponse>(Endpoints.GetBankState, request, HttpMethod.Get);

        public Task<SendMailResponse> SendMail(SendMailRequest request) =>
            SendRequest<SendMailRequest, SendMailResponse>(Endpoints.SendMail, request, HttpMethod.Post);

        public Task<SetContractResponse> SetContract(SetContractRequest request) =>
            SendRequest<SetContractRequest, SetContractResponse>(Endpoints.SetContract, request, HttpMethod.Post);






        public async Task<TResponse> SendRequest<TRequest, TResponse>(string url, TRequest request, HttpMethod? httpMethod = default, [CallerMemberName] string actionName = default!) where TRequest : BaseRequest where TResponse : class
        {
            httpMethod ??= HttpMethod.Get;
            var requestUrl = "http://bankapi.t05-dev.idt.local/" + url;

            var logModel = new LogModel
            {
                Url = requestUrl,
                Method = httpMethod.ToString(),
                Action = actionName
            };

            var httpRequest = new HttpRequestMessage
            {
                Method = httpMethod
            };

            if (httpMethod == HttpMethod.Get)
            {

                var queryParams = string.Empty.AddQueryParams(request);
                var urlWithParams = requestUrl + queryParams;
                httpRequest.RequestUri = new Uri(urlWithParams, UriKind.Absolute);
                logModel.Request = queryParams;
            }

            if (httpMethod == HttpMethod.Post)
            {
                var serializedData = JsonSerializer.Serialize(request);
                httpRequest.Content = new StringContent(serializedData, Encoding.UTF8, MediaTypeNames.Application.Json);
                httpRequest.RequestUri = new Uri(requestUrl);
                logModel.Request = serializedData;
            }

            try
            {
                var httpResponse = await _httpClient.SendAsync(httpRequest);

                logModel.StatusCode = httpResponse.StatusCode;
                logModel.Response = await httpResponse.Content.ReadAsStringAsync();

                httpResponse.EnsureSuccessStatusCode();

                return JsonSerializer.Deserialize<TResponse>(logModel.Response) ?? throw new NullReferenceException("The deserialized response model is null.");
            }
            catch (Exception ex)
            {
                throw;
            }


        }


        //public async Task<List<DictionResponse>> Send(string url, DictionRequest  request) 
        //{
        //    var httpMethod = HttpMethod.Get;
        //    var requestUrl = "http://bankapi.t05-dev.idt.local/" + url;

        //    var logModel = new LogModel
        //    {
        //        Url = requestUrl,
        //        Method = httpMethod.ToString(),
        //    };

        //    var httpRequest = new HttpRequestMessage
        //    {
        //        Method = httpMethod
        //    };

        //    if (httpMethod == HttpMethod.Get)
        //    {

        //        var queryParams = string.Empty.AddQueryParams(request);
        //        var urlWithParams = requestUrl + queryParams;
        //        httpRequest.RequestUri = new Uri(urlWithParams, UriKind.Absolute);
        //        logModel.Request = queryParams;
        //    }

        //    if (httpMethod == HttpMethod.Post)
        //    {
        //        var serializedData = JsonSerializer.Serialize(request);
        //        httpRequest.Content = new StringContent(serializedData, Encoding.UTF8, MediaTypeNames.Application.Json);
        //        httpRequest.RequestUri = new Uri(requestUrl);
        //        logModel.Request = serializedData;
        //    }

        //    try
        //    {
        //        var httpResponse = await _httpClient.SendAsync(httpRequest);

        //        logModel.StatusCode = httpResponse.StatusCode;
        //        logModel.Response = await httpResponse.Content.ReadAsStringAsync();

        //        httpResponse.EnsureSuccessStatusCode();

        //        using var document = JsonDocument.Parse(logModel.Response);
        //        Console.WriteLine(document.RootElement.ToString());

        //        var result = JsonSerializer.Deserialize<List<DictionResponse>>(logModel.Response);

        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }


        //}

    }
}
