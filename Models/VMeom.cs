using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class VMeom
    {
        public string order_id { get; set; }
        public string orden_number { get; set; }
        public string order_type { get; set; }
        public Nullable<System.DateTime> transaction_date { get; set; }
        public Nullable<System.DateTime> order_date { get; set; }
        public string OrderStatus { get; set; }
        public string affiliate_externalid { get; set; }
        public double order_total { get; set; }
        public string customer_crm_id { get; set; }
        public string customer_email { get; set; }
        public string customer_firstname { get; set; }
        public string customer_lastname { get; set; }
        public Nullable<System.DateTime> fecha_creacion { get; set; }
        public Nullable<System.DateTime> fecha_modificacion { get; set; }
        public Nullable<System.DateTime> fecha_orden { get; set; }
    }
}