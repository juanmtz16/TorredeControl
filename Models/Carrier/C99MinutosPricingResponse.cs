using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TorreControl.Models.Carrier
{
    public class C99MinutosPricingResponse
    {
        public string traceId { get; set; }
        public string message { get; set; }
        public DataPricingResponse data { get; set; }

    }

    public class DataPricingResponse
    {
        public string price { get; set; }
    }

}