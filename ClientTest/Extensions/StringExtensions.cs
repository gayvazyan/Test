using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientTest.Extensions
{
    public static class StringExtensions
    {
        public static string AddQueryParams(this string endpoint, object model) =>
            endpoint + QueryString.Create(model.GetQueryParams());
    }
}
