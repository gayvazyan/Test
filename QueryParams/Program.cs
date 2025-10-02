// See https://aka.ms/new-console-template for more information
using QueryParams.Extentions;
using QueryParams.Models;

Console.WriteLine("Hello, World!");


var test = QueryParamExtensionsArcaClinet.QueryParams(new RequestTest1
{
    Id = 1,
    Name = "Garegin",
    Value = "50",
    StringList = new string[3] { "1", "2", "3" }
});

var queryParams = string.Empty.AddQueryParams(new RequestTest1
{
    Id = 1,
    Name = "Garegin",
    Value = "50",
    StringList = new string[3] { "1", "2", "3" }
});







Console.ReadKey();
