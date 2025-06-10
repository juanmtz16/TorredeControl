using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Web.Configuration;
using System.Xml.Linq;
using System.Xml.Serialization;
using System.Linq;
using System.Collections.Generic;
using System.IO;



namespace TorreControl.Services.Carriers.DHL {
    public class SoapClient
    {
        private readonly HttpClient _client;
        private readonly string _serviceUrl;
        private readonly string _Namespace_RateResponse;
        private readonly string _Namespace_ShipResponse;
        private readonly string _Namespace_TrackResponse;
        private readonly string _Namespace_Soap;

        private SoapError Error { get; set; }

        public SoapClient(string serviceUrl)
        {
            _client = new HttpClient(new NativeMessageHandler());
            _serviceUrl = serviceUrl;

            _Namespace_RateResponse = "http://scxgxtt.phx-dc.dhl.com/euExpressRateBook/RateMsgResponse";
            _Namespace_ShipResponse = "http://scxgxtt.phx-dc.dhl.com/euExpressRateBook/ShipmentMsgResponse";
            _Namespace_TrackResponse = "http://scxgxtt.phx-dc.dhl.com/glDHLExpressTrack/providers/services/trackShipment";

            _Namespace_Soap = "http://schemas.xmlsoap.org/soap/envelope/";
        }

        private SoapError GetError(string xml, string namespaces)
        {
            XDocument xmlDoc = XDocument.Parse(xml);
            XNamespace xmlns = namespaces;

            var fault = xmlDoc.Descendants("Notification").FirstOrDefault();
            if (fault != null)
            {
                var dd = new SoapError
                {
                    Code = fault.FirstAttribute.Value,
                    Message = fault.Value
                };

                return dd;
            }

            xmlns = _Namespace_Soap;
            fault = xmlDoc.Descendants(xmlns + "Fault").FirstOrDefault();
            if (fault != null)
            {
                var dd = new SoapError
                {
                    Code = fault.FirstAttribute.Value,
                    Message = fault.Value
                };

                return dd;
            }

            return null;
        }

        public async Task<T> RatePostAsync<T>(string XmlRequest)
        {
            try
            {
                var response = _client.PostAsync(_serviceUrl, new StringContent(XmlRequest, Encoding.UTF8, "text/xml")).GetAwaiter().GetResult();
                string xmlResult = await response.Content.ReadAsStringAsync();

                Error = GetError(xmlResult, _Namespace_RateResponse);

                if (Error.Code != "0")
                {
                    T error = default(T);
                    return error;
                }

                var value = XDocument.Parse(xmlResult);

                XNamespace soap = _Namespace_Soap;
                XNamespace rate = _Namespace_RateResponse;

                var responseXml = value.Element(soap + "Envelope").Element(soap + "Body")
                                      .Element(rate + "RateResponse");

                T deserializedObject;

                using (var reader = responseXml.CreateReader())
                {
                    var ser = new XmlSerializer(typeof(T));
                    deserializedObject = (T)ser.Deserialize(reader);
                }

                return deserializedObject;
            }
            catch (Exception ex)
            {
                string Error = ex.Message;

                this.Error = new SoapError()
                {
                    Code = "Exception",
                    Detail = ex.Message
                };

                return default(T);
            }
        }

        public async Task<T> ShipmentPostAsync<T>(string XmlRequest)
        {
            try
            {
                var response = _client.PostAsync(_serviceUrl, new StringContent(XmlRequest, Encoding.UTF8, "text/xml")).GetAwaiter().GetResult();
                string xmlResult = await response.Content.ReadAsStringAsync();

                Error = GetError(xmlResult, _Namespace_ShipResponse);

                if (Error.Code != "0")
                {
                    T error = default(T);
                    return error;
                }

                var value = XDocument.Parse(xmlResult);

                XNamespace soap = _Namespace_Soap;
                XNamespace ship = _Namespace_ShipResponse;

                var responseXml = value.Element(soap + "Envelope").Element(soap + "Body")
                                      .Element(ship + "ShipmentResponse");

                /* Prueba Desearlizar*/
                var deserializedObject1 = new XmlSerializer(typeof(T));
                var ff = (T)deserializedObject1.Deserialize(responseXml.CreateReader());

                //T deserializedObject;

                //using (var reader = responseXml.CreateReader())
                //{
                //    var ser = new XmlSerializer(typeof(T));
                //    deserializedObject = (T)ser.Deserialize(reader);
                //}

                return ff;
            }
            catch (Exception ex)
            {
                string Error = ex.Message;

                this.Error = new SoapError()
                {
                    Code = "Exception",
                    Detail = ex.Message
                };

                return default(T);
            }
        }

        public async Task<T> TrackingPostAsync<T>(string XmlRequest)
        {
            try
            {
                var response = _client.PostAsync(_serviceUrl, new StringContent(XmlRequest, Encoding.UTF8, "text/xml")).GetAwaiter().GetResult();
                string xmlResult = await response.Content.ReadAsStringAsync();

                Error = GetError(xmlResult, _Namespace_TrackResponse);

                if (Error != null)
                {
                    if (Error.Code != "0")
                    {
                        T error = default(T);
                        return error;
                    }
                }

                var value = XDocument.Parse(xmlResult);

                XNamespace soap = _Namespace_Soap;
                XNamespace ship = _Namespace_TrackResponse;

                var responseXml = value.Element(soap + "Envelope").Element(soap + "Body")
                                      .Element(ship + "trackShipmentRequestResponse");

                /* Prueba Desearlizar*/
                var deserializedObject1 = new XmlSerializer(typeof(T));
                var ff = (T)deserializedObject1.Deserialize(responseXml.CreateReader());

                //T deserializedObject;

                //using (var reader = responseXml.CreateReader())
                //{
                //    var ser = new XmlSerializer(typeof(T));
                //    deserializedObject = (T)ser.Deserialize(reader);
                //}

                return ff;
            }
            catch (Exception ex)
            {
                string Error = ex.Message;

                this.Error = new SoapError()
                {
                    Code = "Exception",
                    Detail = ex.Message
                };

                return default(T);
            }
        }

        public SoapError GetLastError()
        {
            return Error;
        }
    }
}