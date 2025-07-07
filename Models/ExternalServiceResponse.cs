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
        public Details Details { get; set; }
    }
    public class Details
    {
        public int? PreFolio { get; set; }
        public string Error { get; set; } 
        public int? Folio { get; set; }
    }

    
}

