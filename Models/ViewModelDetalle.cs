using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ViewModelDetalle
    {
        public int store { get; set; }
        public string sku { get; set; }
        public string Descripcion { get; set; }
        public int? cantidad { get; set; }
        public decimal? precio { get; set; }
        public int inventario { get; set; }
    }
}