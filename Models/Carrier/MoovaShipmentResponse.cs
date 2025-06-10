using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TorreControl.Models.Carrier
{
    public class MoovaShipmentResponse
    {
        public string id { get; set; }
        public string scheduledDate { get; set; }
        public string deliveryTimeRange { get; set; }
        public string type { get; set; }
        public string size { get; set; }
        public string priceFormatted { get; set; }
        public string price { get; set; }
        public string currency { get; set; }
        public From from { get; set; }
        public To to { get; set; }
        public string status { get; set; }
        public string secretCode { get; set; }
        public string internalCode { get; set; }
        public string internalOrderId { get; set; }
        public string description { get; set; }
        public string hash { get; set; }
        public string message { get; set; }
        public MoovaExtra extra { get; set; }
        public MoovaConfig conf { get; set; }
        public DeliveryInfo deliveryInfo { get; set; }
        public List<StatusHistory> statusHistory { get; set; }
        public List<ActiveSetting> activeSettings { get; set; }
        public List<object> services { get; set; }
        public RelatedShippings relatedShippings { get; set; }
        public List<MoovaItem> items { get; set; }
        public string createdAt { get; set; }
        public object addressErrors { get; set; }
    }


    public class ActiveSetting
    {
        public int? id { get; set; }
        public string name { get; set; }
        public int? apply_to_all { get; set; }
        public string description { get; set; }
        public string message { get; set; }
        public string created_at { get; set; }
        public string updated_at { get; set; }
        public object deleted_at { get; set; }
        public string laravel_through_key { get; set; }
    }

    public class MoovaConfig
    {
        public bool assurance { get; set; }
    }

    public class MoovaExtra
    {
        public string from { get; set; }
    }

    public class Coords
    {
        public double? lat { get; set; }
        public double? lng { get; set; }
    }

    public class DeliveryInfo
    {
        public string courier { get; set; }
        public string lat { get; set; }
        public string lng { get; set; }
        public Receiver receiver { get; set; }
    }

    public class From
    {
        public int? placeId { get; set; }
        public string googlePlaceId { get; set; }
        public string address { get; set; }
        public string addressExtra { get; set; }
        public string contact { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string instructions { get; set; }
        public Coords coords { get; set; }
    }

    public class MoovaItem
    {
        public string description { get; set; }
        public string referenceCode { get; set; }
        public string serialNumber { get; set; }
        public int? weight { get; set; }
        public int? length { get; set; }
        public int? width { get; set; }
        public int? height { get; set; }
        public int? quantity { get; set; }
        public string meta { get; set; }
    }

    public class Receiver
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string scannedInfo { get; set; }
    }

    public class RelatedShippings
    {
        public string previous { get; set; }
        public string next { get; set; }
    }

    public class StatusHistory
    {
        public string status { get; set; }
        public string details { get; set; }
        public string createdAt { get; set; }
    }

    public class To
    {
        public int? placeId { get; set; }
        public string googlePlaceId { get; set; }
        public string address { get; set; }
        public string addressExtra { get; set; }
        public string contact { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string instructions { get; set; }
        public Coords coords { get; set; }
    }


    public class MoovaDocumentGuideResponse
    {
        public string status { get; set; }
        public string label { get; set; }
        public int? code { get; set; }
        public string message { get; set; }
        public string exception { get; set; }
        public int? line { get; set; }
        public string file { get; set; }
    }

}