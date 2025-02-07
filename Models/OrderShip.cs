using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class OrderShip
    {
        public PedidoHeaderViewModel pedido { get; set; }
        public List<ProductModel> products { get; set; }
        public decimal? precio_total { get; set; }
        public ExternalDestination externalDestination { get; set; }
    }

    public partial class PedidoHeaderViewModel
    {
        public int id { get; set; }
        public string no_pedido { get; set; }
        public string cargo_order_id { get; set; }
        public string rappi_order_id { get; set; }
        public string tracking_url { get; set; }
        public string handoff_code { get; set; }
        public string handshake_code { get; set; }
        public Nullable<int> rappitendero_id { get; set; }
        public string rappitendero_nombre { get; set; }
        public Nullable<int> id_tienda_origen { get; set; }
        public Nullable<int> cantidad_articulos { get; set; }
        public Nullable<decimal> total_peso { get; set; }
        public Nullable<decimal> total_ancho { get; set; }
        public Nullable<decimal> total_alto { get; set; }
        public Nullable<decimal> total_profundidad { get; set; }
        public Nullable<decimal> total_pedido { get; set; }
        public Nullable<int> status_id { get; set; }
        public string no_pedido_nuevo { get; set; }
        public Nullable<System.DateTime> create_date { get; set; }
        public Nullable<System.DateTime> last_update { get; set; }
        public string file_xml { get; set; }
        public Nullable<int> intento { get; set; }
        public string estatus_EOM { get; set; }
    }
}