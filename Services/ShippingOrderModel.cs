using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Serialization;

namespace TorreControl.Services
{
    [XmlRoot(ElementName = "Orders")]
    public class Orders
    {
        [XmlElement(ElementName = "Order")]
        public Order order { get; set; }

    }

    [XmlRoot(ElementName = "Order")]
    public class Order
    {
        [XmlElement(ElementName = "OrderExternalOrderID")]
        public string OrderExternalOrderID { get; set; }
        [XmlElement(ElementName = "OrderStatusId")]
        public string OrderStatusId { get; set; }
        [XmlElement(ElementName = "OrderContact")]
        public string OrderContact { get; set; }
        [XmlElement(ElementName = "FirstName")]
        public string FirstName { get; set; }
        [XmlElement(ElementName = "LastName")]
        public string LastName { get; set; }
        [XmlElement(ElementName = "OrderDate")]
        public string OrderDate { get; set; }
        [XmlElement(ElementName = "OrderAmount")]
        public string OrderAmount { get; set; }
        [XmlElement(ElementName = "OrderPaymentTypeId")]
        public string OrderPaymentTypeId { get; set; }
        [XmlElement(ElementName = "OrderPaymentType")]
        public string OrderPaymentType { get; set; }

        [XmlElement(ElementName = "OrderDiscountDetailsTotal")]
        public string OrderDiscountDetailsTotal { get; set; }

        [XmlElement(ElementName = "OrderAmountShipping")]
        public string OrderAmountShipping { get; set; }
        [XmlElement(ElementName = "OrderAmountTotal")]
        public string OrderAmountTotal { get; set; }
        [XmlElement(ElementName = "OrderAmountTax")]
        public string OrderAmountTax { get; set; }
        [XmlElement(ElementName = "ExternalAffId")]
        public string ExternalAffId { get; set; }
        [XmlElement(ElementName = "OrderShippingAddress1")]
        public string OrderShippingAddress1 { get; set; }
        [XmlElement(ElementName = "OrderShippingAddress2")]
        public string OrderShippingAddress2 { get; set; }
        [XmlElement(ElementName = "OrderShippingCity")]
        public string OrderShippingCity { get; set; }
        [XmlElement(ElementName = "OrderShippingStateProvince")]
        public string OrderShippingStateProvince { get; set; }
        [XmlElement(ElementName = "OrderShippingZip")]
        public int OrderShippingZip { get; set; }
        [XmlElement(ElementName = "OrderShippingPhone")]
        public string OrderShippingPhone { get; set; }
        [XmlElement(ElementName = "OrderShippingCountry")]
        public string OrderShippingCountry { get; set; }
        [XmlElement(ElementName = "OrderShippingCountryCode")]
        public string OrderShippingCountryCode { get; set; }
        [XmlElement(ElementName = "OrderShippingCountryISOCode")]
        public string OrderShippingCountryISOCode { get; set; }
        [XmlElement(ElementName = "OrderAmountShippingTax")]
        public string OrderAmountShippingTax { get; set; }
        [XmlElement(ElementName = "OrderAmountCoupon")]
        public string OrderAmountCoupon { get; set; }
        [XmlElement(ElementName = "OrderGiftWrapping")]
        public string OrderGiftWrapping { get; set; }
        [XmlElement(ElementName = "OrderGiftWrappingCost")]
        public string OrderGiftWrappingCost { get; set; }
        [XmlElement(ElementName = "OrderCustomer")]
        public OrderCustomer OrderCustomer { get; set; }
        [XmlElement(ElementName = "OrderAuths")]
        public OrderAuths OrderAuths { get; set; }
        [XmlElement(ElementName = "OrderItems")]
        public OrderItems orderItems { get; set; }
        [XmlElement(ElementName = "CustomData1")]
        public string CustomData1 { get; set; }
        [XmlElement(ElementName = "CustomData2")]
        public string CustomData2 { get; set; }
        [XmlElement(ElementName = "CustomData3")]
        public string CustomData3 { get; set; }
        [XmlElement(ElementName = "CustomData4")]
        public string CustomData4 { get; set; }
        [XmlElement(ElementName = "orderShippingLatitude")]
        public string orderShippingLatitude { get; set; }
        [XmlElement(ElementName = "orderShippingLongitude")]
        public string orderShippingLongitude { get; set; }
        [XmlElement(ElementName = "OrderType")]
        public string OrderType { get; set; }
        [XmlElement(ElementName = "OrderStatus")]
        public string OrderStatus { get; set; }
    }
    [XmlRoot(ElementName = "OrderCustomer")]
    public class OrderCustomer
    {
        [XmlElement(ElementName = "CustomerName")]
        public string CustomerName { get; set; }
        [XmlElement(ElementName = "CustomerFirstName")]
        public string CustomerFirstName { get; set; }
        [XmlElement(ElementName = "CustomerLastName")]
        public string CustomerLastName { get; set; }
        [XmlElement(ElementName = "CustomerAddress1")]
        public string CustomerAddress1 { get; set; }
        [XmlElement(ElementName = "CustomerAddress2")]
        public string CustomerAddress2 { get; set; }
        [XmlElement(ElementName = "CustomerCity")]
        public string CustomerCity { get; set; }
        [XmlElement(ElementName = "CustomerStateProvince")]
        public string CustomerStateProvince { get; set; }
        [XmlElement(ElementName = "CustomerPostalCode")]
        public string CustomerPostalCode { get; set; }
        [XmlElement(ElementName = "CustomerCountry")]
        public string CustomerCountry { get; set; }
        [XmlElement(ElementName = "CustomerCountryCode")]
        public string CustomerCountryCode { get; set; }
        [XmlElement(ElementName = "CustomerEmail")]
        public string CustomerEmail { get; set; }
        [XmlElement(ElementName = "CustomerPhone")]
        public string CustomerPhone { get; set; }
        [XmlElement(ElementName = "CustomerExternalID")]
        public string CustomerExternalID { get; set; }

    }
    [XmlRoot(ElementName = "OrderAuths")]
    public class OrderAuths
    {
        [XmlElement(ElementName = "OrderAuth")]
        public OrderAuth orderAuth { get; set; }
    }
    [XmlRoot(ElementName = "OrderAuth")]
    public class OrderAuth
    {
        [XmlElement(ElementName = "DateAuthorized")]
        public DateTime DateAuthorized { get; set; }
        [XmlElement(ElementName = "AuthOrderNumber")]
        public string AuthOrderNumber { get; set; }
        [XmlElement(ElementName = "CardAuthCode")]
        public string CardAuthCode { get; set; }
        [XmlElement(ElementName = "AuthAmount")]
        public string AuthAmount { get; set; }
        [XmlElement(ElementName = "AvailableAmount")]
        public string AvailableAmount { get; set; }
        [XmlElement(ElementName = "OrderAuthID")]
        public string OrderAuthID { get; set; }

    }
    [XmlRoot(ElementName = "OrderItems")]
    public class OrderItems
    {
        [XmlElement(ElementName = "Item")]
        public List<Item> item { get; set; }
    }

