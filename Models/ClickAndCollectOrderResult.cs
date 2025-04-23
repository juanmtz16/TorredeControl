
using System;
using System.Collections.Generic;

public class ClickAndCollectOrderResult
{
    public Orderdetails OrderDetails { get; set; }
    public Ordercustomer OrderCustomer { get; set; }
    public List<Orderitem> OrderItems { get; set; }
    public Ordertotals OrderTotals { get; set; }
    public Ordershipping OrderShipping { get; set; }
    public Orderpaymethod OrderPayMethod { get; set; }
    public List<Ordersupplierevent> OrderSupplierEvents { get; set; }
    public Ordernotificationsevent[] OrderNotificationsEvents { get; set; }
}

public class Orderdetails
{
    public string OrderID { get; set; }
    public string OrderExternalOrderID { get; set; }
    public DateTime? OrderDate { get; set; }
    public string OrderType { get; set; }
    public string OrderSalesPerson { get; set; }
    public string AffiliateExternalID { get; set; }
    public string OrderStatus { get; set; }
    public string OrderPurchaseModel { get; set; }
    public string OrderShippingModel { get; set; }
    public string SupplierName { get; set; }
}

public class Ordercustomer
{
    public string CustomerID { get; set; }
    public string CrmID { get; set; }
    public string CustomerFirstName { get; set; }
    public string CustomerLastName { get; set; }
    public string CustomerEmail { get; set; }
}

public class Ordertotals
{
    public string OrderAmountSubTotal { get; set; }
    public string OrderAmountTax { get; set; }
    public string OrderAmountShipping { get; set; }
    public string OrderDiscountDetailsTotal { get; set; }
    public string OrderAmountTotal { get; set; }
}

public class Ordershipping
{
    public string OrderContact { get; set; }
    public object OrderContactPhone { get; set; }
    public object OrderShippingStoreName { get; set; }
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

public class Orderpaymethod
{
    public string OrderPaymentTypeId { get; set; }
    public string[] OrderPaymentInfo { get; set; }
    public string OrderPaymentType { get; set; }
}

public class Orderitem
{
    public string ItemID { get; set; }
    public string ItemShippingService { get; set; }
    public string ItemBrand { get; set; }
    public string ProductCode { get; set; }
    public string ProductPartNo { get; set; }
    public string ItemStatus { get; set; }
    public string OrderItemType { get; set; }
    public string ItemPrice { get; set; }
    public string ItemQuantity { get; set; }
    public string ItemTotal { get; set; }
    public Productsupplier ProductSupplier { get; set; }
}

public class Productsupplier
{
    public string SupplierName { get; set; }
    public string SupplierCompanyName { get; set; }
}

public class Ordersupplierevent
{
    public string EventDate { get; set; }
    public string OrderID { get; set; }
    public string EventCode { get; set; }
    public string EventDesc1 { get; set; }
    public string EventDesc2 { get; set; }
}

public class Ordernotificationsevent
{
    public int OrderNotificationId { get; set; }
    public string OrderNotificationDate { get; set; }
    public string OrderNotificationEventSubject { get; set; }
    public string OrderNotificationEventType { get; set; }
    public string sg_message_id { get; set; }
}
