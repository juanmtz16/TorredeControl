using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ViewModelProductosReasignados
    {
        public string Tienda { get; set; }
        public string CodigoProducto { get; set; }
        public string Descripcion { get; set; }
        public int cantidad { get; set; }
        public int InventarioTeorico { get; set; }
    }
}