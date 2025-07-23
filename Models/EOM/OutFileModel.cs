using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TorreControl.Models.EOM
{
    public class OutFileModel
    {
        public string Description { get; set; }
        public Source InventorySource { get; set; }
        public Destination Destination { get; set; }
        public SuppliedSheets SuppliedSheet { get; set; }
        public List<Order> Orders { get; set; }
        public ShipCarrier Carrier { get; set; }
        public DateTime EndSuppliedDate { get; set; }
    }

    public class ShipCarrier
    {
        public string TrackingNumber { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class Source
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    public class Destination
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class SuppliedSheets
    {
        public string Barcode { get; set; }
        public DateTime OrderDate { get; set; }
        public string PayMethod { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? Discount { get; set; }
        public decimal? ShippingCosts { get; set; }
        public decimal? IVA { get; set; }
        public decimal? Total { get; set; }
    }

    public class Order
    {
        public OrderType OrderType { get; set; }
        public string GroupingReference { get; set; }
        public string ExternalOrderId { get; set; }
        public ExternalDestination ExternalDestination { get; set; }
        public List<OrderProduct> Products { get; set; }
        //public ShipCarrier Carrier { get; set; }
        public int TotalUnits { get; set; }
    }

    public class ExternalDestination
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string Suburb { get; set; }
        public string Number { get; set; }
        public string PostalCode { get; set; }
        public string AddressReference { get; set; }

    }

    public class OrderProduct
    {
        public string Sku { get; set; }
        public int ToSend { get; set; }
        public int ToCancel { get; set; }
        public decimal? Price { get; set; }
        public int? ExternalItemId { get; set; }
        public decimal? UnitDiscount { get; set; }
        public decimal? UnitIVA { get; set; }
        public decimal? UnitVits { get; set; }
        public string TrackingNumber { get; set; }
        public int? CarrierId { get; set; }
        public string CarrierName { get; set; }
        public DateTime EndSuppliedDate { get; set; }
    }

    public class OrderType
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

}