using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ViewModelEnTransito
    {
        public string no_pedido { get; set; }
        public int? id_tienda_origen { get; set; }
        public string tienda { get; set; }
        public int? cantidad_articulos { get; set; }
        public int TiempoEnTransito { get; set; }
        public DateTime last_update { get; set; }
        public string tracking_url { get; set; }
        
    }
}