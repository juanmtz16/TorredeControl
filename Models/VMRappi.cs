using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class VMRappi
    {
        public string NumeroOrden { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFinal { get; set; }
        public string TiendaVende { get; set; }
        public int? TiendaSurte { get; set; }
        public string Carrier { get; set; }
        public string Guia { get; set; }
        public string Tipo_Servicio { get; set; }
        public string Correo { get; set; }
        public decimal? Total { get; set; }
        public string Estatus { get; set; }
        public bool? DiaSiguiente { get; set; }
        public string EstatusRappi { get; set; }
    }
}