using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class EmailModel
    {
        public string no_pedido { get; set; }
        public string cliente { get; set; }
        public string origen { get; set; }
        public string destino { get; set; }
        public DateTime startdate { get; set; }
        public DateTime enddate { get; set; }
        public string motivo { get; set; }
    }
}