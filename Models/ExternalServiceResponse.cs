using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ExternalServiceResponse
    {
        public int Status { get; set; }
        public string Message { get; set; }
        public dynamic Details { get; set; }
    }
}

