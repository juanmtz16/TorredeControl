using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class VMPickPack
    {
        public string ExternalOrderId { get; set; }
        public string NumeroOrden { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFinal { get; set; }
        public string EstatusSupplyOrder { get; set; }
        public string TiendaVende { get; set; }
        public string TiendaSurte { get; set; }
        public string EstatusSurtido { get; set; }
        public string EstatusGNC { get; set; }
        public string Correo { get; set; }
        public string MetodoPago { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? Descuento { get; set; }
        public decimal? Envio { get; set; }
        public decimal? Iva { get; set; }
        public decimal? Total { get; set; }
        public string Guia { get; set; }
        public string Carrier { get; set; }
        public string EventCodeIPick { get; set; }
        public string EventCodeIPickDHL { get; set; }
    }
}