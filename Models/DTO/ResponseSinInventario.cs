using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models.DTO
{
    public class ResponseSinInventario
    {
        public string no_pedido { get; set; }
        public string store { get; set; }
        public string no_store { get; set; }
        public System.DateTime fecha { get; set; }
        public string sku { get; set; }
        public int ordenado { get; set; }
        public int inventario_teorico { get; set; }
        public Nullable<int> catalogo_activo { get; set; }
    }
}