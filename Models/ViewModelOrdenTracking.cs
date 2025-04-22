using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ViewModelOrdenTracking
    {
        public string no_pedido { get; set; }
        public DateTime? fecha_reg { get; set; }
        public string CodeEvent { get; set; }
        public string descripcion_evento { get; set; }
        public string extra { get; set; }
    }
}