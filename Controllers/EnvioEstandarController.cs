using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Drawing;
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
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace TorreControl.Controllers
{
    public class EnvioEstandarController : Controller
    {
        private readonly string fuseApiHost = "https://services.axera.com:9000/"; // Cambia por el valor adecuado
        private readonly string basicUser = "srvgncops"; // Usuario
        private readonly string basicPassword = "j16pLfqk23pk"; // Contraseña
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

        public async Task<ActionResult> ConsultaPedidosUrl(string pedido)
        {

            // Crea el ViewModel para almacenar el número de pedido
            VMDetalleOmni detalle = new VMDetalleOmni();
            detalle.Productos = new List<VMdetprod>();  // Inicializamos la lista de productos

            using (var db = new EOMNotifyEntities())
            //using (var dbProducto = new iRouteEntities())
            {
                EOMNotification_Header pedidodet = new EOMNotification_Header();
                //EOMNotification_Detail productos = new EOMNotification_Detail();

                pedidodet = db.EOMNotification_Header
                            .Where(W => W.orden_number == pedido)  // Filtramos por el número de pedido
                            .OrderByDescending(w => w.fecha_creacion)  // Ordenamos por fecha_creacion de forma descendente (más reciente)
                            .FirstOrDefault();  // Tomamos el primer registro (el más reciente)
                //productos = db.EOMNotification_Detail.Where(W => W.order_number == No_pedido).FirstOrDefault();

                if (pedidodet != null)
                {
                    detalle.Email = pedidodet.customer_email;

                    // Configurar HttpClient
                    using (var client = new HttpClient())
                    {
                        // Crear la URL con los parámetros dinámicos
                        var url = $"{fuseApiHost}/cxf/clickandcollect/orders/api/v1/order?orderNumber={pedido}&email={pedidodet.customer_email}";

                        // Añadir los encabezados de autenticación básica
                        var byteArray = System.Text.Encoding.ASCII.GetBytes($"{basicUser}:{basicPassword}");
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

                        // Hacer la solicitud GET
                        var response = await client.GetAsync(url);

                        if (response.IsSuccessStatusCode)
                        {
                            // Leer y deserializar la respuesta JSON
                            var jsonResponse = await response.Content.ReadAsStringAsync();
                            var orderData = JsonConvert.DeserializeObject<VMapi>(jsonResponse);

                            // Pasar los datos a la vista
                            return View(orderData);
                        }
                        else
                        {
                            // Manejar el error si la respuesta no es exitosa
                            ViewBag.Error = "Error al obtener los datos de la API.";
                            return View();
                        }
                    }
                    

                    //using (var dbProductos = new iRouteEntities())
                    //{
                    //    detalle.ExternalDestination = dbProductos.ExternalDestination
                    //                                    .Where(w => w.no_pedido == pedido)
                    //                                    .FirstOrDefault();

                    //    if (detalle.ExternalDestination == null)
                    //    {
                    //        // Si es null, asigna un objeto vacío o inicializa las propiedades con valores vacíos
                    //        detalle.ExternalDestination = new ExternalDestination
                    //        {
                    //            address1 = "",
                    //            address2 = "",
                    //            ciudad = "",
                    //            estado = "",
                    //            codigo_postal = "",
                    //            telefono = ""
                    //        };
                    //    }

                    //    // Obtener la lista de productos
                    //    var productos = db.EOMNotification_Detail
                    //        .Where(W => W.order_number == pedido)
                    //        .GroupBy(p => p.sku)  // Agrupar por SKU
                    //        .Select(g => g.OrderByDescending(p => p.fecha_creacion).FirstOrDefault()) // Tomar el más reciente por fecha_creacion
                    //        .ToList();

                    //    // Agregar cada producto a la lista
                    //    foreach (var producto in productos)
                    //    {
                    //        VMdetprod Productos = new VMdetprod();

                    //        Productos.SKU = producto.sku;
                    //        Productos.Descripcion = dbProductos.Producto.Where(w => w.sku == producto.sku).Select(s => s.description).FirstOrDefault();
                    //        Productos.Estatus = producto.item_status_description;
                    //        Productos.Cantidad = producto.quantity;
                    //        Productos.Precio = Convert.ToDecimal(producto.item_price);
                    //        Productos.TotalProducto = Convert.ToDecimal(producto.item_total);

                    //        detalle.Productos.Add(Productos);
                    //    }

                    //    List<EOMNotification_Header> segorden = db.EOMNotification_Header
                    //    .Where(w => w.orden_number == pedido)
                    //    .OrderBy(s => s.fecha_creacion) // Ordenamos por la fecha, del más antiguo al más reciente
                    //    .ToList();

                    //    // Eliminar los estados duplicados y seleccionar solo el más reciente para cada tipo de estado
                    //    List<EstadoPedido> estatusList = segorden
                    //        .GroupBy(s => s.OrderStatus) // Agrupamos por OrderStatus
                    //        .Select(g => new EstadoPedido
                    //        {
                    //            Estado = g.Key,  // Tomamos el OrderStatus
                    //            Fecha = g.Min(s => s.fecha_creacion ?? DateTime.Now)  // Seleccionamos la fecha más antigua de la agrupación
                    //        })
                    //        .OrderBy(e => e.Fecha)  // Ordenamos por fecha, del más antiguo al más reciente
                    //        .ToList();

                    //    // Asignamos la lista de estatus al ViewModel
                    //    detalle.EstatusList = estatusList;


                    //}

                }
                else
                {
                    detalle.No_pedido = "Pedido no encontrado"; // Si no se encuentra, muestra un mensaje alternativo
                    return View();
                }
            }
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
