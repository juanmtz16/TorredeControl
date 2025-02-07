using System.Text.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class RappiCargoOrderCreate
    {
        public double total_value { get; set; }
        public int user_tip { get; set; }
        public string vehicle_type { get; set; }
        public string payment_method { get; set; }
        public List<ActionPoint> action_points { get; set; }
        public ClientInfo client_info { get; set; }
        public string order_id { get; set; }
        public string in_store_reference_id { get; set; }
        public int preparation_time { get; set; }
    }

    public class RappiCargoOrderCancel
    {
        public string external_order_id { get; set; }
        public string rappi_order_id { get; set; }
        public string cargo_order_id { get; set; }
        public string partner_cancelation_reason { get; set; }
        public string partner_cancelation_reason_other { get; set; }
    }

    public class ActionPoint
    {

        [System.Text.Json.Serialization.JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [JsonPropertyName("products")]
        public List<Product> products { get; set; }
        public string picking_point_id { get; set; }
        public string external_picking_point_id { get; set; }
        public string action_type { get; set; }
        public string location_type { get; set; }
        //order-create
        public string instructions { get; set; }
    }

    public class ClientInfo
    {
        public string email { get; set; }
        public string phone { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string address { get; set; }
        public string lat { get; set; }
        public string lng { get; set; }
        public string city { get; set; }
        //order-create
        public string complement { get; set; }
        public string comments { get; set; }
        public string zip_code { get; set; }

    }
    public class Product
    {
        public string product_id { get; set; }
        public string name { get; set; }
        public int units { get; set; }
        public int unit_price { get; set; }
        public string ean { get; set; }
        public string image_url { get; set; }
    }
}