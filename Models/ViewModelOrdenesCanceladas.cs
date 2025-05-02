using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ViewModelOrdenesCanceladas
    {
        public string Orden { get; set; }
        public string TiendaAsignada { get; set; }
        public int? Tienda_ID { get; set; }
        public int? Piezas { get; set; }
        public DateTime? FechaComprada { get; set; }
        public DateTime? FechaAceptado { get; set; }
        public int? TiempoEspera { get; set; }
        public decimal Distancia { get; set; }
        public DateTime? FechaEntrega { get; set; }
        public DateTime? FechaRecolectada { get; set; }
        public int Tiempo { get; set; }
        public int TiempoTotal { get; set; }
        public int TiempoRecoleccion { get; set; }
        public string Estado { get; set; }
        public string Region { get; set; }
        public string Zona { get; set; }
        public string Motivo { get; set; }

        public string Tipo { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public DateTime? FechaCancelacion { get; set; }
        public string Estatus { get; set; }
        public int? EstatusId { get; set; }

    }
}