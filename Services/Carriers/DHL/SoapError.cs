

using System.Web.Configuration;

namespace TorreControl.Services.Carriers.DHL {
    public class SoapError
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string Detail { get; set; }
    }
}