using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class VMdetprod
    {
        public string SKU { get; set; }
        public string Descripcion { get; set; }
        public string Estatus { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal TotalProducto { get; set; }

    }
}