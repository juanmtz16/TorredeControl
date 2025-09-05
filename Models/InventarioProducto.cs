using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class InventarioProducto
    {
        public string location_code { get; set; }
        public string location_name { get; set; }
        public string long_desc { get; set; }
        public string style_code { get; set; }
        public string Region { get; set; }
        public string Zona { get; set; }
        public int disponible { get; set; }
        public int reservado { get; set; }
        public int discrepancia { get; set; }
        public int en_transito { get; set; }
        public int shipping { get; set; }
        public int TotalRegistros { get; set; }
        public int total_general => disponible + reservado + discrepancia + en_transito;
    }
}