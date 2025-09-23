using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class DashboardTransitoUnionViewModel
    {
        public string NumeroOrden { get; set; }
        public string Carrier { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public string MetodoCompra { get; set; }
        public string TiendaVende { get; set; }
        public string TiendaSurte { get; set; }
        public string EstatusCarrier { get; set; }
        public string EventCodeIPick { get; set; }
        public string Guia { get; set; }
        public DateTime? FechaRecoleccion { get; set; }
        public DateTime? FechaCreacionGuia { get; set; }
        public DateTime? FechaSurtido { get; set; }
        public DateTime? FechaFinal { get; set; }
        public string TipoServicio { get; set; }
    }
}