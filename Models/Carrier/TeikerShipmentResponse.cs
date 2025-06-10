using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TorreControl.Models.Carrier
{
    public class TeikerShipmentResponse
    {
        public string IdEnvio { get; set; }
        public string Mensaje { get; set; }
        public string Status { get; set; }
        public string InfoGuia { get; set; }
        public string PDF { get; set; }
        //public List<string> Mensaje { get; set; }
    }

}