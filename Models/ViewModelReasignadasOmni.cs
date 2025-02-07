using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ViewModelReasignadasOmni
    {
        public string Orden { get; set; }
        public int? Piezas { get; set; }
        public DateTime? FechaComprado { get; set; }
        public int? ReasignadaID { get; set; }
        public string ReasignadaNombre { get; set; }
        public string TiendaShippingId { get; set; }
        public string Motivo { get; set; }
    }
}