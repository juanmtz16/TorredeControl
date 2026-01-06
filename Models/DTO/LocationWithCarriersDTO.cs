using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models.DTO
{
    public class LocationWithCarriersDTO
    {
        public string location_code { get; set; }
        public string location_name { get; set; }
        public Nullable<bool> allow_customer_shipment_flag { get; set; }
        public string email { get; set; }
        public string phone_number { get; set; }
        public string address { get; set; }
        public string zip_code { get; set; }
        public List<string> collection_point_type { get; set; } = new List<string>();
        public Nullable<decimal> latitude { get; set; }
        public Nullable<decimal> longitude { get; set; }
        public List<ConfCarrierByStoreDTO> carriers { get; set; } = new List<ConfCarrierByStoreDTO>();
    }
}