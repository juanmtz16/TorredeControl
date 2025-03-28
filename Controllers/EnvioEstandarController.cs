using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Protocols;
using System.Xml.Serialization;
using TorreControl.Models;
using TorreControl.OrderServiceWS;
using TorreControl.Services;
using Orders = TorreControl.Models.Orders;

namespace TorreControl.Controllers
{
    public class EnvioEstandarController : Controller
    {

        public ActionResult Dashboard()
        {
            return View();
        }

        public ActionResult Pendientes()
        {
            return View();
        }

        public ActionResult Tiempos()
        {
            return View();
        }

        public ActionResult Detalle()
        {
            return View();
        }

        public ActionResult Ordenes()
        {
            return View();
        }

        public ActionResult ConsultaPedidos()
        {
            return View();
        }
        public ActionResult ConsultaOrdenes()
        {
            return View();
        }

        public ActionResult ConsultaPedidosUrl(string pedido)
        {
            // Crea el ViewModel para almacenar el número de pedido
            VMDetalleOmni detalle = new VMDetalleOmni();
            detalle.Productos = new List<VMdetprod>();  // Inicializamos la lista de productos

            using (var db = new EOMNotifyEntities())
            //using (var dbProducto = new iRouteEntities())
            {
                EOMNotification_Header pedidodet = new EOMNotification_Header();
                //EOMNotification_Detail productos = new EOMNotification_Detail();


                pedidodet = db.EOMNotification_Header.Where(W => W.orden_number == pedido).FirstOrDefault();
                //productos = db.EOMNotification_Detail.Where(W => W.order_number == No_pedido).FirstOrDefault();

                if (pedidodet != null)
                {
                    detalle.No_pedido = pedido;
                    detalle.OrderStatus = pedidodet.OrderStatus;
                    detalle.Order_date = pedidodet.order_date;
                    detalle.Order_type = pedidodet.order_type;
                    detalle.Email = pedidodet.customer_email;
                    detalle.Nombres = pedidodet.customer_firstname;
                    detalle.Apellidos = pedidodet.customer_lastname;
                    detalle.Total = Convert.ToDecimal(pedidodet.order_total);

                    using (var dbProductos = new iRouteEntities())
                    {
                        // Obtener la lista de productos
                        var productos = db.EOMNotification_Detail
                            .Where(W => W.order_number == pedido)
                            .GroupBy(p => p.sku)  // Agrupar por SKU
                            .Select(g => g.OrderByDescending(p => p.fecha_creacion).FirstOrDefault()) // Tomar el más reciente por fecha_creacion
                            .ToList();

                        // Agregar cada producto a la lista
                        foreach (var producto in productos)
                        {
                            VMdetprod Productos = new VMdetprod();

                            Productos.SKU = producto.sku;
                            Productos.Descripcion = dbProductos.Producto.Where(w => w.sku == producto.sku).Select(s => s.description).FirstOrDefault();
                            Productos.Estatus = producto.item_status_description;
                            Productos.Cantidad = producto.quantity;
                            Productos.Precio = Convert.ToDecimal(producto.item_price);
                            Productos.TotalProducto = Convert.ToDecimal(producto.item_total);

                            detalle.Productos.Add(Productos);
                        }
                    }

                }
                else
                {
                    detalle.No_pedido = "Pedido no encontrado"; // Si no se encuentra, muestra un mensaje alternativo
                }
            }

            return View(detalle);
        }
        public ActionResult ConsultaPedidosDetalles(string url)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    Response.ContentType = response.ContentType;
                    using (Stream responseStream = response.GetResponseStream())
                    {
                        responseStream.CopyTo(Response.OutputStream);
                    }
                }
            }
            catch (Exception ex)
            {
                return Content("Error: " + ex.Message);
            }

            return new EmptyResult();
        }
       
        public JsonResult ValidarOrden(string no_pedido)
        {
            bool existe = false;
            try
            {
                GetConfiguration conf = new GetConfiguration();
                var client_name = conf.GetClientName_EOM();
                var guid_soap = conf.GetGUID_EOM();

                Orders result;
                OrderServiceSoapClient client = new OrderServiceSoapClient();

                if (client.InnerChannel.State != System.ServiceModel.CommunicationState.Faulted)
                {
                    var exist = client.GetOrderByOrderNumber(client_name, guid_soap, no_pedido, "");
                    string xml = exist.OuterXml;

                    var serializer = new XmlSerializer(typeof(Orders));

                    using (TextReader reader = new StringReader(xml))
                    {
                        result = (Orders)serializer.Deserialize(reader);
                    }

                }
                else
                {
                    // Fallo - intenta de nuevo 
                    OrderServiceSoapClient client1 = new OrderServiceSoapClient();
                    var exist = client.GetOrderByOrderNumber(client_name, guid_soap, no_pedido, "");
                    string xml = exist.OuterXml;

                    var serializer = new XmlSerializer(typeof(Orders));

                    using (TextReader reader = new StringReader(xml))
                    {
                        result = (Orders)serializer.Deserialize(reader);
                    }
                }

                if (result.order != null)
                {
                    existe = true;  // Orden válida
                }
                else
                {
                    existe = false; // Orden no válida
                }
                return Json(new { result = existe }, JsonRequestBehavior.AllowGet);
            }
            catch (SoapException se)
            {
                existe = false;
                return Json(new { result = existe }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                existe = false;
                return Json(new { result = existe }, JsonRequestBehavior.AllowGet);

            }

            // Validacion anterior
            //var dbdatalake = new EOMNotifyEntities();
            //var info1 = (dbdatalake.EOMNotification_Header.Where(w => w.orden_number == no_pedido).Select(s => s.orden_number).ToList());
            //Console.WriteLine("Contenido de info1: " + string.Join(", ", info1)); // Esto lo imprime en la consola del servidor
            //if (info1 != null)
            //{
            //    if (info1.Count() > 0)
            //    {
            //        return Json(new { result = true, info1 }, JsonRequestBehavior.AllowGet); // Orden válida
            //    }
            //    else
            //    {
            //        return Json(new { result = false, info1 }, JsonRequestBehavior.AllowGet); // Orden no válida
            //    }
            //}
            //else
            //{
            //    return Json(new { result = false, info1 }, JsonRequestBehavior.AllowGet);
            //}
            //// using (var db = new GNCiPickEntities()) {
            ////var info = db.getEOMSupplyHistory(no_pedido).ToList();
            //// }

        }

    }
}
