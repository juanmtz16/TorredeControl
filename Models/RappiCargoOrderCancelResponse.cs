using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class RappiCargoOrderCancelResponse
    {
        public bool successfull { get; set; }
        public string message { get; set; }
        public string type { get; set; }
        public string code { get; set; }
        public int status { get; set; }
        public string field { get; set; }
    }
}