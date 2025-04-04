using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public partial class VMDetalleOmni
    {
        public string No_pedido { get; set; }
        public string OrderStatus { get; set; }
        public DateTime? Order_date { get; set; }
        public string Order_type { get; set; }
        public string Affiliate_externalid { get; set; }
        public string Email { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public decimal Total { get; set; }
        public string Descripcion { get; set; }
        public List<VMdetprod> Productos { get; set; }  // Lista de productos
        public List<EstadoPedido> EstatusList { get; set; } // Estado de pedidos
        public ExternalDestination ExternalDestination { get; set; }
    }
}