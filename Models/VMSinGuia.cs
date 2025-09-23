using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class VMSinGuia
    {
        public int? Id_SupplyOrder { get; set; }
        public string ExternalOrderId { get; set; }
        public string NumeroOrden { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFinal { get; set; }
        public string EstatusSupplyOrder { get; set; }
        public string TiendaVende { get; set; }
        public string TiendaSurte { get; set; }
        public string EstatusSurtido { get; set; }
        public string EstatusGNC { get; set; }
        public string MetodoCompra { get; set; }
        public string MetodoPago { get; set; }

        // Datos del cliente
        public string Correo { get; set; }
        public string Cliente { get; set; }
        public string Telefono { get; set; }
        public string Estado { get; set; }
        public string Ciudad { get; set; }
        public string Street { get; set; }
        public string Suburb { get; set; }
        public string Number { get; set; }
        public string CodigoPostal { get; set; }
        public string Referencia { get; set; }
        public string Guia { get; set; }
        public string Carrier { get; set; }
        public string EventCodeIPick { get; set; }
        public string EventCodeIPickDHL { get; set; }
    }
}