using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Serialization;

namespace TorreControl.Models.Carrier
{
    /// <remarks/>
    //[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://scxgxtt.phx-dc.dhl.com/euExpressRateBook/ShipmentMsgResponse")]
    //[System.Xml.Serialization.XmlRootAttribute(Namespace = "http://scxgxtt.phx-dc.dhl.com/euExpressRateBook/ShipmentMsgResponse", IsNullable = false)]
    [XmlRoot("ShipmentResponse", Namespace = "http://scxgxtt.phx-dc.dhl.com/euExpressRateBook/ShipmentMsgResponse")]
    public partial class DHLShipmentResponse
    {

        private Notification notificationField;

        private PackagesResult packagesResultField;

        private LabelImage labelImageField;

        private long shipmentIdentificationNumberField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
        public Notification Notification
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
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
        public PackagesResult PackagesResult
        {
            get
            {
                return this.packagesResultField;
            }
            set
            {
                this.packagesResultField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
        public LabelImage LabelImage
        {
            get
            {
                return this.labelImageField;
            }
            set
            {
                this.labelImageField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "")]
        public long ShipmentIdentificationNumber
        {
            get
            {
                return this.shipmentIdentificationNumberField;
            }
            set
            {
                this.shipmentIdentificationNumberField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class Notification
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
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class PackagesResult
    {

        private PackagesResultPackageResult packageResultField;

        /// <remarks/>
        public PackagesResultPackageResult PackageResult
        {
            get
            {
                return this.packageResultField;
            }
            set
            {
                this.packageResultField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class PackagesResultPackageResult
    {

        private string trackingNumberField;

        private byte numberField;

        /// <remarks/>
        public string TrackingNumber
        {
            get
            {
                return this.trackingNumberField;
            }
            set
            {
                this.trackingNumberField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public byte number
        {
            get
            {
                return this.numberField;
            }
            set
            {
                this.numberField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class LabelImage
    {

        private string labelImageFormatField;

        private string graphicImageField;

        /// <remarks/>
        public string LabelImageFormat
        {
            get
            {
                return this.labelImageFormatField;
            }
            set
            {
                this.labelImageFormatField = value;
            }
        }

        /// <remarks/>
        public string GraphicImage
        {
            get
            {
                return this.graphicImageField;
            }
            set
            {
                this.graphicImageField = value;
            }
        }
    }


}