using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI.WebControls;
using TorreControl.Models;
using System.Web.Services.Description;
using TorreControl.Controllers;
using Renci.SshNet;
using System.IO;
using System.Runtime;
using TorreControl.Properties;
using Serilog;

namespace TorreControl.Services
{
    public class BOrders
    {
        public void CrearOrdenRappi(string no_pedido)
        {
            string message = string.Empty;
            var db = new iRouteEntities();
            PedidoHeader pedido = new PedidoHeader();
            GetConfiguration conf = new GetConfiguration();

            pedido = db.PedidoHeader.Where(w => w.no_pedido == no_pedido).FirstOrDefault();

            Serializer S = new Serializer();
            Pedido p = new Pedido();

            //Orders orden = S.SerializeXMLtoObject(pedido.file_xml);
            //p.SavePedido(orden, pedido.file_xml);

            var orden_model = GetOrderShipment(pedido);
            // VALIDAR HORARIO
            TimeSpan currentTime = DateTime.Now.TimeOfDay;
            //DateTime currentDate = DateTime.Now.Date;
            TimeSpan horario_entrada = Convert.ToDateTime(conf.GetOpeningHour()).TimeOfDay;
            TimeSpan horario_salida = Convert.ToDateTime(conf.GetClosingHour()).TimeOfDay;

            if (currentTime >= horario_entrada && currentTime <= horario_salida)
            {
                RappiCargoLM rc = new RappiCargoLM();
                var order_create = rc.OrderCreate(orden_model);
            }
            else
            {
                message = String.Format("No Válido - Pedido  \"{0}\"  Fuera de horario rappi establecido ", no_pedido);
                Loggs.File_errors(message, 2);
            }
        }

        public bool CancelarOrdenRappi(string no_pedido)
        {
            bool result = false;

            try
            {
                var db = new iRouteEntities();
                var order = db.PedidoHeader.Where(x => x.no_pedido == no_pedido).FirstOrDefault();

                string message = string.Empty;

                if (order != null)
                {
                    try
                    {
                        var orden_model = GetOrderShipment(order);

                        RappiCargoLM rc = new RappiCargoLM();
                        result = rc.OrderCancel(orden_model);
                        order.status_id = 9;
                        db.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        message = String.Format("La información del pedido  \"{0}\" no se encuentra disponible: \"{1}\" ", order.no_pedido, ex.Message.ToString() + ' ' + ex.InnerException.ToString());
                        Loggs.File_errors(message, 1);
                    }

                    // end foreach ordenes
                }
                else
                {

                    message = "La información de pedidos no se encuentra disponible";
                    Loggs.File_errors(message, 1);
                }
                return result;
            }
            catch (Exception ex)
            {
                string mensaje;
                mensaje = String.Format(" \"{0}\"  genero una excepción: \"{1}\"", nameof(CancelarOrdenRappi).ToString(), ex.Message + " " + ex.InnerException.Message);
                Loggs.File_errors(mensaje, 6);

            }
            return result;
        }

        public static OrderShip GetOrderShipment(PedidoHeader data_order)
        {
            try
            {
                string message = "";
                List<ProductModel> products = new List<ProductModel>();
                ExternalDestination recipient = new ExternalDestination();
                using (var db = new iRouteEntities())
                {
                    products = (from pdetail in db.PedidoDetail
                                join prod in db.Set<Producto>()
                                on pdetail.sku equals prod.sku
                                where pdetail.no_pedido == data_order.no_pedido
                                select new ProductModel
                                {
                                    SKU = pdetail.sku,
                                    Descripcion = prod.description,
                                    Depth = prod.depth,
                                    Height = prod.height,
                                    Weight = prod.weight,
                                    Width = prod.weight,
                                    QttyOrdered = (int)pdetail.cantidad,
                                    Precio = pdetail.precio
                                }
                                ).ToList();

                    recipient = db.ExternalDestination.Where(w => w.no_pedido == data_order.no_pedido).FirstOrDefault();

                }

                if (data_order == null)
                {
                    message = "La información del Pedido no se encuentra disponible.";
                    return null;
                }

                if (recipient == null)
                {
                    message = "La información de envío del Pedido no se encuentra disponible.";
                    return null;
                }

                OrderShip order = new OrderShip()
                {
                    pedido = JsonConvert.DeserializeObject<PedidoHeaderViewModel>(JsonConvert.SerializeObject(data_order)),
                    externalDestination = recipient,
                    products = products,
                    precio_total = products.Sum(s => s.Precio)

                };

                return order;
            }
            catch (Exception ex)
            {
                string mensaje;
                mensaje = String.Format(" \"{0}\"  genero una excepción: \"{1}\"", nameof(BOrders).ToString(), ex.Message + " " + ex.InnerException.Message);
                Loggs.File_errors(mensaje, 6);

                return null;
            }
        }

        public int GuardarXML_OUT_Shipping(string nuevo_no_pedido, string xml, string filename)
        {
            EnvioEstandarService _envioEstandarService = new EnvioEstandarService();
            string pathLocal = @"C://GNCMexico/EOM OUT Shipping/";
            int minutosSession = 10;

            DateTime date = new DateTime();
            DateTime date1 = date.AddMinutes(minutosSession);
            TimeSpan timeout = date1 - date;
            SftpClient client = new SftpClient(Settings.Default.host, 22, Settings.Default.usuario, Settings.Default.pass);
            client.Connect();

            DateTime dinicio = DateTime.Now;
            if (!Directory.Exists(pathLocal))
            {
                Directory.CreateDirectory(pathLocal);
            }
            if (client.IsConnected)
            {
                try
                {
                    // Connect
                    DateTime dfinal = DateTime.Now;
                    int timpo = (dfinal - dinicio).Minutes;

                    List<string> pedidos = new List<string>();
                    var remotePath = client.WorkingDirectory;

                    StreamWriter fileLocal = File.CreateText(pathLocal + filename);
                    fileLocal.Write(xml);
                    fileLocal.Close();

                    StreamWriter file = client.CreateText(remotePath + "/iRoute/OUT/" + filename);

                    file.Write(xml);
                    file.Close();

                    Log.Information("Recuperar | Se genero orden {0} y se envia archivo al SFTP {remotePath + \"/iRoute/OUT/\" + filename}", nuevo_no_pedido, remotePath,filename);
                    List<string> pathFiles = Directory.GetFiles(pathLocal).ToList();
                    foreach (string path in pathFiles)
                    {
                        if (File.GetLastWriteTime(path) < DateTime.Today.AddDays(-60))
                        {
                            File.Delete(path);
                        }
                    }

                    Boolean responseValidate = _envioEstandarService.EsOrdenValida(nuevo_no_pedido);
                    if (responseValidate)
                    {
                        return 1;
                    }
                    else
                    {
                        return 0;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("Recuperar | Excepción en orden {0}: {1}, {2}", nuevo_no_pedido, String.Concat(ex.Message," ",ex.InnerException), System.Diagnostics.Process.GetCurrentProcess().ProcessName);
                  
                    return 0;
                }
                finally
                {
                    client.Dispose();
                }
            }
            else
            {
                Log.Error("Recuperar | Error de conexion al SFTP en la orden {0}", nuevo_no_pedido);
               // Loggs.File_errors("Error de conexion", 17);
                return 0;
            }
        }
    }
}