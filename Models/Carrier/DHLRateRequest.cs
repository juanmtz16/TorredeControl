using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models.Carrier
{
    public class DHLRateRequest
    {
        public string UsernameToken { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Account { get; set; }
        public string DropOffType { get; set; }
        public RateShipper Shipper { get; set; }
        public RateRecipient Recipient { get; set; }
        public string ShipTimestamp { get; set; }
        public string UnitOfMeasurement { get; set; }
        public string Content { get; set; }
        public string PaymentInfo { get; set; }
        public List<RateRequestedPackages> RequestedPackages { get; set; }
    }

    public class RateShipper
    {
        //public string StreetLines { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string CountryCode { get; set; }
    }

    public class RateRecipient
    {
        //public string StreetLines { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string CountryCode { get; set; }
    }

    public class RateRequestedPackages
    {
        public string Number { get; set; }
        public RateWeight Weight { get; set; }
        public RateDimensions Dimensions { get; set; }
    }

    public class RateWeight
    {
        public string value { get; set; }
    }

    public class RateDimensions
    {
        public string Length { get; set; }
        public string Width { get; set; }
        public string Height { get; set; }
    }

}