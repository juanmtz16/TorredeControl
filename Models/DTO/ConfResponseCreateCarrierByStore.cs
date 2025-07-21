using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models.DTO
{
    public class ConfResponseCreateCarrierByStore
    {
        public bool error { get; set; }
        public string message { get; set; } = string.Empty;
    }
}