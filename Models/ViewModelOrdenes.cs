using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ViewModelOrdenes
    {
        public int? requestId { get; set; }
        public string orden { get; set; }
        public string metodo_compra { get; set; }
        public string ciudad_compra { get; set; }
        public string cliente_nombre { get; set; }
        public string cliente_correo { get; set; }
        public string cliente_telefono { get; set; }
        public string cliente_direccion { get; set; }

        public int? piezas { get; set; }
        public float? tiempo_preparacion { get; set; }
        public float? tiempo_recoleccion { get; set; }
        public string id_tienda_surtido { get; set; }
        public string desc_tienda_surtido { get; set; }

        public string metodo_entrega { get; set; }
        public string numero_guia { get; set; }
        public float? tiempo_transito { get; set; }
        public float? tiempo_total { get; set; }
        public decimal? total_orden { get; set; }
        public string metodo_pago { get; set; }
        public string desc_carrier { get; set; }

        public string estatus { get; set; }
        public string estatus_id { get; set; }
        public string estatus_carrier { get; set; }
        public string estatus_recoleccion { get; set; }

        public string sla_promesa { get; set; }
        public string orden_perfecta { get; set; }

        public string tienda_origen { get; set; }
        public string tienda_surtido { get; set; }
        public string paqueteria { get; set; }

        public string arch_guia { get; set; }
        public string tracking_url { get; set; }

        public Nullable<System.DateTime> fecha_orden { get; set; }
        public Nullable<System.DateTime> fecha_con_guia { get; set; }
        public Nullable<System.DateTime> fecha_surtido { get; set; }
        public Nullable<System.DateTime> fecha_recolectada { get; set; }
        public Nullable<System.DateTime> fecha_entrega { get; set; }

        public string tienda_ubicacion { get; set; }

        public Boolean recuperado { get; set; }
        public Nullable<double> distancia { get; set; }

        // Propiedades formateadas como string ISO
        public string fecha_orden_str => fecha_orden?.ToString("yyyy-MM-ddTHH:mm:ss");
        public string fecha_recolectada_str => fecha_recolectada?.ToString("yyyy-MM-ddTHH:mm:ss");
        public string fecha_entrega_str => fecha_entrega?.ToString("yyyy-MM-ddTHH:mm:ss");

        /*productos*/
        public List<ViewModelOrdenProduct> products { get; set; }

        /*historial tracking*/
        public List<ViewModelOrdenTracking> tracking { get; set; }

        /*listado carries disponibles*/
        public List<ViewModelOrdenCarriers> carriers { get; set; }

        /* Estos datos solo se mostrará para consulta individual */
        public OrderTotals OrderTotals { get; set; }
        public List<OrderNotificationEvent> OrderNotificationsEvents { get; set; }


        /* Indicador de origen de ruta, si viene de la ruta del visor o de individual 
         * (solo se toma en cuenta si viene de individual se mostrará tablas de totales) */
        public string origin { get; set; }
    }
}