using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TorreControl.Models.Carrier
{
    public class CarrierTokenResponse
    {
        public int responseCode { get; set; }
        public string message { get; set; }
        //origin- 99 minutos
        public string token { get; set; }
        public string expires_in { get; set; }
        public string token_type { get; set; }

        //origin- spidy
        public string employee_name { get; set; }
        public bool firstLogin { get; set; }
        public string userImage { get; set; }
        public string email { get; set; }
        public string user_cve { get; set; }

        //origin - 
    }


    public class CarrierShipmentResponse
    {
        public int responseCode { get; set; }
        public string message { get; set; }

        public string order_id { get; set; }
        public string shipment_id { get; set; }
        public string internalKey { get; set; }
        public string deliveryType { get; set; }
        public string trackingId { get; set; }

        //99 minutos
        public string traceId { get; set; }
        public string apikey { get; set; }
        public string pdf { get; set; }

        public string price { get; set; }

        //spidy
        public int package_id { get; set; }
        public string tracking_number { get; set; }
        public string label_image_url { get; set; }

        //moova
        public string appId { get; set; }
        public string url_pdf { get; set; }
        public string package_size { get; set; }
    }

    public class CarrierDataShipmentResponse
    {
        public string message { get; set; }
        public int orderFolio { get; set; }
        public string provider { get; set; }
        public string service_type { get; set; }
        public string currency { get; set; }
        public float amount { get; set; }
        public string delivery_tea { get; set; }
        public List<PackageShipmentResponse> packages { get; set; }


        //99 minutos
        public List<ShipmentResponse> shipments { get; set; }

        public string id { get; set; }
        public string pdf { get; set; }
    }

    public class PackageShipmentResponse
    {
        public int package_id { get; set; }
        public int tracking_number { get; set; }
        public string label_image_url { get; set; }
    }
    public class ShipmentResponse
    {
        public string id { get; set; }
        public string internalKey { get; set; }
        public string deliveryType { get; set; }
        public string trackingId { get; set; }

    }


    public class CarrierPackageShipmentResponse
    {
        public int package_id { get; set; }
        public int tracking_number { get; set; }
        public string label_image_url { get; set; }
    }


}