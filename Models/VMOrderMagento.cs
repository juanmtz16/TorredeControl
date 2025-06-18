using System;
using System.Collections.Generic;

namespace TorreControl.Models
{
    public class VMOrderMagento
    {
        public string status { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public string customer_email { get; set; }
        public string customer_firstname { get; set; }
        public string customer_lastname { get; set; }
        public string increment_id { get; set; }
        public decimal grand_total { get; set; }
        public decimal base_discount_amount { get; set; }
        public decimal base_subtotal_incl_tax { get; set; }
        public decimal base_subtotal { get; set; }
        public decimal base_shipping_amount { get; set; }
        public decimal base_tax_amount { get; set; }
        public decimal base_grand_total { get; set; }
        public string shipping_description { get; set; }

        public List<Items> items { get; set; }
        public BillingAddress billing_address { get; set; }
        public Payment payment { get; set; }
        public List<StatusHistory> status_histories { get; set; }
    }

    public class Items
    {
        public string name { get; set; }
        public string item_id { get; set; }
        public int qty_ordered { get; set; }
        public decimal price { get; set; }
        public decimal row_total { get; set; }
        public decimal row_invoiced { get; set; }
        
        public string sku { get; set; }
    }

    public class BillingAddress
    {
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string city { get; set; }
        public string region { get; set; }
        public string postcode { get; set; }
        public List<string> street { get; set; }
        public string telephone { get; set; }
    }

    public class Payment
    {
        public string method { get; set; }
        public decimal amount_ordered { get; set; }
        public string last_trans_id { get; set; }
        public List<string> additional_information { get; set; }
    }

    public class StatusHistory
    {
        public string status { get; set; }
        public string created_at { get; set; }
        public string comment { get; set; }
    }
}
