using System.Runtime.Remoting;
using System.Web.Configuration;
using System;
using TorreControl.Services.Carriers.DHL;
using TorreControl.Models;
using System.Collections.Generic;
using TorreControl.Models.Carrier;
using TorreControl.Services;
using System.Linq;

namespace TorreControl.Services.Carriers {

    public static class DropOffType_DHLConstants
    {
        public static readonly string REGULAR_PICKUP = "REGULAR_PICKUP";
        public static readonly string REQUEST_COURIER = "REQUEST_COURIER";
    }

    public static class UnitOfMeasurement_DHLConstants
    {
        public static readonly string SI = "SI";
        public static readonly string SU = "SU";
    }

    public static class Content_DHLConstants
    {
        public static readonly string DOCUMENTS = "DOCUMENTS";
        public static readonly string NON_DOCUMENTS = "NON_DOCUMENTS";
    }

    public static class PaymentInfo_DHLConstants
    {
        public static readonly string DDU = "DDU";
    }

    public static class PackagesCount_DHLConstants
    {
        public static readonly string One = "1";
    }

    public static class RequestWaybillDocument_DHLConstants
    {
        public static readonly string Y = "Y";
    }

    public static class Description_DHLConstants
    {
        public static readonly string Multivitaminas = "Multivitaminas";
    }

    public static class InsuredValue_DHLConstants
    {
        public static readonly string Cero = "0";
    }
}