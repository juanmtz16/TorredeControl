using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class VMapi
    {
        public OrderDetails OrderDetails { get; set; }
        public OrderCustomer2 OrderCustomer { get; set; }
        public List<OrderItem> OrderItems { get; set; }
        public OrderTotals OrderTotals { get; set; }
        public OrderShipping OrderShipping { get; set; }
        public OrderPayMethod OrderPayMethod { get; set; }
        public List<OrderSupplierEvent> OrderSupplierEvents { get; set; }
        public List<OrderNotificationEvent> OrderNotificationsEvents { get; set; }
    }
    public class OrderDetails
    {
        public string OrderID { get; set; }
        public string OrderExternalOrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderType { get; set; }
        public string OrderSalesPerson { get; set; }
        public string AffiliateExternalID { get; set; }
        public string OrderStatus { get; set; }
        public string OrderPurchaseModel { get; set; }
        public string OrderShippingModel { get; set; }
        public string SupplierName { get; set; }
        public string PayMethod { get; set; }
    }

    public class OrderCustomer2
    {
        public string CustomerID { get; set; }
        public string CrmID { get; set; }
        public string CustomerFirstName { get; set; }
        public string CustomerLastName { get; set; }
        public string CustomerEmail { get; set; }
    }

    public class ProductSupplier
    {
        public string SupplierName { get; set; }
        public string SupplierCompanyName { get; set; }
    }

    public class OrderItem
    {
        public string ItemID { get; set; }
        public string ItemShippingService { get; set; }
        public string ItemBrand { get; set; }
        public string ProductCode { get; set; }
        public string ProductPartNo { get; set; }
        public string ItemStatus { get; set; }
        public string OrderItemType { get; set; }
        public decimal ItemPrice { get; set; }
        public int ItemQuantity { get; set; }
        public decimal ItemTotal { get; set; }
        public ProductSupplier ProductSupplier { get; set; }
    }

    public class OrderTotals
    {
        public decimal OrderAmountSubTotal { get; set; }
        public decimal OrderAmountTax { get; set; }
        public decimal OrderAmountShipping { get; set; }
        public decimal OrderDiscountDetailsTotal { get; set; }
        public decimal OrderAmountTotal { get; set; }
    }

    public class OrderShipping
    {
        public string OrderContact { get; set; }
        public string OrderContactPhone { get; set; }
        public string OrderShippingStoreName { get; set; }
        public string OrderShippingAddress1 { get; set; }
        public string OrderShippingAddress2 { get; set; }
        public string OrderShippingCity { get; set; }
        public string OrderShippingStateProvince { get; set; }
        public string OrderShippingZip { get; set; }
        public string OrderShippingPhone { get; set; }
        public string OrderShippingFax { get; set; }
        public string OrderShippingCountry { get; set; }
        public string OrderPOBlurb { get; set; }
        public string OrderShippingCountryCode { get; set; }
        public string OrderShippingCountryISOCode { get; set; }
        public string OrderShippingLocation { get; set; }
    }

    public class OrderPayMethod
    {
        public string OrderPaymentTypeId { get; set; }
        public List<string> OrderPaymentInfo { get; set; }
        public string OrderPaymentType { get; set; }
    }

    public class OrderSupplierEvent
    {
        public string EventDate { get; set; }

        public DateTime? ParsedEventDate =>
            DateTime.TryParse(EventDate, out var dt) ? dt : (DateTime?)null;
        public string OrderID { get; set; }
        public string EventCode { get; set; }
        public string EventDesc1 { get; set; }
        public string EventDesc2 { get; set; }
    }

    public class OrderNotificationEvent
    {
        public int OrderNotificationId { get; set; }
        public string OrderNotificationDate { get; set; }

        public DateTime? ParsedOrderNotificationDate =>
            DateTime.TryParse(OrderNotificationDate, out var dt) ? dt : (DateTime?)null;
        public string OrderNotificationEventSubject { get; set; }
        public string OrderNotificationEventType { get; set; }
        public string sg_message_id { get; set; }
    }
}