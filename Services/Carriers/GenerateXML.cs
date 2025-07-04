
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Configuration;
using TorreControl.Models.Carrier;

namespace TorreControl.Services.Carriers
{
    public class GenerateXML
    {
        public static string GetXMLRate(DHLRateRequest _DHLRate)
        {
            string xml = string.Empty;

            xml += "<soapenv:Envelope xmlns:rat=\"http://scxgxtt.phx-dc.dhl.com/euExpressRateBook/RateMsgRequest\" xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\">";
            xml += "<soapenv:Header>";
            xml += "<wsse:Security soapenv:mustUnderstand=\"1\" xmlns:wsse=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd\" xmlns:wsu=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd\">";
            xml += $"<wsse:UsernameToken wsu:Id=\"{_DHLRate.UsernameToken}\">";
            xml += $"<wsse:Username>{_DHLRate.Username}</wsse:Username>";
            xml += $"<wsse:Password Type=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText\">{_DHLRate.Password}</wsse:Password>";
            xml += "</wsse:UsernameToken>";
            xml += "</wsse:Security>";
            xml += "</soapenv:Header>";
            xml += "<soapenv:Body>";
            xml += "<rat:RateRequest>";
            xml += "<RequestedShipment>";
            xml += $"<DropOffType>{_DHLRate.DropOffType}</DropOffType>";
            xml += "<Ship>";
            xml += "<Shipper>";
            xml += $"<City>{_DHLRate.Shipper.City}</City>";
            xml += $"<PostalCode>{_DHLRate.Shipper.PostalCode}</PostalCode>";
            xml += $"<CountryCode>{_DHLRate.Shipper.CountryCode}</CountryCode>";
            xml += "</Shipper>";
            xml += "<Recipient>";
            xml += $"<City>{_DHLRate.Recipient.City}</City>";
            xml += $"<PostalCode>{_DHLRate.Recipient.PostalCode}</PostalCode>";
            xml += $"<CountryCode>{_DHLRate.Recipient.CountryCode}</CountryCode>  ";
            xml += "</Recipient>";
            xml += "</Ship>";

            xml += "<Packages>";

            foreach (var RequestedPackages in _DHLRate.RequestedPackages)
            {
                xml += $"<RequestedPackages number=\"{RequestedPackages.Number}\">";

                xml += "<Weight>";
                xml += $"<Value>{RequestedPackages.Weight.value}</Value>";
                xml += "</Weight>";

                xml += "<Dimensions>";
                xml += $"<Length>{RequestedPackages.Dimensions.Length}</Length>";
                xml += $"<Width>{RequestedPackages.Dimensions.Width}</Width>";
                xml += $"<Height>{RequestedPackages.Dimensions.Height}</Height>";
                xml += "</Dimensions>";

                xml += "</RequestedPackages>";
            }

            xml += "</Packages>";

            xml += $"<ShipTimestamp>{_DHLRate.ShipTimestamp}</ShipTimestamp>";
            xml += $"<UnitOfMeasurement>{_DHLRate.UnitOfMeasurement}</UnitOfMeasurement>";
            //xml += $"<Content>{ _DHLRate.Content }</Content>";
            xml += $"<PaymentInfo>{_DHLRate.PaymentInfo}</PaymentInfo>";
            xml += $"<Account>{_DHLRate.Account}</Account>";
            xml += "</RequestedShipment>";
            xml += "</rat:RateRequest>";
            xml += "</soapenv:Body>";
            xml += "</soapenv:Envelope>";


            return xml;
        }

