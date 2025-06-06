using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models.Carrier
{
    public class DHLShipmentRequest
    {
        public string UsernameToken { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Account { get; set; }

        public string DropOffType { get; set; }
        public string ServiceType { get; set; }
        public string Currency { get; set; }
        public string UnitOfMeasurement { get; set; }
        public string PackagesCount { get; set; }
        public string RequestWaybillDocument { get; set; }
        public string ShipTimestamp { get; set; }
        public string PaymentInfo { get; set; }

        public string NumberOfPieces { get; set; }
        public string Description { get; set; }
        public ShipmentShipper Shipper { get; set; }
        public ShipmentRecipient Recipient { get; set; }
        public List<ShipmentRequestedPackages> RequestedPackages { get; set; }
    }

    public class ShipmentShipper
    {
        public ShipmentContact Contact { get; set; }
        public ShipmentAddress Address { get; set; }
    }

    public class ShipmentRecipient
    {
        public ShipmentContact Contact { get; set; }
        public ShipmentAddress Address { get; set; }
    }

    public class ShipmentRequestedPackages
    {
        public string Number { get; set; }
        public string InsuredValue { get; set; }
        public string Weight { get; set; }
        public ShipmentDimensions Dimensions { get; set; }
        public string CustomerReferences { get; set; }
    }

    public class ShipmentContact
    {
        public string PersonName { get; set; }
        public string CompanyName { get; set; }
        public string PhoneNumber { get; set; }
        public string EmailAddress { get; set; }
    }

    public class ShipmentAddress
    {
        public string StreetLines { get; set; }
        public string StreetLines2 { get; set; }
        public string StreetLines3 { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string CountryCode { get; set; }
    }

    public class ShipmentDimensions
    {
        public string Length { get; set; }
        public string Width { get; set; }
        public string Height { get; set; }
    }

}