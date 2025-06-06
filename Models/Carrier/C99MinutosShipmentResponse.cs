using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TorreControl.Models.Carrier
{
    public class C99MinutosShipmentResponse
    {
        public string traceId { get; set; }
        public string message { get; set; }
        public C99MinutosDataShipmentResponse data { get; set; }
    }

    public class C99MinutosDataShipmentResponse
    {
        public string id { get; set; }
        public List<ShipmentsResponse> shipments { get; set; }
    }

    public class ShipmentsResponse
    {
        public SenderResponse sender { get; set; }
        public RecipientResponse recipient { get; set; }
        public OriginResponse origin { get; set; }
        public DestinationResponse destination { get; set; }
        public string id { get; set; }
        public string internalKey { get; set; }
        public string deliveryType { get; set; }
        public string trackingId { get; set; }
    }

    public class SenderResponse
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string phone { get; set; }
        public string provider { get; set; }
        public string email { get; set; }
    }

    public class RecipientResponse
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string phone { get; set; }
        public string provider { get; set; }
        public string email { get; set; }
    }

    public class OriginResponse
    {
        public string locationId { get; set; }
        public string lat { get; set; }
        public string lng { get; set; }
        public string address { get; set; }
        public string country { get; set; }
        public string type { get; set; }
        public string reference { get; set; }
        public string zipcode { get; set; }
    }
    public class DestinationResponse
    {
        public string locationId { get; set; }
        public string lat { get; set; }
        public string lng { get; set; }
        public string address { get; set; }
        public string country { get; set; }
        public string type { get; set; }
        public string reference { get; set; }
        public string zipcode { get; set; }
    }

    public class C99MinutosDocumentGuideResponse
    {
        public string traceId { get; set; }
        public string message { get; set; }
        public List<DataDocumentGuideResponse> data { get; set; }
    }

    public class DataDocumentGuideResponse
    {
        public string id { get; set; }
        public string pdf { get; set; }
    }


}