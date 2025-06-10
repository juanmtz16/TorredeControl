using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TorreControl.Models.Carrier
{
    public class MoovaBilling
    {
        public int? net_price { get; set; }
        public double? taxes { get; set; }
        public double? gross_price { get; set; }
    }

    public class MoovaCoverageResponse
    {
        public int? size_id { get; set; }
        public string size_name { get; set; }
        public int? price { get; set; }
        public MoovaBilling billing { get; set; }
        public string price_formatted { get; set; }
        public string currency { get; set; }
        public string symbol { get; set; }
        public int? quote_id { get; set; }
        public int? kms { get; set; }
        public int? budget_id { get; set; }
        public string token { get; set; }
        public string status { get; set; }
        public string message { get; set; }
        public string code { get; set; }
        public string exception { get; set; }

    }

}