using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ViewModelPedidoDetalladoGeneral
    {
        public string no_pedido { get; set; }
        public double Distancia { get; set; }
        public Tienda tienda { get; set; }
        public ExternalDestination externalDestination { get; set; }
        public List<ViewModelDetalle> detalle { get; set; }

        public double? latitud_tienda { get; set; }
        public double? longitud_tienda { get; set; }
        public double? latitud_destino { get; set; }
        public double? longitud_destino { get; set; }
        public string direccion_origen { get; set; }
        public string direccion_destino { get; set; }
    }
}