    [XmlRoot(ElementName = "ItemProduct")]
    public class ItemProduct
    {
        [XmlElement(ElementName = "ProductPartNo")]
        public string ProductPartNo { get; set; }
        [XmlElement(ElementName = "ProductCode")]
        public string ProductCode { get; set; }
    }
    [XmlRoot(ElementName = "ItemOptions")]
    public class ItemOptions
    {
        [XmlElement(ElementName = "ProductOptionGroup")]
        public ProductOptionGroup productOptionGroup { get; set; }
    }
    [XmlRoot(ElementName = "ProductOptionGroup")]
    public class ProductOptionGroup
    {
        [XmlElement(ElementName = "ProductOptions")]
        public ProductOptions productOptions { get; set; }
    }
    [XmlRoot(ElementName = "ProductOptions")]
    public class ProductOptions
    {
        [XmlElement(ElementName = "ProductOption")]
        public ProductOption productOption { get; set; }
    }
    [XmlRoot(ElementName = "ProductOption")]
    public class ProductOption
    {
        [XmlElement(ElementName = "ProductOptionPartNo")]
        public string ProductOptionPartNo { get; set; }
    }
    [XmlRoot(ElementName = "Item")]
    public class Item
    {
        [XmlElement(ElementName = "ItemID")]
        public int? ItemID { get; set; }
        [XmlElement(ElementName = "ItemStatusId")]
        public string ItemStatusId { get; set; }
        [XmlElement(ElementName = "ItemProduct")]
        public ItemProduct ItemProduct { get; set; }
        [XmlElement(ElementName = "ItemOptions")]
        public ItemOptions ItemOptions { get; set; }
        [XmlElement(ElementName = "ItemPrice")]
        public string ItemPrice { get; set; }
        [XmlElement(ElementName = "ItemQuantity")]
        public string ItemQuantity { get; set; }
        [XmlElement(ElementName = "ItemTotal")]
        public string ItemTotal { get; set; }
        [XmlElement(ElementName = "ItemTax")]
        public string ItemTax { get; set; }
        [XmlElement(ElementName = "ItemShipping")]
        public string ItemShipping { get; set; }
        [XmlElement(ElementName = "ItemCustomShipCode")]
        public string ItemCustomShipCode { get; set; }
        [XmlElement(ElementName = "ItemLevelSupplierName")]
        public string ItemLevelSupplierName { get; set; }
        [XmlElement(ElementName = "ItemShippingType")]
        public string ItemShippingType { get; set; }
        [XmlElement(ElementName = "OrderItemType")]
        public string OrderItemType { get; set; }
        [XmlElement(ElementName = "ItemGiftWrap")]
        public string ItemGiftWrap { get; set; }
        [XmlElement(ElementName = "ItemAPICaptured")]
        public string ItemAPICaptured { get; set; }
        [XmlElement(ElementName = "ItemDiscountDetailsTotal")]
        public string ItemDiscountDetailsTotal { get; set; }
        [XmlElement(ElementName = "ItemDiscountDetails")]
        public ItemDiscountDetails ItemDiscountDetails { get; set; }
        [XmlElement(ElementName = "ItemStatus")]
        public string ItemStatus { get; set; }
    }

    [XmlRoot(ElementName = "ItemDiscountDetails")]
    public class ItemDiscountDetails
    {
        [XmlElement(ElementName = "ItemDiscount")]
        public List<ItemDiscount> itemDiscount { get; set; }
    }

    [XmlRoot(ElementName = "ItemDiscount")]
    public class ItemDiscount
    {
        [XmlElement(ElementName = "ItemDiscName")]
        public string ItemDiscName { get; set; }
        [XmlElement(ElementName = "ItemDiscDesc")]
        public string ItemDiscDesc { get; set; }
        [XmlElement(ElementName = "ItemDiscAmount")]
        public string ItemDiscAmount { get; set; }
        [XmlElement(ElementName = "ItemDiscLevel")]
        public string ItemDiscLevel { get; set; }
        [XmlElement(ElementName = "ItemDiscNo")]
        public string ItemDiscNo { get; set; }
        [XmlElement(ElementName = "ItemDiscPromoNo")]
        public string ItemDiscPromoNo { get; set; }
        [XmlElement(ElementName = "ItemDiscPromoName")]
        public string ItemDiscPromoName { get; set; }
    }
}