using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class DashboardTransitoRappiViewModel
    {
        public string NumeroOrden { get; set; }
        public string RappiOrder_Id { get; set; }
        public string Carrier { get; set; }
        public string EstatusOrden { get; set; }
        public string MetodoCompra { get; set; }
        public string Tienda_Vende { get; set; }
        public int Tienda_Surte { get; set; }
        public string No_Guia { get; set; }
        public string Tipo_Servicio { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public DateTime? FechaCreacionGuia { get; set; }
        public DateTime? FechaSurtidoRappi { get; set; } 
        public DateTime? FechaEntrega { get; set; } 
        public string EstatusRappi { get; set; }
    }
}