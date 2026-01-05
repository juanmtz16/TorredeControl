using Serilog;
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
                // Primero verificar en la base de datos local
                using (var db = new iRouteEntities())
                {
                    var pedidodet = db.PedidoHeader_Alterno
                        .FirstOrDefault(w => w.no_pedido == no_pedido && w.status_id == 9);
                    if (pedidodet != null)
                        return true;
                }

                // Si no se encuentra localmente, consultar el servicio web con reintentos
                existe = ConsultarServicioConReintentos(no_pedido);
            }
            catch
            {
                existe = false;
            }
            return existe;
        }

        private bool ConsultarServicioConReintentos(string no_pedido)
        {
            const int maxIntentos = 3;
            const int tiempoEsperaMs = 3000; // 3 segundos

            for (int intento = 1; intento <= maxIntentos; intento++)
            {
                try
                {
                    var conf = new OrderServ.GetConfiguration();
                    var client_name = conf.GetClientName_EOM();
                    var guid_soap = conf.GetGUID_EOM();
                    var client = new OrderServiceSoapClient();

                    // Verificar el estado del canal y recrear si es necesario
                    if (client.InnerChannel.State == System.ServiceModel.CommunicationState.Faulted)
                        client = new OrderServiceSoapClient();

                    var exist = client.GetOrderByOrderNumber(client_name, guid_soap, no_pedido, "");
                    var xml = exist.OuterXml;

                    // Verificar si la respuesta indica "No Orders meet criteria"
                    if (ContieneErrorNoOrders(xml))
                    {
                        if (intento < maxIntentos)
                        {
                            System.Threading.Thread.Sleep(tiempoEsperaMs);
                            continue; // Reintentar
                        }
                        else
                        {
                            return false; // Se agotaron los intentos
                        }
                    }

                    // Si llegamos aquí, la respuesta es válida, procesar normalmente
                    var serializer = new XmlSerializer(typeof(OrderServ.Orders));
                    using (TextReader reader = new StringReader(xml))
                    {
                        var result = (OrderServ.Orders)serializer.Deserialize(reader);
                        if (result.order != null)
                            return true;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("Excepcion | Consulta orden {0} en EOM: {1}", no_pedido, String.Concat(ex.Message," ",ex.InnerException));
                    // Si es el último intento, lanzar la excepción
                    if (intento == maxIntentos)
                        throw;

                    // Esperar antes del siguiente intento
                    System.Threading.Thread.Sleep(tiempoEsperaMs);
                }
            }

            return false;
        }

        private bool ContieneErrorNoOrders(string xml)
        {
            // Verificar si el XML contiene el error específico
            return xml.Contains("No Orders meet criteria") &&
                   xml.Contains("ResponseHasErrors>true");
        }

    }
}