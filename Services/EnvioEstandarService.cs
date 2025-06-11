using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Xml.Serialization;
using TorreControl.OrderServiceWS;
using OrderServ = TorreControl.Services;

namespace TorreControl.Services
{
    public class EnvioEstandarService
    {
        public EnvioEstandarService()
        { 
        }

        public bool EsOrdenValida(string no_pedido)
        {
            bool existe = false;

            try
            {
                using (var db = new iRouteEntities())
                {
                    var pedidodet = db.PedidoHeader_Alterno
                        .FirstOrDefault(w => w.no_pedido == no_pedido && w.status_id == 9);

                    if (pedidodet != null)
                        return true;
                }

                var conf = new OrderServ.GetConfiguration();
                var client_name = conf.GetClientName_EOM();
                var guid_soap = conf.GetGUID_EOM();

                var client = new OrderServiceSoapClient();

                if (client.InnerChannel.State == System.ServiceModel.CommunicationState.Faulted)
                    client = new OrderServiceSoapClient(); // reintenta

                var exist = client.GetOrderByOrderNumber(client_name, guid_soap, no_pedido, "");
                var xml = exist.OuterXml;

                var serializer = new XmlSerializer(typeof(OrderServ.Orders));
                using (TextReader reader = new StringReader(xml))
                {
                    var result = (OrderServ.Orders)serializer.Deserialize(reader);
                    if (result.order != null)
                        existe = true;
                }
            }
            catch
            {
                existe = false;
            }

            return existe;
        }
    }
}