using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class VMordermerch
    {
        public string cust_order_no { get; set; }
        public DateTime transaction_date { get; set; }
        public string metodo { get; set; }
    }
}