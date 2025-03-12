using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class VMReporteUTF
    {
        public string orden { get; set; }
        public DateTime fecha_compra { get; set; }
        public string metodo_compra { get; set; }
        public string order_type { get; set; }
        public string tienda_vende { get; set; }
        public decimal total { get; set; }
        public string sku { get; set; }
        public int cantidad { get; set; }
        public decimal item_precio { get; set; }
        public string desctription { get; set; }
    }
}