using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ClientTest.Models
{
    public class LogModel
    {
        public string Url { get; set; }
        public string Method { get; set; }
        public string Action { get; set; }
        public string Request { get; set; }
        public string Response { get; set; }
        public DateTime RequestDate { get; set; } = DateTime.Now;
        public HttpStatusCode StatusCode { get; set; }
        public Exception? Exception { get; set; }
    }
}
