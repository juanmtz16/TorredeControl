using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ViewModelPedidoDetallado
    {
        public string no_pedido { get; set; }
        public double Distancia { get; set; }
        public Tienda tienda { get; set; }
        public ExternalDestination externalDestination { get; set; }
        public List<ViewModelDetalle> detalle { get; set; }
    }
}