using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class VMEnEspera
    {
        public string NumeroOrden { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public DateTime? FechaFinal { get; set; }
        public int? TiendaOrigen { get; set; }
        public string TiendaDescripcion { get; set; }
        public string Estatus { get; set; }
        public decimal Total { get; set; }
    }
}