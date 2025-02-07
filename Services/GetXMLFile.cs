using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using TorreControl.Models;

namespace TorreControl.Services
{
    public class GetXMLFile
    {
        public string GenerateXML(Models.Orders orders)
        {

            List<int> numeros = new List<int>() { 1, 2, 3, 4, 5 };
            //POS pedido = new POS("1158", "80000", 123.50M);
            XDocument doc = new XDocument(new XElement("Orders",
                new XElement("Order",
                new XElement("OrderExternalOrderID", orders.order.OrderExternalOrderID),
                new XElement("OrderStatusId", orders.order.OrderStatusId),
                new XElement("OrderContact", orders.order.OrderContact),
                new XElement("FirstName", orders.order.FirstName),
                new XElement("LastName", orders.order.LastName),
                new XElement("OrderDate", orders.order.OrderDate),
                new XElement("OrderAmount", orders.order.OrderAmount),
                new XElement("OrderPaymentTypeId", orders.order.OrderPaymentTypeId),
                new XElement("OrderPaymentType", orders.order.OrderPaymentType),
                new XElement("OrderAmountShipping", orders.order.OrderAmountShipping),
                new XElement("OrderAmountTotal", orders.order.OrderAmountTotal),
                new XElement("OrderAmountTax", orders.order.OrderAmountTax),
                new XElement("ExternalAffId", orders.order.ExternalAffId),
                new XElement("OrderShippingAddress1", orders.order.OrderShippingAddress1),
                new XElement("OrderShippingAddress2", orders.order.OrderShippingAddress2),
                new XElement("OrderShippingCity", orders.order.OrderShippingCity),
                new XElement("OrderShippingStateProvince", orders.order.OrderShippingStateProvince),
                new XElement("OrderShippingZip", orders.order.OrderShippingZip),
                new XElement("OrderShippingPhone", orders.order.OrderShippingPhone),
                new XElement("OrderShippingCountry", orders.order.OrderShippingCountry),
                new XElement("OrderShippingCountryCode", orders.order.OrderShippingCountryCode),
                new XElement("OrderShippingCountryISOCode", orders.order.OrderShippingCountryISOCode),
                new XElement("OrderAmountShippingTax", orders.order.OrderAmountShippingTax),
                new XElement("OrderAmountCoupon", orders.order.OrderAmountCoupon),
                new XElement("OrderGiftWrapping", orders.order.OrderGiftWrapping),
                new XElement("OrderGiftWrappingCost", orders.order.OrderGiftWrappingCost),
                new XElement("OrderCustomer",
                    new XElement("CustomerName", orders.order.OrderCustomer.CustomerName),
                    new XElement("CustomerFirstName", orders.order.OrderCustomer.CustomerFirstName),
                    new XElement("CustomerLastName", orders.order.OrderCustomer.CustomerLastName),
                    new XElement("CustomerAddress1", orders.order.OrderCustomer.CustomerAddress1),
                    new XElement("CustomerAddress2", orders.order.OrderCustomer.CustomerAddress2),
                    new XElement("CustomerCity", orders.order.OrderCustomer.CustomerCity),
                    new XElement("CustomerStateProvince", orders.order.OrderCustomer.CustomerStateProvince),
                    new XElement("CustomerPostalCode", orders.order.OrderCustomer.CustomerPostalCode),
                    new XElement("CustomerCountry", orders.order.OrderCustomer.CustomerCountry),
                    new XElement("CustomerCountryCode", orders.order.OrderCustomer.CustomerCountryCode),
                    new XElement("CustomerEmail", orders.order.OrderCustomer.CustomerEmail),
                    new XElement("CustomerPhone", orders.order.OrderCustomer.CustomerPhone),
                    new XElement("CustomerExternalID", orders.order.OrderCustomer.CustomerExternalID)
                ),
                new XElement("OrderAuths",
                    new XElement("OrderAuth",
                        new XElement("DateAuthorized", orders.order.OrderAuths.orderAuth.DateAuthorized),
                        new XElement("AuthOrderNumber", orders.order.OrderAuths.orderAuth.AuthOrderNumber),
                        new XElement("CardAuthCode", orders.order.OrderAuths.orderAuth.CardAuthCode),
                        new XElement("AuthAmount", orders.order.OrderAuths.orderAuth.AuthAmount),
                        new XElement("AvailableAmount", orders.order.OrderAuths.orderAuth.AvailableAmount),
                        new XElement("OrderAuthID", orders.order.OrderAuths.orderAuth.OrderAuthID)
                )),
                new XElement("OrderItems",
                new XAttribute("lookupby", "PARTNOSHARED"),
                from n in orders.order.orderItems.item
                select new XElement("Item",
                new XElement("ItemStatusId", n.ItemStatusId),
                new XElement("ItemProduct",
                    new XElement("ProductPartNo", n.ItemProduct.ProductPartNo)
                ),
                new XElement("ItemOptions",
                    new XElement("ProductOptionGroup",
                        new XElement("ProductOptions",
                            new XElement("ProductOption",
                                new XElement("ProductOptionPartNo", n.ItemOptions.productOptionGroup.productOptions.productOption.ProductOptionPartNo)
                            )
                        )
                    )
                ),
                new XElement("ItemPrice", n.ItemPrice),
                new XElement("ItemQuantity", n.ItemQuantity),
                new XElement("ItemTotal", n.ItemTotal),
                new XElement("ItemTax", n.ItemTax),
                new XElement("ItemShipping", n.ItemShipping),
                new XElement("ItemCustomShipCode", n.ItemCustomShipCode),
                new XElement("ItemShippingType", n.ItemShippingType),
                new XElement("OrderItemType", n.OrderItemType),
                (n.ItemLevelSupplierName != null) ? new XElement("ItemLevelSupplierName", n.ItemLevelSupplierName) : null,
                new XElement("ItemGiftWrap", n.ItemGiftWrap),
                new XElement("ItemAPICaptured", n.ItemAPICaptured),
                new XElement("ItemDiscountDetailsTotal", n.ItemDiscountDetailsTotal),
                new XElement("ItemDiscountDetails",
                    from d in n.ItemDiscountDetails.itemDiscount
                    select new XElement("ItemDiscount",
                    new XElement("ItemDiscAmount", d.ItemDiscAmount),
                    new XElement("ItemDiscDesc", d.ItemDiscDesc),
                    new XElement("ItemDiscLevel", d.ItemDiscLevel),
                    new XElement("ItemDiscName", d.ItemDiscName),
                    new XElement("ItemDiscNo", d.ItemDiscNo),
                    d.ItemDiscPromoName != null ? new XElement("ItemDiscPromoName", d.ItemDiscPromoName) : null,
                    d.ItemDiscPromoNo != null ? new XElement("ItemDiscPromoNo", d.ItemDiscPromoNo) : null
                    //new XElement("ItemDiscPromoName", d.ItemDiscPromoName),
                    //new XElement("ItemDiscPromoNo", d.ItemDiscPromoNo)
                    ))
                    )
                    ),
                new XElement("CustomData1", orders.order.CustomData1),
                new XElement("CustomData2", orders.order.CustomData2),
                new XElement("CustomData3", orders.order.CustomData3),
                (orders.order.CustomData4 != null) ? new XElement("CustomData4", orders.order.CustomData4) : null,
                new XElement("orderShippingLatitude", orders.order.orderShippingLatitude),
                new XElement("orderShippingLongitude", orders.order.orderShippingLongitude),
                new XElement("OrderType", orders.order.OrderType)
                )
                ));
            return doc.ToString();
        }

        /*public string GenerateXMLRequestOrderByOrderNumber()
        {
            string myNamespace = "http://api.shopvisible.com/";

            var results = from result in yourXml.Descendants(XName.Get("MyResponse", myNamespace))
                          select result.Element("Result").value
        }*/
    }
}