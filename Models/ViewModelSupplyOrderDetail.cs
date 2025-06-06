using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TorreControl.Models
{
    public class ViewModelSupplyOrderDetail
    {
        public int index { get; set; }
        public string SKU { get; set; }
        public int SuppliedQtty { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public decimal? Lenght { get; set; }
        public decimal? Weight { get; set; }
        public string Descripcion { get; set; }
        public string sat_key { get; set; }

    }
}