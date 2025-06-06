
using System.Xml.Serialization;

namespace TorreControl.Models.Carrier
{
    /// <remarks/>
    //[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://scxgxtt.phx-dc.dhl.com/euExpressRateBook/RateMsgResponse")]
    //[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://scxgxtt.phx-dc.dhl.com/euExpressRateBook/RateMsgResponse", IsNullable = false)]
    [XmlRoot("RateResponse", Namespace = "http://scxgxtt.phx-dc.dhl.com/euExpressRateBook/RateMsgResponse")]
    public partial class DHLRateResponse
    {

        private Provider providerField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
        public Provider Provider
        {
            get
            {
                return this.providerField;
            }
            set
            {
                this.providerField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class Provider
    {

        private ProviderNotification notificationField;

        private ProviderService[] serviceField;

        private string codeField;

        /// <remarks/>
        public ProviderNotification Notification
        {
            get
            {
                return this.notificationField;
            }
            set
            {
                this.notificationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Service")]
        public ProviderService[] Service
        {
            get
            {
                return this.serviceField;
            }
            set
            {
                this.serviceField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string code
        {
            get
            {
                return this.codeField;
            }
            set
            {
                this.codeField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ProviderNotification
    {

        private object messageField;

        private byte codeField;

        /// <remarks/>
        public object Message
        {
            get
            {
                return this.messageField;
            }
            set
            {
                this.messageField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public byte code
        {
            get
            {
                return this.codeField;
            }
            set
            {
                this.codeField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ProviderService
    {

        private ProviderServiceTotalNet totalNetField;

        private ProviderServiceCharges chargesField;

        private System.DateTime deliveryTimeField;

        private System.DateTime cutoffTimeField;

        private string nextBusinessDayIndField;

        private string typeField;

        /// <remarks/>
        public ProviderServiceTotalNet TotalNet
        {
            get
            {
                return this.totalNetField;
            }
            set
            {
                this.totalNetField = value;
            }
        }

        /// <remarks/>
        public ProviderServiceCharges Charges
        {
            get
            {
                return this.chargesField;
            }
            set
            {
                this.chargesField = value;
            }
        }

        /// <remarks/>
        public System.DateTime DeliveryTime
        {
            get
            {
                return this.deliveryTimeField;
            }
            set
            {
                this.deliveryTimeField = value;
            }
        }

        /// <remarks/>
        public System.DateTime CutoffTime
        {
            get
            {
                return this.cutoffTimeField;
            }
            set
            {
                this.cutoffTimeField = value;
            }
        }

        /// <remarks/>
        public string NextBusinessDayInd
        {
            get
            {
                return this.nextBusinessDayIndField;
            }
            set
            {
                this.nextBusinessDayIndField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ProviderServiceTotalNet
    {

        private string currencyField;

        private decimal amountField;

        /// <remarks/>
        public string Currency
        {
            get
            {
                return this.currencyField;
            }
            set
            {
                this.currencyField = value;
            }
        }

        /// <remarks/>
        public decimal Amount
        {
            get
            {
                return this.amountField;
            }
            set
            {
                this.amountField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ProviderServiceCharges
    {

        private string currencyField;

        private ProviderServiceChargesCharge[] chargeField;

        /// <remarks/>
        public string Currency
        {
            get
            {
                return this.currencyField;
            }
            set
            {
                this.currencyField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Charge")]
        public ProviderServiceChargesCharge[] Charge
        {
            get
            {
                return this.chargeField;
            }
            set
            {
                this.chargeField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ProviderServiceChargesCharge
    {

        private string chargeCodeField;

        private string chargeTypeField;

        private decimal chargeAmountField;

        /// <remarks/>
        public string ChargeCode
        {
            get
            {
                return this.chargeCodeField;
            }
            set
            {
                this.chargeCodeField = value;
            }
        }

        /// <remarks/>
        public string ChargeType
        {
            get
            {
                return this.chargeTypeField;
            }
            set
            {
                this.chargeTypeField = value;
            }
        }

        /// <remarks/>
        public decimal ChargeAmount
        {
            get
            {
                return this.chargeAmountField;
            }
            set
            {
                this.chargeAmountField = value;
            }
        }
    }


}