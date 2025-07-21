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
        public List<ConfCarrierByStoreDTO> carriers { get; set; }
    }
}