using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ViewModelHeader
    {
        public string no_pedido { get; set; }
        public int? no_store { get; set; }
        public string tienda { get; set; }
        public int? cantidad { get; set; }
        public DateTime? fecha { get; set; }
        public int? status_Id { get; set; }
        public string estatus { get; set; }
        public DateTime? fechaComprada { get; set; }
    }
}