        public static string GetXMLShipping(DHLShipmentRequest _DHLShipment)
        {
            string xml = string.Empty;

            xml += "<soapenv:Envelope xmlns:ship=\"http://scxgxtt.phx-dc.dhl.com/euExpressRateBook/ShipmentMsgRequest\" xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\">";
            xml += "<soapenv:Header>";
            xml += "<wsse:Security soapenv:mustUnderstand=\"1\" xmlns:wsse=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd\" xmlns:wsu=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd\">";
            xml += $"<wsse:UsernameToken wsu:Id=\"{_DHLShipment.UsernameToken}\">";
            xml += $"<wsse:Username>{_DHLShipment.Username}</wsse:Username>";
            xml += $"<wsse:Password Type=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText\">{_DHLShipment.Password}</wsse:Password>";
            xml += "</wsse:UsernameToken>";
            xml += "</wsse:Security>";
            xml += "</soapenv:Header>";
            xml += "<soapenv:Body>";
            xml += "<ship:ShipmentRequest>";
            xml += "<RequestedShipment>";
            xml += "<ShipmentInfo>";
            xml += $"<DropOffType>{_DHLShipment.DropOffType}</DropOffType>";
            xml += $"<ServiceType>{_DHLShipment.ServiceType}</ServiceType>";
            xml += $"<Account>{_DHLShipment.Account}</Account>";
            xml += $"<Currency>{_DHLShipment.Currency}</Currency>";
            xml += $"<UnitOfMeasurement>{_DHLShipment.UnitOfMeasurement}</UnitOfMeasurement>";
            xml += $"<PackagesCount>{_DHLShipment.PackagesCount}</PackagesCount>";
            xml += "<LabelOptions>";
            xml += $"<RequestWaybillDocument>{_DHLShipment.RequestWaybillDocument}</RequestWaybillDocument>";
            xml += "<CustomerLogo>";
            xml += $"<LogoImage>{WebConfigurationManager.AppSettings["DHL_LogoImage"].ToString()}</LogoImage>";
            xml += $"<LogoImageFormat>{WebConfigurationManager.AppSettings["DHL_LogoImageFormat"].ToString()}</LogoImageFormat>";
            xml += "</CustomerLogo>";
            xml += "</LabelOptions>";
            xml += "</ShipmentInfo>";
            xml += $"<ShipTimestamp>{_DHLShipment.ShipTimestamp}</ShipTimestamp>";
            xml += $"<PaymentInfo>{_DHLShipment.PaymentInfo}</PaymentInfo>";
            xml += "<InternationalDetail>";
            xml += "<Commodities>";
            xml += $"<NumberOfPieces>{_DHLShipment.NumberOfPieces}</NumberOfPieces>";
            xml += $"<Description>{_DHLShipment.Description}</Description>";
            xml += "</Commodities>";
            xml += "</InternationalDetail>";
            xml += "<Ship>";
            xml += "<Shipper>";
            xml += "<Contact>";
            xml += $"<PersonName>{_DHLShipment.Shipper.Contact.PersonName}</PersonName>";
            xml += $"<CompanyName>{_DHLShipment.Shipper.Contact.CompanyName}</CompanyName>";
            xml += $"<PhoneNumber>{_DHLShipment.Shipper.Contact.PhoneNumber}</PhoneNumber>";
            xml += $"<EmailAddress>{_DHLShipment.Shipper.Contact.EmailAddress}</EmailAddress>";
            xml += "</Contact>";
            xml += "<Address>";
            xml += $"<StreetLines>{_DHLShipment.Shipper.Address.StreetLines}</StreetLines>";
            xml += $"<City>{_DHLShipment.Shipper.Address.City}</City>";
            xml += $"<PostalCode>{_DHLShipment.Shipper.Address.PostalCode}</PostalCode>";
            xml += $"<CountryCode>{_DHLShipment.Shipper.Address.CountryCode}</CountryCode>";
            xml += "</Address>";
            xml += "</Shipper>";
            xml += "<Recipient>";
            xml += "<Contact>";
            xml += $"<PersonName>{_DHLShipment.Recipient.Contact.PersonName}</PersonName>";
            xml += $"<CompanyName>{_DHLShipment.Recipient.Contact.CompanyName}</CompanyName>";
            xml += $"<PhoneNumber>{_DHLShipment.Recipient.Contact.PhoneNumber}</PhoneNumber>";
            xml += $"<EmailAddress>{_DHLShipment.Recipient.Contact.EmailAddress}</EmailAddress>";
            xml += "</Contact>";
            xml += "<Address>";

            string StreetLines = _DHLShipment.Recipient.Address.StreetLines;
            string StreetLines2 = _DHLShipment.Recipient.Address.StreetLines2;
            string StreetLines3 = _DHLShipment.Recipient.Address.StreetLines3;

            StreetLines = StreetLines.Length > 45 ? _DHLShipment.Recipient.Address.StreetLines.Substring(0, 45) : _DHLShipment.Recipient.Address.StreetLines;
            StreetLines2 = StreetLines2.Length > 45 ? _DHLShipment.Recipient.Address.StreetLines2.Substring(0, 45) : _DHLShipment.Recipient.Address.StreetLines2;
            StreetLines3 = StreetLines3.Length > 45 ? _DHLShipment.Recipient.Address.StreetLines3.Substring(0, 45) : _DHLShipment.Recipient.Address.StreetLines3;

            xml += $"<StreetLines>{StreetLines}</StreetLines>";    //45 DHL
            xml += $"<StreetLines2>{StreetLines2}</StreetLines2>"; //45 DHL
            xml += $"<StreetLines3>{StreetLines3}</StreetLines3>"; //45 DHL

            xml += $"<City>{_DHLShipment.Recipient.Address.City}</City>";
            xml += $"<PostalCode>{_DHLShipment.Recipient.Address.PostalCode}</PostalCode>";
            xml += $"<CountryCode>{_DHLShipment.Recipient.Address.CountryCode}</CountryCode>";
            xml += "</Address>";
            xml += "</Recipient>";
            xml += "</Ship>";


            xml += "<Packages>";

            foreach (var RequestedPackages in _DHLShipment.RequestedPackages)
            {
                xml += $"<RequestedPackages number=\"{RequestedPackages.Number}\">";

                xml += $"<InsuredValue>{RequestedPackages.InsuredValue}</InsuredValue>";
                xml += $"<Weight>{RequestedPackages.Weight}</Weight>";

                xml += "<Dimensions>";
                xml += $"<Length>{RequestedPackages.Dimensions.Length}</Length>";
                xml += $"<Width>{RequestedPackages.Dimensions.Width}</Width>";
                xml += $"<Height>{RequestedPackages.Dimensions.Height}</Height>";
                xml += "</Dimensions>";
                xml += $"<CustomerReferences>{RequestedPackages.CustomerReferences}</CustomerReferences>";

                xml += "</RequestedPackages>";
            }

            xml += "</Packages>";

            xml += "</RequestedShipment>";
            xml += "</ship:ShipmentRequest>";
            xml += "</soapenv:Body>";
            xml += "</soapenv:Envelope>";

            return xml;
        }

    }
}