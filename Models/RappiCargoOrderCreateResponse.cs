using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class RappiCargoOrderCreateResponse
    {
        public Int64 cargo_order_id { get; set; }
        public Int64 rappi_order_id { get; set; }
        public string external_order_id { get; set; }
        public string tracking_url { get; set; }
        public int eta { get; set; }
        public EtaInterval eta_interval { get; set; }
        //public int trip_distance { get; set; }
        //public int estimated_price { get; set; }
        public bool requires_handshake { get; set; }
        public string message { get; set; }
        public string type { get; set; }
        public string code { get; set; }
        public int status { get; set; }
        public string field { get; set; }
    }

    public class EtaInterval
    {
        public int lower { get; set; }
        public int upper { get; set; }
    }
}