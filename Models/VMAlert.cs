using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class VMAlert
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public string InnerMessage { get; set; }
        public string Type { get; set; }

        public bool success { get;set; }
    }
}