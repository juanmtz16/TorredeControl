using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ProductModel
    {
        public string SKU { get; set; }
        public int QttyOrdered { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public decimal? Depth { get; set; }
        public decimal? Weight { get; set; }
        public string Descripcion { get; set; }
        public decimal? Precio { get; set; }
        public string upc { get; set; }
    }
}