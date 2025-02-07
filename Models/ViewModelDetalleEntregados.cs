using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ViewModelDetalleEntregados
    {
        public string no_pedido { get; set; }
        public string cliente { get; set; }
        public string direccion { get; set; }
        public string telefono { get; set; }
        public string email { get; set; }

        public List<TorreControl.Models.ViewModelDetalle> productos { get; set; }
    }
}