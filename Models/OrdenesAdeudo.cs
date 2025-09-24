using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class OrdenesAdeudo
    {
        public string rappi_order_id { get; set; }        // rappi_order_id
        public string NumeroOrden { get; set; }         // no_pedido
        public int? TiendaVende { get; set; }         // no_pedido
        public int? TiendaSurte { get; set; }         // no_pedido
        public int? Articulos { get; set; }             // cantidad_articulos
        public decimal? Monto { get; set; }             // cantidad_articulos
        public DateTime? FechaCreacion { get; set; }    // create_date
        public DateTime? FechaSurtido { get; set; }     // last_update
        public string MotivoCancelacion { get; set; }   // motivo
        public DateTime? FechaCancelacion { get; set; } // fecha cancelación
        public bool? Devuelto { get; set; } // fecha cancelación
    }
}