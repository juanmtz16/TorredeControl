using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ViewModeliDeliveryAlterno
    {
        public string Orden { get; set; }
        public int Cant { get; set; }
        public string Telefono { get; set; }
        public string Cliente { get; set; }
        public string Correo { get; set; }
        public decimal Monto { get; set; }
    }
}