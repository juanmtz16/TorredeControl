using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class VMOrdRec
    {
        public string No_pedido { get; set; }
        public string OrderStatus { get; set; }
        public DateTime? Order_date { get; set; }
        //    public DateTime? FechaCancelacion { get; set; }
        //    public string MetodoCompra { get; set; }
        //    public string TiendaQueVende { get; set; }
        //    public string MetodoEntrega { get; set; }
        //    public decimal Total { get; set; }
    }
}