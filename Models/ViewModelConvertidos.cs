using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ViewModelConvertidos
    {
        public string no_pedido { get; set; }
        public string Cliente { get; set; }
        public DateTime FechaConvertido { get; set; }
        public decimal Total { get; set; }
        public int CantProd { get; set; }
    }
}