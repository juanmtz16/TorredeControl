using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TorreControl.Models.Carrier
{
    public class CarrierShipmentRequest
    {
        public string token { get; set; }
        public string user { get; set; }
        public string password { get; set; }
        public string appId { get; set; }
        public CarrierTrip trip { get; set; }
    }

    public class CarrierTrip
    {
        public string comments { get; set; }
        public string orderFolio { get; set; }
        public string order_number { get; set; }
        //public DateTime order_timestamp_d { get; set; }
        //public DateTime order_timestamp_interval_e { get; set; }
        //public DateTime order_timestamp_interval_s { get; set; }
        //public DateTime order_timestamp_o { get; set; }
        public string order_timestamp_d { get; set; }
        public string order_timestamp_interval_e { get; set; }
        public string order_timestamp_interval_s { get; set; }
        public string order_timestamp_o { get; set; }
        public int order_uploading_time { get; set; }
        public int package_counts { get; set; }
        public List<CarrierPackageShipmentRequest> packages { get; set; }
        public string deliveryType { get; set; }
        public string tipoTarifa { get; set; }
        public bool hasCoverage { get; set; }
        public string payment_type
        {
            get
            {
                return "EFECTIVO";
            }
        }
        public string provider
        {
            get
            {
                return "GNC";
            }
        }
        public string recipient_city { get; set; }
        public string recipient_companyname { get; set; }
        public string recipient_country { get; set; }
        public string recipient_email { get; set; }
        public int recipient_latitude { get; set; }
        public int recipient_longitude { get; set; }
        public string recipient_name { get; set; }
        public string recipient_phone { get; set; }
        public string recipient_postalcode { get; set; }
        public string recipient_street { get; set; }
        public string recipient_address { get; set; }
        public string recipient_suburb { get; set; }
        public string recipient_state { get; set; }
        public string recipient_number { get; set; }
        public string route
        {
            get
            {
                return "";
            }
        }
        public string service_type
        {
            get
            {
                return "VIAJE";
            }
        }
        public string shipper_city { get; set; }
        public string shipper_companyname { get; set; }
        public string shipper_country { get; set; }
        public string shipper_email { get; set; }
        public string shipper_name { get; set; }
        public string shipper_phone { get; set; }
        public string shipper_postalcode { get; set; }
        public string shipper_street { get; set; }
        public string shipper_address { get; set; }
        public string shipper_state { get; set; }
        public string shipper_latitude { get; set; }
        public string shipper_longitude { get; set; }

        public string shipper_reference { get; set; }

        public string order_driver
        {
            //get { return "Spidy"; }
            get { return ""; }
        }
        public string vehicle_name
        {
            //get { return "Spidy"; }
            get { return ""; }
        }
        public string vehicle_plate
        {
            //get { return "Spidy"; }
            get { return ""; }
        }
    }

    public class CarrierPackageShipmentRequest
    {
        public List<CarrierItem> items { get; set; }
        public string package_height { get; set; }
        public int package_id { get; set; }
        public string package_length { get; set; }
        public string package_value
        {
            get
            {
                return "";
            }
        }
        public string package_weigth { get; set; }
        public string package_width { get; set; }
        public string package_standar99_size { get; set; }
    }

    public class CarrierItem
    {
        public string description { get; set; }
        public int pieces { get; set; }
        public string size { get; set; }
        public string SKU { get; set; }
        public string item_weigth { get; set; }
        public string item_width { get; set; }
        public string item_length { get; set; }
        public string item_height { get; set; }
        public string product_service_code { get; set; }
    }


}