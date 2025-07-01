using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Globalization;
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
using OrderServ = TorreControl.Services;
using Orders = TorreControl.Models.Orders;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using DocumentFormat.OpenXml.Drawing;
using Newtonsoft.Json;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Web.Helpers;
using DocumentFormat.OpenXml.Math;
using TorreControl.Services;
using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;
using System.Net.NetworkInformation;
using DocumentFormat.OpenXml.Drawing.Charts;
using DataTable = System.Data.DataTable;
using System.Data.Entity;
using TorreControl.Services.Carriers;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json.Linq;
using Renci.SshNet.Common;

namespace TorreControl.Controllers
{
    public class EnvioEstandarController : Controller
    {
        public SqlConnection conn = null;

        private readonly string fuseApiHost = "https://services.axera.com:9000/";
        private readonly string basicUser = "srvgncops"; // Usuario
        private readonly string basicPassword = "j16pLfqk23pk"; // Contraseña
        private readonly CRMEntities _contextCRM;
        private readonly iPickEntities _contextiPick;
        private readonly EnvioEstandarService _envioEstandarService;
        public EnvioEstandarController(CRMEntities cRMEntities, iPickEntities ipickEntities, EnvioEstandarService envioEstandarService)
        {
            _contextCRM = cRMEntities;
            _contextiPick = ipickEntities;
            _envioEstandarService = envioEstandarService;
        }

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

        private static readonly HttpClient _httpClient = new HttpClient();

        public async Task<ActionResult> ConsultaPedidosUrl(string pedido)
        {
            VMapi orderData = new VMapi();
            var detalle = new VMDetalleOmni
            {
                Productos = new List<VMdetprod>()
            };

            // Validar si la orden se encuentra en proceso de Dia Siguiente (estatus = 9 "En conversion")
            using (var db = new iRouteEntities())
            {

                try
                {
                    var pedidodet = await db.PedidoHeader_Alterno
                        .Where(w => w.no_pedido == pedido && w.status_id == 9)
                        .FirstOrDefaultAsync();

                    if (pedidodet != null)
                    {
                        var serializer = new XmlSerializer(typeof(Orders));
                        Orders result = new Orders();

                        double order_amount, order_ship, order_tax, order_total;

                        using (TextReader reader = new StringReader(pedidodet.file_xml))
                        {
                            result = (Orders)serializer.Deserialize(reader);
                        }

                        if (result.order.OrderExternalOrderID != null)
                        {
                            orderData.OrderDetails = new OrderDetails();
                            orderData.OrderDetails.OrderExternalOrderID = result.order.OrderExternalOrderID.ToString();
                            DateTime orderDate = DateTime.Parse(result.order.OrderDate);
                            orderData.OrderDetails.OrderDate = orderDate;
                            orderData.OrderDetails.OrderType = result.order.OrderType;
                            orderData.OrderDetails.OrderSalesPerson = result.order.ExternalAffId == "1198" ? "Compra En Linea" : "Compra En Tienda";
                            orderData.OrderDetails.OrderStatus = result.order.OrderStatusId == "4" ? "Ordered" : string.Empty;

                            orderData.OrderShipping = new OrderShipping();
                            orderData.OrderShipping.OrderContact = result.order.OrderContact;
                            orderData.OrderShipping.OrderShippingAddress1 = result.order.OrderShippingAddress1;
                            orderData.OrderShipping.OrderShippingAddress2 = result.order.OrderShippingAddress2;
                            orderData.OrderShipping.OrderShippingCity = result.order.OrderShippingCity;
                            orderData.OrderShipping.OrderShippingStateProvince = result.order.OrderShippingStateProvince;
                            orderData.OrderShipping.OrderShippingZip = result.order.OrderShippingZip.ToString();
                            orderData.OrderShipping.OrderShippingPhone = result.order.OrderShippingPhone;

                            orderData.OrderCustomer = new OrderCustomer2();
                            orderData.OrderCustomer.CustomerFirstName = result.order.OrderCustomer.CustomerFirstName;
                            orderData.OrderCustomer.CustomerLastName = result.order.OrderCustomer.CustomerLastName;
                            orderData.OrderCustomer.CustomerEmail = result.order.OrderCustomer.CustomerEmail;

                            orderData.OrderSupplierEvents = new List<OrderSupplierEvent>
                            {
                                new OrderSupplierEvent()
                                {
                                    EventDesc1 = "Orden Creada",
                                    EventDate = result.order.OrderDate
                                },
                                new OrderSupplierEvent()
                                {
                                    EventDesc1 = "En espera de Dia Siguiente - Express",
                                    EventDate = result.order.OrderDate
                                }
                            };

                            orderData.OrderItems = new List<OrderItem>();
                            decimal item_total, item_price;
                            foreach (var prod in result.order.orderItems.item)
                            {
                                var item_total_try = Decimal.TryParse(prod.ItemTotal, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out item_total);
                                var item_price_try = Decimal.TryParse(prod.ItemPrice, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out item_price);

                                orderData.OrderItems.Add(new OrderItem()
                                {
                                    ProductPartNo = prod.ItemProduct.ProductPartNo.ToString(),
                                    ProductCode = prod.ItemProduct.ProductPartNo.ToString(),
                                    ItemStatus = prod.ItemStatusId == "4" ? "Ordered" : string.Empty,
                                    ItemQuantity = Int32.Parse(prod.ItemQuantity),
                                    ItemPrice = item_price,
                                    ItemTotal = item_total
                                });
                            }

                            orderData.OrderTotals = new OrderTotals();
                            var order_amount_try = Double.TryParse(result.order.OrderAmount, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out order_amount);
                            var order_tax_try = Double.TryParse(result.order.OrderAmountTax, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out order_tax);
                            var order_amount_ship_try = Double.TryParse(result.order.OrderAmountShipping, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out order_ship);
                            var order_total_try = Double.TryParse(result.order.OrderAmountTotal, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out order_total);

                            orderData.OrderTotals.OrderAmountSubTotal = (decimal)(order_amount + order_tax);
                            orderData.OrderTotals.OrderAmountTax = (decimal)(order_tax);
                            orderData.OrderTotals.OrderAmountShipping = (decimal)(order_ship);
                            orderData.OrderTotals.OrderDiscountDetailsTotal = result.order.orderItems.item.Sum(S =>
                            {
                                decimal discount;
                                Decimal.TryParse(S.ItemDiscountDetailsTotal, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out discount);
                                return discount;
                            });
                            orderData.OrderTotals.OrderAmountTotal = (decimal)(order_total);

                        }

                        if (orderData != null)
                        {
                            return View(orderData);
                        }


                    }

                    //var orderData = from pha in db.PedidoHeader_Alterno
                    //            join ext in db.ExternalDestination_Alterno on pha.no_pedido equals ext.no_pedido
                    //            where pha.no_pedido == pedido && pha.status_id == 9
                    //            select new VMapi
                    //            {
                    //                OrderDetails = new OrderDetails
                    //                {
                    //                    OrderExternalOrderID = pedido,
                    //                    OrderDate = (DateTime)ext.fecha_creacion,
                    //                    OrderType = "Entrega Dia Siguiente",
                    //                    OrderSalesPerson = "Compra En Linea",
                    //                    OrderStatus = "Ordered"
                    //                },
                    //                OrderShipping = new OrderShipping
                    //                {
                    //                    OrderContact = ext.nombre,
                    //                    OrderShippingAddress1 = ext.address1,
                    //                    OrderShippingAddress2 = ext.address2,
                    //                    OrderShippingCity = ext.ciudad,
                    //                    OrderShippingStateProvince = ext.estado,
                    //                    OrderShippingZip = ext.codigo_postal,
                    //                    OrderShippingPhone = ext.telefono
                    //                },
                    //                OrderCustomer = new OrderCustomer2
                    //                {
                    //                    CustomerFirstName = ext.nombre,
                    //                    CustomerLastName = ext.apellido
                    //                },
                    //                OrderSupplierEvents = new List<OrderSupplierEvent> {

                    //                new OrderSupplierEvent{
                    //                    EventDesc1="Orden Creada",
                    //                    EventDate = (DateTime)ext.fecha_creacion
                    //                },
                    //                new OrderSupplierEvent{
                    //                    EventDesc1="En Espera Dia Siguiente",
                    //                    EventDate = (DateTime)ext.fecha_creacion
                    //                }
                    //            }
                    //            };


                }
                catch (Exception)
                {
                    return View(orderData);
                    //throw;
                }

            }

            using (var db = new EOMNotifyEntities())
            {
                var pedidodet = await db.EOMNotification_Header
                                        .Where(w => w.orden_number == pedido)
                                        .FirstOrDefaultAsync();

                if (pedidodet == null)
                {
                    detalle.No_pedido = "Pedido no encontrado";
                    return View();
                }

                detalle.Email = pedidodet.customer_email;

                var url = $"{fuseApiHost}/cxf/clickandcollect/orders/api/v1/order?orderNumber={pedido}&email={pedidodet.customer_email}";

                if (!_httpClient.DefaultRequestHeaders.Contains("Authorization"))
                {
                    var byteArray = Encoding.ASCII.GetBytes($"{basicUser}:{basicPassword}");
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                }

                try
                {
                    var response = await _httpClient.GetAsync(url);

                    if (!response.IsSuccessStatusCode)
                    {
                        ViewBag.Error = "Error al obtener los datos de la API.";
                        return View();
                    }

                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    orderData = JsonConvert.DeserializeObject<VMapi>(jsonResponse);

                    return View(orderData);
                }
                catch (Exception ex)
                {
                    ViewBag.Error = $"Excepción al consumir la API: {ex.Message}";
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
            var existe = _envioEstandarService.EsOrdenValida(no_pedido);
            return Json(new { result = existe }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public async Task<JsonResult> ConsultarOrdenGNC(string pedido)
        {
            var client = new HttpClient();
            var token = "1cqdpw6sgnd51tkmeucgngf1da0ogj8j";

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var response = await client.GetAsync($"https://gnc.com.mx/rest/default/V2/orders/{pedido}");
                if (!response.IsSuccessStatusCode)
                {
                    return Json(new { encontrado = false }, JsonRequestBehavior.AllowGet);
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                var jsonData = JObject.Parse(jsonResponse);
                var model = JsonConvert.DeserializeObject<VMOrderMagento>(jsonResponse);

                var status = jsonData["status"]?.ToString()?.ToLowerInvariant();

                if (string.IsNullOrWhiteSpace(status))
                {
                    return Json(new { encontrado = false }, JsonRequestBehavior.AllowGet);
                }

                return Json(new
                {
                    encontrado = true,
                    status = status,
                    datos = model
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(new { encontrado = false }, JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<ActionResult> ConsultaPedidosMag(string pedido)
        {
            var client = new HttpClient();
            var token = "1cqdpw6sgnd51tkmeucgngf1da0ogj8j";
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"https://gnc.com.mx/rest/default/V2/orders/{pedido}");

            if (!response.IsSuccessStatusCode)
            {
                return View("ErrorConsulta"); // o una vista con mensaje de error
            }

            var jsonResponse = await response.Content.ReadAsStringAsync();
            var model = JsonConvert.DeserializeObject<VMOrderMagento>(jsonResponse);

            return View(model);
        }
        public ActionResult ConsultaOrdenes()
        {
            if (HttpContext.Session["Usuario_ID"] == null)
            {
                Session.Clear();
                Session.Abandon();
                Response.Redirect(Url.Action("LogIn", "Home"));
            }

            // Configurar fechas por defecto
            DateTime fechaFin = DateTime.Today;
            DateTime fechaIni = fechaFin;

            // Configurar el dropdown de estatus
            using (var db = new iPickEntities())
            {
                var vlEstatus = new List<SelectListItem>();
                vlEstatus.Add(new SelectListItem { Value = "all", Text = "Todos" });
                var lista_estatus = db.EstatusGNC.ToList();
                foreach (var item in lista_estatus)
                {
                    vlEstatus.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.estatus_gnc });
                }
                ViewData["Estatus"] = vlEstatus;
            }

            ViewBag.FechaIni = fechaIni.ToString("yyyy-MM-dd");
            ViewBag.FechaFin = fechaFin.ToString("yyyy-MM-dd");
            ViewBag.op = 0;

            // Retornar vista vacía - los datos se cargarán via AJAX
            return View(new List<ViewModelOrdenes>());
        }

        public ActionResult ConsultaOrdenesRefresh(string orden, DateTime prmFechaIni, DateTime prmFechaFin, string sel_estatus, string sel_metodo)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
            {
                Session.Clear();   // Elimina todos los valores de la sesión
                Session.Abandon(); // Finaliza la sesión actual

                Response.Redirect(Url.Action("LogIn", "Home"));
            }

            DateTime fechaIni = new DateTime();
            DateTime fechaFin = new DateTime();
            if (prmFechaIni != null && prmFechaFin != null)
            {
                fechaFin = Convert.ToDateTime(prmFechaFin).Date.AddDays(1);
                fechaIni = Convert.ToDateTime(prmFechaIni).Date;
            }
            else
            {
                fechaFin = DateTime.Today.AddDays(1);
                fechaIni = fechaFin.AddDays(-1);
            }
            orden = String.IsNullOrEmpty(orden) ? null : orden;
            sel_metodo = String.IsNullOrEmpty(sel_metodo) ? "all" : sel_metodo;
            int? sel_estatus_int = sel_estatus == "all" ? (int?)null : Int32.Parse(sel_estatus);


            using (var db = new iPickEntities())
            {
                var vlEstatus = new List<SelectListItem>();
                vlEstatus.Add(new SelectListItem { Value = "all", Text = "Todos" });
                var lista_estatus = db.EstatusGNC.ToList();
                foreach (var item in lista_estatus)
                {
                    vlEstatus.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.estatus_gnc });
                }

            }

            List<PedidoHeader> pedidos = new List<PedidoHeader>();
            List<ViewModelOrdenes> headers = new List<ViewModelOrdenes>();

            try
            {
                if (sel_metodo == "all" || sel_metodo == "shipping")
                {
                    //consulta pedidos Estandar-Shipping
                    using (var db = new iPickEntities())
                    {
                        //var vlEstatus = db.EstatusGNC.Select
                        //    (x => new SelectListItem { Value = x.Id.ToString(), Text = x.estatus_gnc }).ToList();
                        //ViewData["Estatus"] = vlEstatus;


                        var lista_pedidos_ipick = db.SpOrdersDetail_Estandar(fechaIni.ToString("s"), fechaFin.ToString("s"), orden, sel_estatus_int.ToString()).ToList();

                        if (lista_pedidos_ipick != null)
                        {
                            foreach (var item in lista_pedidos_ipick)
                            {
                                var pedido = new ViewModelOrdenes();
                                pedido.requestId = item.RequestId;
                                pedido.orden = item.orden.ToString();
                                pedido.fecha_orden = String.IsNullOrEmpty(item.fecha_orden.ToString()) ? null : (DateTime?)item.fecha_orden;
                                pedido.metodo_compra = item.metodo_entrega.ToString();
                                pedido.ciudad_compra = item.ciudad_compra.ToString();
                                pedido.cliente_nombre = item.cliente_nombre.ToString();
                                pedido.cliente_correo = item.cliente_correo.ToString();
                                pedido.cliente_telefono = item.cliente_telefono.ToString();
                                pedido.cliente_direccion = item.cliente_direccion.ToString();
                                pedido.piezas = (int?)item.piezas;
                                pedido.fecha_recolectada = String.IsNullOrEmpty(item.fecha_recolectada.ToString()) ? null : (DateTime?)item.fecha_recolectada;
                                pedido.metodo_entrega = item.metodo_entrega.ToString();
                                pedido.numero_guia = item.numero_guia is null ? string.Empty : item.numero_guia.ToString();
                                pedido.fecha_entrega = String.IsNullOrEmpty(item.fecha_entrega.ToString()) ? null : (DateTime?)item.fecha_entrega;
                                //estatus_carrier = item.estatus_gnc.ToString(),
                                pedido.estatus = item.estatus_gnc.ToString();
                                pedido.total_orden = (decimal?)Convert.ToDecimal(String.Format("{0:0.00}", item.total_orden));
                                pedido.tienda_origen = item.tienda_origen.ToString();
                                pedido.tienda_surtido = item.tienda_surtido.ToString();
                                // RequestId--> 18
                                pedido.paqueteria = String.IsNullOrEmpty(item.paqueteria) ? string.Empty : item.paqueteria.ToString();
                                pedido.metodo_pago = (string)item.metodo_pago;
                                ////t1_orden = dr.GetValue(21).ToString(),
                                pedido.tiempo_preparacion = (float)(Convert.ToDouble(String.Format("{0:0.00}",
                                        (String.IsNullOrEmpty(item.TO2_surtido.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO2_surtido.ToString()))
                                        + (String.IsNullOrEmpty(item.TO3_generacion_guia.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO3_generacion_guia.ToString()))
                                        )));
                                pedido.tiempo_recoleccion = (float)(Convert.ToDouble(String.Format("{0:0.00}",
                                    String.IsNullOrEmpty(item.T4_Tiempo_de_recoleccion.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T4_Tiempo_de_recoleccion.ToString()))));
                                pedido.tiempo_transito = (float)(Convert.ToDouble(String.Format("{0:0.00}", String.IsNullOrEmpty(item.T5_Tiempo_de_tránsito.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T5_Tiempo_de_tránsito.ToString()))));
                                pedido.sla_promesa = item.entregados_a_tiempo_gnc.ToString();
                                //orden_perfecta = dr.GetValue(28).ToString(),
                                pedido.tiempo_total = (float)(Convert.ToDouble(String.Format("{0:0.00}", String.IsNullOrEmpty(item.Tiempo_Real.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.Tiempo_Real.ToString()))));
                                pedido.id_tienda_surtido = item.id_tienda_surtido;
                                headers.Add(pedido);
                            }
                        }

                    }
                }

                if (sel_metodo == "all" || sel_metodo == "express")
                {
                    //consulta pedidos Express
                    using (var db = new iRouteEntities())
                    {
                        var lista_pedidos_iroute = db.spOrdersDetail_Express(fechaIni.ToString("s"), fechaFin.ToString("s"), orden, sel_estatus_int).ToList();

                        if (lista_pedidos_iroute != null)
                        {
                            foreach (var item in lista_pedidos_iroute)
                            {
                                var pedido = new ViewModelOrdenes();

                                pedido.orden = item.orden.ToString();
                                pedido.fecha_orden = String.IsNullOrEmpty(item.fecha_orden.ToString()) ? null : (DateTime?)item.fecha_orden;
                                pedido.metodo_compra = item.metodo_entrega.ToString();
                                pedido.ciudad_compra = item.ciudad_compra.ToString();
                                pedido.cliente_nombre = item.cliente_nombre.ToString();
                                pedido.cliente_correo = item.cliente_correo.ToString();
                                pedido.cliente_telefono = item.cliente_telefono.ToString();
                                pedido.cliente_direccion = item.cliente_direccion.ToString();
                                pedido.piezas = (int?)item.piezas;
                                pedido.fecha_recolectada = String.IsNullOrEmpty(item.fecha_recolectada.ToString()) ? null : (DateTime?)item.fecha_recolectada;
                                pedido.metodo_entrega = item.metodo_entrega.ToString();
                                pedido.numero_guia = item.numero_guia is null ? string.Empty : item.numero_guia.ToString();
                                pedido.fecha_entrega = String.IsNullOrEmpty(item.fecha_entrega.ToString()) ? null : (DateTime?)item.fecha_entrega;
                                //estatus_carrier = item.estatus_gnc.ToString(),
                                pedido.estatus = item.estatus_gnc.ToString();
                                pedido.total_orden = (decimal?)item.total_orden;
                                pedido.tienda_origen = item.tienda_origen.ToString();
                                pedido.tienda_surtido = item.tienda_surtido.ToString();
                                // RequestId--> 18
                                pedido.paqueteria = String.IsNullOrEmpty(item.paqueteria) ? string.Empty : item.paqueteria.ToString();
                                pedido.metodo_pago = (string)item.metodo_pago;
                                ////t1_orden = dr.GetValue(21).ToString(),
                                pedido.tiempo_preparacion = (float)((String.IsNullOrEmpty(item.TO2_Tiempo_de_procesamiento_surtido.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO2_Tiempo_de_procesamiento_surtido.ToString()))
                                + (String.IsNullOrEmpty(item.TO3_Tiempo_de_generacion_de_guia.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO3_Tiempo_de_generacion_de_guia.ToString())));
                                pedido.tiempo_recoleccion = (float)(String.IsNullOrEmpty(item.T4_Tiempo_de_recoleccion.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T4_Tiempo_de_recoleccion.ToString()));
                                pedido.tiempo_transito = (float)(String.IsNullOrEmpty(item.T5_Tiempo_de_tránsito.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T5_Tiempo_de_tránsito.ToString()));
                                pedido.sla_promesa = item.entregados_a_tiempo_gnc.ToString();
                                //orden_perfecta = dr.GetValue(28).ToString(),
                                pedido.tiempo_total = (float)(String.IsNullOrEmpty(item.Tiempo_Real.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.Tiempo_Real.ToString()));
                                pedido.id_tienda_surtido = item.id_tienda_surtido.ToString();
                                headers.Add(pedido);
                            }
                        }
                    }
                }

                if (sel_metodo == "all" || sel_metodo == "pickup")
                {

                    // Relacionar estatus 
                    var estatus_selecionados = sel_estatus.Split(',');
                    var temp = new List<string>();
                    var estatus = string.Empty;

                    foreach (var a in estatus_selecionados)
                    {
                        if (a.Contains("1"))
                        {
                            temp.Add("4");
                        }
                        else if (a.Contains("2"))
                        {
                            temp.Add("15");
                        }
                        else if (a.Contains("5"))
                        {
                            temp.Add("17");
                        }
                        else if (a.Contains("6"))
                        {
                            temp.Add("29");
                        }
                        else if (a.Contains("all"))
                        {
                            temp.Add("all");
                        }
                    }


                    //consulta pedidos Pickup
                    using (var db = new EOMNotifyEntities())
                    {
                        using (var dbiRoute = new iRouteEntities())
                        {
                            List<EOMNotification_HeaderPickUp> lista_pedidos_pickup = new List<EOMNotification_HeaderPickUp>();
                            List<ViewModelOrdenes> lista_pickup = new List<ViewModelOrdenes>();

                            if (orden != null)
                            {
                                //lista_pedidos_pickup = db.EOMNotification_HeaderPickUp.Where(w => (w.OrderDate >= fechaIni && w.OrderDate <= fechaFin) && w.MetodoEntrega == "pickup" && w.OrderNumber == orden).ToList();

                                lista_pickup = (from t1 in db.EOMNotification_HeaderPickUp.Where(w => (w.OrderDate >= fechaIni && w.OrderDate <= fechaFin) && w.MetodoEntrega == "pickup" && w.OrderNumber == orden)
                                                from t2 in db.EOMNotification_Detail.Where(o => t1.OrderNumber == o.order_number).OrderByDescending(o => o.fecha_creacion).Take(1).DefaultIfEmpty()
                                                select new ViewModelOrdenes
                                                {
                                                    orden = t1.OrderNumber,
                                                    fecha_orden = t1.OrderDate,
                                                    metodo_compra = t1.MetodoCompra,
                                                    ciudad_compra = t1.Ciudad,
                                                    tienda_origen = t1.Tienda,
                                                    tienda_surtido = t2.supplier_name,
                                                    id_tienda_surtido = t2.supplier_name,
                                                    cliente_nombre = t1.NombreCliente + " " + t1.ApellidoCliente,
                                                    cliente_direccion = null,
                                                    cliente_telefono = t1.TelefonoCliente,
                                                    cliente_correo = t1.CorreoCliente,
                                                    metodo_pago = t1.MetodoPago,
                                                    metodo_entrega = t1.MetodoEntrega,
                                                    piezas = t1.TotalPiezas,
                                                    estatus_id = t2.item_status_id,
                                                    estatus = (
                                                    t2.item_status_id == "4" ? "Pendiente" :
                                                    t2.item_status_id == "15" ? "Surtida" :
                                                    t2.item_status_id == "17" ? "Entregada" :
                                                    t2.item_status_id == "29" ? "Cancelada" : t2.item_status_description
                                                    ),
                                                    total_orden = t1.TotalOrden
                                                }).ToList();

                                if (temp.Contains("all") == false)
                                {
                                    lista_pickup = lista_pickup.Where(w => temp.Contains(w.estatus_id)).ToList();
                                }
                            }
                            else
                            {
                                //lista_pedidos_pickup = db.EOMNotification_HeaderPickUp.Where(w => (w.OrderDate >= fechaIni && w.OrderDate <= fechaFin) && w.MetodoEntrega == "pickup").ToList();
                                lista_pickup = (from t1 in db.EOMNotification_HeaderPickUp.Where(w => (w.OrderDate >= fechaIni && w.OrderDate <= fechaFin) && w.MetodoEntrega == "pickup")
                                                from t2 in db.EOMNotification_Detail.Where(o => t1.OrderNumber == o.order_number).OrderByDescending(o => o.fecha_creacion).Take(1).DefaultIfEmpty()
                                                select new ViewModelOrdenes
                                                {
                                                    orden = t1.OrderNumber,
                                                    fecha_orden = t1.OrderDate,
                                                    metodo_compra = t1.MetodoCompra,
                                                    ciudad_compra = t1.Ciudad,
                                                    tienda_origen = t1.Tienda,
                                                    tienda_surtido = t2.supplier_name,
                                                    id_tienda_surtido = t2.supplier_name,
                                                    cliente_nombre = t1.NombreCliente + " " + t1.ApellidoCliente,
                                                    cliente_direccion = null,
                                                    cliente_telefono = t1.TelefonoCliente,
                                                    cliente_correo = t1.CorreoCliente,
                                                    metodo_pago = t1.MetodoPago,
                                                    metodo_entrega = t1.MetodoEntrega,
                                                    piezas = t1.TotalPiezas,
                                                    estatus_id = t2.item_status_id,
                                                    estatus = (
                                                    t2.item_status_id == "4" ? "Pendiente" :
                                                    t2.item_status_id == "15" ? "Surtida" :
                                                    t2.item_status_id == "17" ? "Entregada" :
                                                    t2.item_status_id == "29" ? "Cancelada" : t2.item_status_description
                                                    ),
                                                    total_orden = t1.TotalOrden
                                                }).ToList();

                                if (temp.Contains("all") == false)
                                {
                                    lista_pickup = lista_pickup.Where(w => temp.Contains(w.estatus_id)).ToList();
                                }

                            }

                            //var lista_ids_remover = new  List<int>();
                            //var lista_pedidos_pickup_filtrada = List<EOMNotification_HeaderPickUp>();
                            //foreach (var item in lista_pedidos_pickup) {
                            //    var ob_estatus = db.EOMNotification_Detail.OrderByDescending(o => o.fecha_creacion).Where(w => w.order_number == item.OrderNumber).FirstOrDefault();

                            //    if (temp.Contains("all") == true)
                            //    {
                            //        if (ob_estatus != null)
                            //        {
                            //            if (ob_estatus.item_status_id == "4")
                            //            {
                            //                estatus = "Pendiente";
                            //            }
                            //            else if (ob_estatus.item_status_id == "15")
                            //            {
                            //                estatus = "Surtida";
                            //            }
                            //            else if (ob_estatus.item_status_id == "17")
                            //            {
                            //                estatus = "Entregada";
                            //            }
                            //            else if (ob_estatus.item_status_id == "29")
                            //            {
                            //                estatus = "Cancelada";
                            //            }
                            //            else
                            //            {
                            //                estatus = ob_estatus.item_status_description;
                            //            }
                            //        }
                            //        else {
                            //            estatus = "Pendiente";
                            //        }  
                            //    }
                            //    else {
                            //        if (ob_estatus == null)
                            //        {
                            //            estatus = "Pendiente";
                            //            if (temp.Contains("4") == false)
                            //            {
                            //                lista_ids_remover.Add(item.Id);
                            //            }
                            //            else {
                            //                item.Estatus = estatus;
                            //            }
                            //        }
                            //        else { 
                            //            if (temp.Contains(ob_estatus.item_status_id) == true)
                            //            {

                            //                if (ob_estatus.item_status_id == "4")
                            //                {
                            //                    estatus = "Pendiente";
                            //                }
                            //                else if (ob_estatus.item_status_id == "15")
                            //                {
                            //                    estatus = "Surtida";
                            //                }
                            //                else if (ob_estatus.item_status_id == "17")
                            //                {
                            //                    estatus = "Entregada";
                            //                }
                            //                else if (ob_estatus.item_status_id == "29")
                            //                {
                            //                    estatus = "Cancelada";
                            //                }
                            //                else
                            //                {
                            //                    estatus = ob_estatus.item_status_description;
                            //                }
                            //                //item.Estatus = estatus;
                            //            }
                            //            else {
                            //                // lista_pedidos_pickup.Remove(item);
                            //                lista_ids_remover.Add(item.Id);
                            //            }
                            //        }

                            //    }
                            //    item.Estatus = estatus;
                            //}
                            //lista_pedidos_pickup.RemoveAll(x => lista_ids_remover.Contains(x.Id));


                            if (lista_pickup != null)
                            {
                                headers.AddRange(lista_pickup);
                                //foreach (var item in lista_pedidos_pickup)
                                //{
                                //    var pedido = new ViewModelOrdenes();

                                //    //identificar estatus 
                                //    //var lista_estatus = db.EOMNotification_Detail.Where(w => w.order_number == item.OrderNumber).ToList();
                                //    //var ob_estatus = lista_estatus.OrderByDescending(o => o.fecha_creacion).FirstOrDefault();
                                //    //var estatus = string.Empty;

                                //    //if (ob_estatus != null)
                                //    //{
                                //    //    if (ob_estatus.item_status_id == "4")
                                //    //    {
                                //    //        estatus = "Pendiente";
                                //    //    }
                                //    //    else if (ob_estatus.item_status_id == "15")
                                //    //    {
                                //    //        estatus = "Surtida";
                                //    //    }
                                //    //    else if (ob_estatus.item_status_id == "17")
                                //    //    {
                                //    //        estatus = "Entregada";
                                //    //    }
                                //    //    else if (ob_estatus.item_status_id == "29")
                                //    //    {
                                //    //        estatus = "Cancelada";
                                //    //    }
                                //    //    else
                                //    //    {
                                //    //        estatus = ob_estatus.item_status_description;
                                //    //    }
                                //    //}

                                //    pedido.orden = item.OrderNumber.ToString();
                                //    pedido.fecha_orden = String.IsNullOrEmpty(item.OrderDate.ToString()) ? null : item.OrderDate;
                                //    pedido.metodo_compra = item.MetodoCompra.ToString();
                                //    pedido.ciudad_compra = item.Ciudad.ToString();
                                //    pedido.cliente_nombre = String.Format("{0} {1}", item.NombreCliente, item.ApellidoCliente);
                                //    pedido.cliente_correo = item.CorreoCliente.ToString();
                                //    pedido.cliente_telefono = item.TelefonoCliente.ToString();
                                //    pedido.cliente_direccion = null; //item.cliente_direccion.ToString();
                                //    pedido.piezas = (int?)item.TotalPiezas;
                                //    pedido.fecha_recolectada = null; // String.IsNullOrEmpty(item.fecha_recolectada.ToString()) ? null : item.fecha_recolectada;
                                //    pedido.metodo_entrega = item.MetodoEntrega.ToString();
                                //    pedido.numero_guia = null; //item.numero_guia is null ? string.Empty : item.numero_guia.ToString();
                                //    pedido.fecha_entrega = null; //String.IsNullOrEmpty(item.fecha_entrega.ToString()) ? null : item.fecha_entrega;
                                //    pedido.estatus = item.Estatus;
                                //    pedido.total_orden = (decimal?)item.TotalOrden;
                                //    var id_tienda_origen= Int32.Parse(item.TiendaId);
                                //    pedido.tienda_origen = dbiRoute.Tienda.Where(w=>w.store_code == id_tienda_origen).Select(s=> s.description).FirstOrDefault();
                                //    var id_tienda = Convert.ToInt32(db.EOMNotification_Detail.Where(iw => iw.order_number == item.OrderNumber.ToString() && iw.supplier_name != string.Empty).OrderByDescending(o => o.fecha_creacion).Select(ins => ins.supplier_name).FirstOrDefault());
                                //    pedido.tienda_surtido = dbiRoute.Tienda.Where(w => w.store_code == id_tienda).Select(s => s.description).FirstOrDefault();  //item.affiliate_externalid.ToString();                                                                                                                                                                                             // RequestId--> 18
                                //    pedido.paqueteria = null; //String.IsNullOrEmpty(item.paqueteria) ? string.Empty : item.paqueteria.ToString();
                                //    pedido.metodo_pago = (string)item.MetodoPago;
                                //    pedido.tiempo_preparacion = null;//(float)((String.IsNullOrEmpty(item.TO2_Tiempo_de_procesamiento_surtido.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO2_Tiempo_de_procesamiento_surtido.ToString()))                // + (String.IsNullOrEmpty(item.TO3_Tiempo_de_generacion_de_guia.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO3_Tiempo_de_generacion_de_guia.ToString())));
                                //    pedido.tiempo_recoleccion = null; //(float)(String.IsNullOrEmpty(item.T4_Tiempo_de_recoleccion.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T4_Tiempo_de_recoleccion.ToString()));
                                //    pedido.tiempo_transito = null; //(float)(String.IsNullOrEmpty(item.T5_Tiempo_de_tránsito.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T5_Tiempo_de_tránsito.ToString()));
                                //    pedido.sla_promesa = null;//item.entregados_a_tiempo_gnc.ToString();
                                //    pedido.tiempo_total = null; //(float)(String.IsNullOrEmpty(item.Tiempo_Real.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.Tiempo_Real.ToString()));
                                //    pedido.id_tienda_surtido = db.EOMNotification_Detail.Where(w => w.order_number == item.OrderNumber.ToString()).Select(s => s.supplier_name).FirstOrDefault(); // item.id_tienda_surtido.ToString();
                                //    headers.Add(pedido);
                                //}
                            }
                        }
                    }

                }
            }
            catch (Exception)
            {
                return View(headers);
            }

            TempData["ordenes_result"] = JsonConvert.SerializeObject(headers);
            ViewBag.FechaIni = "" + fechaIni.Year.ToString() + "-" + fechaIni.Month.ToString("D2") + "-" + fechaIni.Day.ToString("D2");
            ViewBag.FechaFin = "" + fechaFin.Year.ToString() + "-" + fechaFin.Month.ToString("D2") + "-" + fechaFin.Day.ToString("D2");

            return View(headers);
        }

        public ActionResult ConsultaOrdenDetalle(ViewModelOrdenes modelo)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
            {
                Session.Clear();   // Elimina todos los valores de la sesión
                Session.Abandon(); // Finaliza la sesión actual

                Response.Redirect(Url.Action("LogIn", "Home"));
            }

            // Call UpdateModel and let it do it's magic.
            if (modelo != null)
            {
                //UpdateModel(modelo);
                if (modelo.metodo_entrega == "express" || modelo.metodo_entrega == "Next day")
                {
                    // Agregar productos de pedido express
                    //if (clickandcollectResponse.OrderItems != null)
                    //{

                    //    var arr = clickandcollectResponse.OrderItems.Select(s => s.ProductPartNo).ToArray();
                    //    using (var db = new iRouteEntities())
                    //    {
                    //        var tienda = Int32.Parse(modelo.id_tienda_surtido);
                    //        var productos = db.Inventario.Where(w => w.store == tienda && arr.Contains(w.sku)).ToList();

                    //        if (productos != null)
                    //        {
                    //            foreach (var item in productos)
                    //            {
                    //                modelo.products = new List<ViewModelOrdenProduct>();
                    //                ViewModelOrdenProduct vmprod = new ViewModelOrdenProduct();
                    //                vmprod.sku = item.sku;
                    //                vmprod.descripcion = clickandcollectResponse.OrderItems.Where(w => w.ProductPartNo == item.sku).Select(s => s.ProductCode).FirstOrDefault();
                    //                vmprod.qttyOrdered = Int32.Parse(clickandcollectResponse.OrderItems.Where(w => w.ProductPartNo == item.sku).Select(s => s.ItemQuantity).FirstOrDefault());
                    //                vmprod.inventario_disponible = item.balance;
                    //                modelo.products.Add(vmprod);
                    //            }
                    //        }
                    //    }
                    //}

                    using (var db = new iRouteEntities())
                    {
                        using (var dbEOM = new EOMNotifyEntities())
                        {

                            var id_tienda = Int32.Parse(modelo.id_tienda_surtido);
                            var productos = (
                            from pd in db.PedidoDetail
                            join inv in db.Inventario on pd.sku equals inv.sku
                            where (pd.no_pedido == modelo.orden && inv.store == id_tienda)
                            select new ViewModelOrdenProduct
                            {
                                sku = pd.sku,
                                descripcion = db.Producto.Where(w => w.sku == pd.sku).Select(s => s.description).FirstOrDefault(),
                                qttyOrdered = (int)pd.cantidad,
                                // qttySupply = (dbEOM.EOMNotification_Detail.Where(w=> w.order_number == modelo.orden && w.item_status_id == "15" && w.sku==pd.sku ).ToList()).Sum(x => x.quantity),
                                es_UTF = "0",
                                inventario_disponible = (int)inv.balance
                            }).ToList();

                            if (productos != null)
                            {
                                foreach (var item in productos)
                                {
                                    modelo.products = new List<ViewModelOrdenProduct>();
                                    ViewModelOrdenProduct vmprod = new ViewModelOrdenProduct();
                                    vmprod.sku = item.sku;
                                    vmprod.descripcion = item.descripcion;
                                    vmprod.qttyOrdered = item.qttyOrdered;
                                    vmprod.qttySupply = (dbEOM.EOMNotification_Detail.Where(w => w.order_number == modelo.orden && w.item_status_id == "15" && w.sku == item.sku).ToList()).Sum(x => x.quantity);
                                    vmprod.es_UTF = item.es_UTF;
                                    vmprod.inventario_disponible = item.inventario_disponible;
                                    modelo.products.Add(vmprod);
                                }
                            }

                        }
                    }

                    //Consultar tracking
                    using (var db = new iPickEntities())
                    {
                        var lista_track = db.getEOMSupplyHistory(modelo.orden).ToList();

                        if (lista_track != null)
                        {
                            modelo.tracking = new List<ViewModelOrdenTracking>();

                            foreach (var item in lista_track)
                            {
                                modelo.tracking.Add(new ViewModelOrdenTracking()
                                {
                                    no_pedido = item.pedido,
                                    fecha_reg = item.fecha_reg,
                                    CodeEvent = item.CodeEvent,
                                    descripcion_evento = item.EventDesc,
                                    extra = item.EventDesc2
                                });
                            }
                        }
                    }


                }
                else if (modelo.metodo_entrega == "shipping")
                {
                    try
                    {
                        // Consultar productos
                        modelo.products = new List<ViewModelOrdenProduct>();
                        string query = String.Format(@"	SELECT so.ID, SOD.sku,VI.descripcion,SO.RequestQtty,SO.SuppliedQtty,INV.balance FROM SupplyOrderDetail SOD
INNER JOIN SupplyOrder SO ON SO.Id=SOD.SupplyOrderId
INNER JOIN VIEW_IPICK_PRODUCTOS VI ON VI.sku=SOD.sku
INNER JOIN Request R ON R.Id = SO.RequestId
INNER JOIN [BDPROSCSQL01\MSSQLINTERNA].[iRoute].dbo.Inventario INV on INV.sku=SOD.sku
WHERE SUBSTRING(SO.ExternalOrderId,CHARINDEX('|', SO.ExternalOrderId) + 1,100) = '{0}' and inv.store='{1}'
GROUP BY so.ID, SOD.sku,VI.descripcion,SO.RequestQtty,SO.SuppliedQtty,INV.balance 
", modelo.orden, modelo.id_tienda_surtido, null, null);
                        conn = new SqlConnection(ConfigurationManager.ConnectionStrings["IPickConnection"].ConnectionString);
                        DataTable dt = new DataTable();
                        SqlDataAdapter cmd = null;
                        SqlDataReader dr = null;
                        try
                        {

                            cmd = new SqlDataAdapter(query, conn);
                            cmd.SelectCommand.CommandType = CommandType.Text;
                            cmd.SelectCommand.CommandTimeout = 120;
                            conn.Open();
                            dr = cmd.SelectCommand.ExecuteReader();
                            while (dr.Read())
                            {

                                using (var db = new EOMNotifyEntities())
                                {
                                    var valor_sku = dr.GetValue(1).ToString();
                                    //var valor = db.EOMNotification_Detail.Where(w => w.order_number == modelo.orden && w.item_status_id == "40" && w.sku == dr.GetValue(1).ToString()).Select(s => s.item_status_id).FirstOrDefault();
                                    modelo.products.Add(new ViewModelOrdenProduct()
                                    {
                                        sku = dr.GetValue(1).ToString(),
                                        descripcion = dr.GetValue(2).ToString(),
                                        qttyOrdered = (int?)dr.GetValue(3),
                                        qttySupply = (int?)dr.GetValue(4),
                                        es_UTF = db.EOMNotification_Detail.Where(w => w.order_number == modelo.orden && w.item_status_id == "40" && w.sku == valor_sku).Select(s => s.item_status_id).FirstOrDefault(),
                                        inventario_disponible = (int?)dr.GetValue(5)
                                    });
                                }

                                //ViewModelOrdenProduct producto = new ViewModelOrdenProduct();
                                //producto.sku = dr.GetValue(1).ToString();
                                //producto.descripcion = dr.GetValue(2).ToString();
                                //producto.qttyOrdered = (int?)dr.GetValue(4);
                                //producto.inventario_disponible = (int?)dr.GetValue(5);

                                //modelo.products.Add(producto);
                            }
                        }
                        catch (Exception ex)
                        {
                            throw ex;
                        }
                        finally
                        {
                            conn.Close();
                            conn.Dispose();
                            cmd.Dispose();
                        }
                    }
                    catch (Exception ex)
                    {

                    }

                    //Consultar tracking
                    using (var db = new iPickEntities())
                    {
                        var lista_track = db.getEOMSupplyHistory(modelo.orden).ToList();

                        if (lista_track != null)
                        {
                            modelo.tracking = new List<ViewModelOrdenTracking>();

                            foreach (var item in lista_track)
                            {
                                modelo.tracking.Add(new ViewModelOrdenTracking()
                                {
                                    no_pedido = item.pedido,
                                    fecha_reg = item.fecha_reg,
                                    CodeEvent = item.CodeEvent,
                                    descripcion_evento = item.EventDesc,
                                    extra = item.EventDesc2
                                });
                            }
                        }
                    }

                }
                else if (modelo.metodo_entrega == "pickup")
                {
                    //llamada json
                    string URLBase = "https://services.axera.com:9000";
                    string endpoint = "/cxf/clickandcollect/orders/api/v1/order?orderNumber=";
                    string user = "srvgncops";
                    string password = "j16pLfqk23pk";
                    ClickAndCollectOrderResult clickandcollectResponse = new ClickAndCollectOrderResult();

                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(URLBase);
                        client.DefaultRequestHeaders.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        //client.DefaultRequestHeaders.Add("Authorization", password);
                        // Encode the username and password
                        string authInfo = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{user}:{password}"));

                        // Add the Authorization header
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", authInfo);

                        //client.DefaultRequestHeaders.Authorization = new BasicAuthenticationHeaderValue("username", "password");
                        var contenidoRequest = new StringContent("", Encoding.UTF8, "application/json");

                        HttpResponseMessage Res = client.GetAsync(URLBase + endpoint + modelo.orden + "&email=" + modelo.cliente_correo).GetAwaiter().GetResult();
                        string d = Res.Content.ReadAsStringAsync().Result;
                        string response = string.Empty;

                        if (Res.IsSuccessStatusCode)
                        {
                            response = Res.Content.ReadAsStringAsync().Result;
                            clickandcollectResponse = JsonConvert.DeserializeObject<ClickAndCollectOrderResult>(response);
                        }
                        else
                        {
                            //lognet.Error(String.Format("No fue posible obetner el seguimiento de guias Moova - request: \"{1}\"  - response: \"{2}\" - statusCode: \"{3}\" ", URLBase + endpoint + itemOrder.ShipmentIdentificationNumber + "?appId=" + appId, d, Res.StatusCode));
                            //var result = email.SendErrorLogNotification(email.ErrorLogNotificationTemplate(string.Empty, this.GetType().Name, "- statusCode: " + Res.StatusCode.ToString(), "- request: " + URLBase + endpoint + itemOrder.ShipmentIdentificationNumber + "?appId=" + appId + " - response: " + d));
                        }

                        if (clickandcollectResponse.OrderDetails.OrderExternalOrderID != null)
                        {
                            //productos
                            if (clickandcollectResponse.OrderItems != null)
                            {

                                var arr = clickandcollectResponse.OrderItems.Select(s => s.ProductPartNo).ToArray();
                                using (var db = new iRouteEntities())
                                {
                                    var tienda = Int32.Parse(modelo.id_tienda_surtido);
                                    var productos = db.Inventario.Where(w => w.store == tienda && arr.Contains(w.sku)).ToList();

                                    if (productos != null && productos.Count > 0)
                                    {
                                        foreach (var item in productos)
                                        {
                                            modelo.products = new List<ViewModelOrdenProduct>();
                                            ViewModelOrdenProduct vmprod = new ViewModelOrdenProduct();
                                            vmprod.sku = item.sku;
                                            vmprod.descripcion = clickandcollectResponse.OrderItems.Where(w => w.ProductPartNo == item.sku).Select(s => s.ProductCode).FirstOrDefault();
                                            vmprod.qttyOrdered = Int32.Parse(clickandcollectResponse.OrderItems.Where(w => w.ProductPartNo == item.sku).Select(s => s.ItemQuantity).FirstOrDefault());
                                            vmprod.inventario_disponible = item.balance;
                                            modelo.products.Add(vmprod);
                                        }
                                    }
                                }
                            }

                            //tracking
                            if (clickandcollectResponse.OrderSupplierEvents != null)
                            {
                                modelo.tracking = new List<ViewModelOrdenTracking>();
                                foreach (var item in clickandcollectResponse.OrderSupplierEvents)
                                {
                                    modelo.tracking.Add(new ViewModelOrdenTracking()
                                    {
                                        no_pedido = item.OrderID,
                                        fecha_reg = DateTime.Parse(item.EventDate),
                                        CodeEvent = item.EventCode,
                                        descripcion_evento = item.EventDesc1,
                                        extra = item.EventDesc2
                                    });
                                }
                                // Inicializar tiempos en 0
                                modelo.tiempo_preparacion = 0f;
                                modelo.tiempo_recoleccion = 0f;
                                modelo.tiempo_total = 0f;

                                // Buscar los eventos específicos en el tracking
                                var ordenCreada = modelo.tracking.FirstOrDefault(t => t.descripcion_evento == "Orden Creada");
                                var readyForPickup = modelo.tracking.FirstOrDefault(t => t.descripcion_evento == "Ready for Pickup");
                                var pedidoEntregado = modelo.tracking.FirstOrDefault(t => t.descripcion_evento == "Pedido Entregado");

                                // Calcular tiempo de preparación
                                if (ordenCreada != null && readyForPickup != null && ordenCreada.fecha_reg.HasValue && readyForPickup.fecha_reg.HasValue)
                                {
                                    TimeSpan tiempoPrep = readyForPickup.fecha_reg.Value - ordenCreada.fecha_reg.Value;
                                    modelo.tiempo_preparacion = (float)Math.Round(tiempoPrep.TotalHours, 2);
                                }

                                // Calcular tiempo de recolección
                                if (readyForPickup != null && pedidoEntregado != null && readyForPickup.fecha_reg.HasValue && pedidoEntregado.fecha_reg.HasValue)
                                {
                                    TimeSpan tiempoRecol = pedidoEntregado.fecha_reg.Value - readyForPickup.fecha_reg.Value;
                                    modelo.tiempo_recoleccion = (float)Math.Round(tiempoRecol.TotalHours, 2);
                                }

                                modelo.tiempo_total = modelo.tiempo_preparacion + modelo.tiempo_recoleccion;
                            }

                        }
                    }


                }
            }


            Console.WriteLine(modelo);

            return View(modelo);
        }

        public ActionResult DetalleGuiaShipping(string orden, string metodo_entrega, int? vlrequestId, string cliente_direccion, string id_tienda_surtido, string paqueteria)
        {
            ViewModelPedidoDetalladoGeneral detalle = new ViewModelPedidoDetalladoGeneral();

            if (metodo_entrega == "express")
            {
                List<PedidoDetail> pedidoDetails = new List<PedidoDetail>();
                List<HistoricoEstatusRappi> estatusRappis = new List<HistoricoEstatusRappi>();
                detalle.detalle = new List<ViewModelDetalle>();
                var dbdatalake = new EOMNotifyEntities();
                List<SeguimientoRappi> seguimientos = new List<SeguimientoRappi>();

                Tienda tienda = new Tienda();
                using (var db = new iRouteEntities())
                {
                    PedidoHeader pedido = new PedidoHeader();

                    pedido = db.PedidoHeader.Where(W => W.no_pedido == orden).FirstOrDefault();
                    ViewBag.Url = pedido.tracking_url;
                    detalle.no_pedido = orden;

                    detalle.externalDestination = db.ExternalDestination.Where(w => w.no_pedido == pedido.no_pedido).FirstOrDefault();
                    detalle.direccion_destino = detalle.externalDestination.address1 + " " + detalle.externalDestination.address2 + " " + detalle.externalDestination.ciudad + " " + detalle.externalDestination.estado + " " + detalle.externalDestination.codigo_postal;
                    detalle.latitud_destino = detalle.externalDestination.latitud;
                    detalle.longitud_destino = detalle.externalDestination.longitud;

                    List<GetStoreDistanceList_Result> gettiendas = new List<GetStoreDistanceList_Result>();
                    gettiendas = db.GetStoreDistanceList(detalle.externalDestination.latitud, detalle.externalDestination.longitud, "").ToList();
                    if (pedido.id_tienda_origen == 0 || pedido.id_tienda_origen == null)
                    {
                        var vlTiendaShipping = Convert.ToInt32(dbdatalake.EOMNotification_Detail.Where(w => w.order_number == orden && w.item_status_description == "Fulfilled").Select(s => s.supplier_name).FirstOrDefault());
                        detalle.tienda = db.Tienda.Where(w => w.store_code == vlTiendaShipping).FirstOrDefault();
                        detalle.latitud_tienda = detalle.tienda.latitude;
                        detalle.longitud_tienda = detalle.tienda.longitude;
                    }
                    else
                    {
                        detalle.tienda = db.Tienda.Where(w => w.store_code == pedido.id_tienda_origen).FirstOrDefault();
                        detalle.latitud_tienda = detalle.tienda.latitude;
                        detalle.longitud_tienda = detalle.tienda.longitude;
                        foreach (var d in gettiendas)
                        {
                            if (d.store_code == detalle.tienda.store_code)
                                detalle.Distancia = Math.Round((double)d.distance, 2);
                        }
                    }

                    if (pedido.id_tienda_origen == null)
                        pedido.id_tienda_origen = 0;
                    ViewBag.Tienda_ID = pedido.id_tienda_origen;

                    estatusRappis = db.HistoricoEstatusRappi.Where(w => w.no_pedido == orden).ToList();

                    foreach (var reg in estatusRappis)
                    {
                        var estatusrappiId = Convert.ToInt32(reg.estatus_rappi);
                        SeguimientoRappi seguimiento = new SeguimientoRappi()
                        {
                            Fecha = reg.create_date,
                            EstatusRappi = db.EstatusPedidoRappi.Where(w => w.id == estatusrappiId).Select(s => s.status_rappi).FirstOrDefault().ToString(),
                        };
                        seguimientos.Add(seguimiento);
                    }

                    ViewBag.Seguimiento = seguimientos;
                }

            }
            else if (metodo_entrega == "shipping")
            {

                List<TrackShipmentCarrier> track_estatus = new List<TrackShipmentCarrier>();
                List<TrackShipmentDHL> track_estatus_dhl = new List<TrackShipmentDHL>();
                detalle.detalle = new List<ViewModelDetalle>();
                var dbdatalake = new EOMNotifyEntities();
                List<SeguimientoRappi> seguimientos = new List<SeguimientoRappi>();

                Tienda tienda = new Tienda();
                using (var db = new iRouteEntities())
                {
                    using (var dbipick = new iPickEntities())
                    {
                        SupplyOrder pedido = new SupplyOrder();
                        var requestId = Convert.ToInt32(vlrequestId);
                        pedido = dbipick.SupplyOrder.Where(w => w.RequestId == requestId).FirstOrDefault();
                        // ViewBag.Url = pedido.tracking_url;
                        detalle.no_pedido = orden.ToString();
                        detalle.direccion_destino = cliente_direccion;
                        // detalle.externalDestination = db.ExternalDestination.Where(w => w.no_pedido == pedido.no_pedido).FirstOrDefault();
                        //  List<GetStoreDistanceList_Result> gettiendas = new List<GetStoreDistanceList_Result>();
                        // gettiendas = db.GetStoreDistanceList(detalle.externalDestination.latitud, detalle.externalDestination.longitud, "").ToList();
                        // if (pedido.id_tienda_origen == 0 || pedido.id_tienda_origen == null)
                        // {
                        var vlTiendaShipping = Convert.ToInt32(id_tienda_surtido); //Convert.ToInt32(dbdatalake.EOMNotification_Detail.Where(w => w.order_number == no_pedido && w.item_status_description == "Fulfilled").Select(s => s.supplier_name).FirstOrDefault());
                        detalle.tienda = db.Tienda.Where(w => w.store_code == vlTiendaShipping).FirstOrDefault();
                        detalle.latitud_tienda = detalle.tienda.latitude;
                        detalle.longitud_tienda = detalle.tienda.longitude;
                        //}
                        //else
                        //{
                        //    detalle.tienda = db.Tienda.Where(w => w.store_code == pedido.id_tienda_origen).FirstOrDefault();
                        //    foreach (var d in gettiendas)
                        //    {
                        //        if (d.store_code == detalle.tienda.store_code)
                        //            detalle.Distancia = Math.Round((double)d.distance, 2);
                        //    }
                        //}

                        //if (pedido.id_tienda_origen == null)
                        //    pedido.id_tienda_origen = 0;
                        //ViewBag.Tienda_ID = pedido.id_tienda_origen;

                        //estatusRappis = db.HistoricoEstatusRappi.Where(w => w.no_pedido == no_pedido).ToList();

                        if (paqueteria == "DHL")
                        {
                            track_estatus_dhl = dbipick.TrackShipmentDHLs.Where(w => w.RequestId == vlrequestId).ToList();
                            foreach (var reg in track_estatus_dhl)
                            {
                                // var estatusrappiId = Convert.ToInt32(reg.EventCode_Description);
                                SeguimientoRappi seguimiento = new SeguimientoRappi()
                                {
                                    Fecha = reg.CretedDate,
                                    EstatusRappi = reg.EventCode //db.EstatusPedidoRappi.Where(w => w.id == estatusrappiId).Select(s => s.status_rappi).FirstOrDefault().ToString(),
                                };
                                seguimientos.Add(seguimiento);
                            }

                        }
                        else if (paqueteria != "DHL")
                        {
                            track_estatus = dbipick.TrackShipmentCarrier.Where(w => w.RequestId == vlrequestId).ToList();
                            foreach (var reg in track_estatus)
                            {
                                // var estatusrappiId = Convert.ToInt32(reg.EventCode_Description);
                                SeguimientoRappi seguimiento = new SeguimientoRappi()
                                {
                                    Fecha = reg.CreatedDate,
                                    EstatusRappi = reg.Event_Description//db.EstatusPedidoRappi.Where(w => w.id == estatusrappiId).Select(s => s.status_rappi).FirstOrDefault().ToString(),
                                };
                                seguimientos.Add(seguimiento);
                            }
                        }


                        ViewBag.Seguimiento = seguimientos;
                    }
                }


            }


            return View(detalle);
        }


        public JsonResult GenerateCarrierGuide(int RequestId)
        {
            VMAlert avm = new VMAlert();
            var listaCarrier = new List<PostalCodeAndStoreViewModel>();
            var orden = _contextiPick.SupplyOrder.Where(w => w.RequestId == RequestId).FirstOrDefault();


            if (ModelState.IsValid)
            {
                listaCarrier = CarrierService.GetAllCarrierPriority(orden.Id, RequestId);

                foreach (var item in listaCarrier)
                {
                    if (item.intento != 1)
                    {
                        if (CarrierService.GetCarrier(item.CarrierId) == "DHL")
                        {
                            DhlMex _DhlMex = new DhlMex();
                            avm = _DhlMex.DhlRate(orden.Id, orden.ExternalOrderId, RequestId);

                            // agregar intento
                            item.intento = 1;

                            //identificar si se generó guia correctamente para salir de iteración;
                            if (avm.Type != "error")
                            {
                                avm.success = true;
                                break;
                            }
                        }
                        else if (CarrierService.GetCarrier(item.CarrierId) == "99minutos")
                        {
                            C99MinutosMex _n99MinutosMex = new C99MinutosMex();
                            avm = _n99MinutosMex.CarrierShipment(orden.Id, orden.ExternalOrderId, RequestId, item.CarrierId);

                            //agregar intento
                            item.intento = 1;

                            //identificar si se generó guia correctamente para salir de foreach con break;
                            if (avm.Type != "error")
                            {
                                break;
                            }
                        }
                        else if (CarrierService.GetCarrier(item.CarrierId) == "Teiker")
                        {
                            MoovaMex _TeikerMex = new MoovaMex();
                            avm = _TeikerMex.CarrierShipment(orden.Id, orden.ExternalOrderId, RequestId, item.CarrierId);
                            //agregar intento
                            item.intento = 1;
                            //Json(avm);
                            //identificar si se generó guia correctamente para salir de foreach con break;
                            if (avm.Type != "error")
                            {
                                break;
                            }
                        }
                        else if (CarrierService.GetCarrier(item.CarrierId) == "Moova")
                        {
                            MoovaMex _MoovaMex = new MoovaMex();
                            avm = _MoovaMex.CarrierShipment(orden.Id, orden.ExternalOrderId, RequestId, item.CarrierId);
                            //agregar intento
                            item.intento = 1;
                            //Json(avm);
                            //identificar si se generó guia correctamente para salir de foreach con break;
                            if (avm.Type != "error")
                            {
                                break;
                            }
                        }
                        else
                        {
                            avm.success = false;
                            avm.Message = "No se encuentra disponible el Transportista";
                            break;
                        }
                    }
                    if (avm.Type == "error")
                    {
                        avm.success = false;
                        //envio de correo error log
                        //IPickWeb.IPickServices.EmailService email = new IPickWeb.IPickServices.EmailService();
                        //var result = email.SendErrorLogNotification(email.ErrorLogNotificationTemplate(ExternalOrderId, CarrierId, avm.Message, avm.InnerMessage));
                    }
                }

                return Json(avm);
            }
            return Json(avm);
        }

        [HttpGet]
        public JsonResult HistorialGuias(int RequestId)
        {
            try
            {
                // Get active shipment trackings with proper join
                var lista_guias_activas = _contextiPick.ShipmentTrackings
                    .Where(w => w.RequestId == RequestId)
                    .Join(_contextiPick.CarriersCatalog,
                          st => st.CarrierId,
                          cc => cc.Id,
                          (st, cc) => new VMLabels
                          {
                              carrier = cc.ShortName,
                              fecha = st.CreatedDate,
                              label = st.ShipmentIdentificationNumber,
                              pdfbase = st.GraphicImage,
                              activa = true
                          })
                    .ToList();

                // Get archived labels with proper join
                var lista_guias_archivadas = _contextiPick.ArchivedLabels
                    .Where(w => w.RequestId == RequestId)
                    .Join(_contextiPick.CarriersCatalog,
                          al => al.CarrierId,
                          cc => cc.Id,
                          (al, cc) => new VMLabels
                          {
                              carrier = cc.ShortName,
                              fecha = al.CreatedDate,
                              label = al.ShipmentIdentificationNumber,
                              pdfbase = al.GraphicImage,
                              activa = false
                          })
                    .ToList();

                // Combine both lists
                var lista_guias_completa = lista_guias_activas.Concat(lista_guias_archivadas)
                    .OrderByDescending(x => x.fecha) // Order by date, newest first
                    .ToList();

                return Json(new
                {
                    success = true,
                    data = lista_guias_completa,
                    message = "Historial de guías obtenido exitosamente",
                    count = lista_guias_completa.Count,
                    activeCount = lista_guias_activas.Count,
                    archivedCount = lista_guias_archivadas.Count
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Log the exception (implement logging as needed)
                // _logger.LogError(ex, "Error retrieving historial guías for RequestId: {RequestId}", RequestId);

                return Json(new
                {
                    success = false,
                    data = new List<VMLabels>(),
                    message = "Error al obtener el historial de guías: " + ex.Message,
                    count = 0,
                    activeCount = 0,
                    archivedCount = 0
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<JsonResult> ObtenerOrdenes(string orden = null, DateTime? prmFechaIni = null, DateTime? prmFechaFin = null, string sel_estatus = "all", string sel_metodo = "all")
        {
            try
            {
                // Validar sesión
                if (HttpContext.Session["Usuario_ID"] == null)
                {
                    return Json(new { success = false, message = "Sesión expirada" }, JsonRequestBehavior.AllowGet);
                }

                // Configurar fechas
                DateTime fechaIni, fechaFin;
                if (prmFechaIni != null && prmFechaFin != null)
                {
                    fechaFin = Convert.ToDateTime(prmFechaFin);
                    fechaIni = Convert.ToDateTime(prmFechaIni);
                }
                else
                {
                    fechaFin = DateTime.Today;
                    fechaIni = fechaFin;
                }

                List<ViewModelOrdenes> headers = new List<ViewModelOrdenes>();
                orden = String.IsNullOrEmpty(orden) ? null : orden;

                // Consulta pedidos Estándar-Shipping (solo si se incluye en el filtro)
                if (sel_metodo == "all" || sel_metodo == "shipping")
                {
                    await Task.Run(() =>
                    {
                        headers.AddRange(ObtenerPedidosEstandar(fechaIni, fechaFin, orden, sel_estatus));
                    });
                    if (sel_estatus == "all" || sel_estatus == "40")
                    {
                        await Task.Run(() =>
                        {
                            headers.AddRange(ObtenerPedidosUTF(fechaIni, fechaFin, orden, sel_estatus));
                        });
                    }
                }

                // Consulta pedidos Express (solo si se incluye en el filtro)
                if ((sel_metodo == "all" || sel_metodo == "express") && sel_estatus != "40")
                {
                    await Task.Run(() =>
                    {
                        headers.AddRange(ObtenerPedidosExpress(fechaIni, fechaFin, orden, sel_estatus));
                    });
                }

                // Consulta pedidos Pickup (solo si se incluye en el filtro)
                if ((sel_metodo == "all" || sel_metodo == "pickup") && sel_estatus != "40")
                {
                    await Task.Run(() =>
                    {
                        headers.AddRange(ObtenerPedidosPickup(fechaIni, fechaFin, orden, sel_estatus));
                    });
                }

                // Filtrar por número de orden si se especifica
                if (!string.IsNullOrEmpty(orden))
                {
                    await Task.Run(() =>
                    {
                        headers = headers.Where(h => h.orden.Contains(orden)).ToList();
                    });
                }

                var dataConFechas = headers.Select(p => new
                {
                    p,
                    fecha_orden_str = p.fecha_orden?.ToString("dd-MM-yyyy HH:mm:ss"),
                    fecha_recolectada_str = p.fecha_recolectada?.ToString("dd-MM-yyyy HH:mm:ss"),
                    fecha_entrega_str = p.fecha_entrega?.ToString("dd-MM-yyyy HH:mm:ss"),

                }).ToList();

                Response.ContentEncoding = System.Text.Encoding.UTF8;

                var jsonResult = Json(new { success = true, data = dataConFechas }, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al obtener los datos: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        private List<ViewModelOrdenes> ObtenerPedidosEstandar(DateTime fechaIni, DateTime fechaFin, string orden, string estatus)
        {
            var pedidos = new List<ViewModelOrdenes>();
            int? sel_estatus_int = estatus == "all" ? (int?)null : Int32.Parse(estatus);

            using (var db = new iPickEntities())
            {
                var lista_pedidos_ipick = db.SpOrdersDetail_Estandar(fechaIni.ToString("s"), fechaFin.ToString("s"), orden, sel_estatus_int?.ToString()).ToList();

                if (lista_pedidos_ipick != null)
                {
                    pedidos = lista_pedidos_ipick.Select(item => new ViewModelOrdenes
                    {
                        requestId = item.RequestId,
                        orden = item.orden.ToString(),
                        fecha_orden = String.IsNullOrEmpty(item.fecha_orden?.ToString()) ? null : (DateTime?)item.fecha_orden,
                        metodo_compra = item.metodo_compra.ToString(),
                        ciudad_compra = item.ciudad_compra.ToString(),
                        cliente_nombre = item.cliente_nombre.ToString(),
                        cliente_correo = item.cliente_correo.ToString(),
                        cliente_telefono = item.cliente_telefono.ToString(),
                        cliente_direccion = item.cliente_direccion.ToString(),
                        piezas = (int?)item.piezas,
                        fecha_recolectada = String.IsNullOrEmpty(item.fecha_recolectada.ToString()) ? null : (DateTime?)item.fecha_recolectada,
                        metodo_entrega = item.metodo_entrega.ToString(),
                        numero_guia = item.numero_guia is null ? string.Empty : item.numero_guia.ToString(),
                        fecha_entrega = String.IsNullOrEmpty(item.fecha_entrega.ToString()) ? null : (DateTime?)item.fecha_entrega,
                        estatus = item.estatus_gnc.ToString(),
                        total_orden = (decimal?)Convert.ToDecimal(String.Format("{0:0.00}", item.total_orden)),
                        tienda_origen = item.tienda_origen.ToString(),
                        tienda_surtido = item.tienda_surtido.ToString(),
                        paqueteria = String.IsNullOrEmpty(item.paqueteria) ? string.Empty : item.paqueteria.ToString(),
                        metodo_pago = (string)item.metodo_pago,
                        tiempo_preparacion = (float)(Convert.ToDouble(String.Format("{0:0.00}",
        (String.IsNullOrEmpty(item.TO2_surtido.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO2_surtido.ToString()))
        + (String.IsNullOrEmpty(item.TO3_generacion_guia.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO3_generacion_guia.ToString()))
        ))),
                        tiempo_recoleccion = (float)(Convert.ToDouble(String.Format("{0:0.00}",
    String.IsNullOrEmpty(item.T4_Tiempo_de_recoleccion.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T4_Tiempo_de_recoleccion.ToString())))),
                        tiempo_transito = (float)(Convert.ToDouble(String.Format("{0:0.00}", String.IsNullOrEmpty(item.T5_Tiempo_de_tránsito.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T5_Tiempo_de_tránsito.ToString())))),
                        sla_promesa = item.entregados_a_tiempo_gnc.ToString(),
                        tiempo_total = item.Tiempo_Real.HasValue
                                ? (float)Math.Round((double)item.Tiempo_Real.Value, 2)
                                : 0f,
                        tracking_url = "",
                        id_tienda_surtido = item.id_tienda_surtido,
                    }).ToList();
                }
            }

            return pedidos;
        }

        private List<ViewModelOrdenes> ObtenerPedidosExpress(DateTime fechaIni, DateTime fechaFin, string orden, string estatus)
        {
            try
            {
                var pedidos = new List<ViewModelOrdenes>();
                int? sel_estatus_int = estatus == "all" ? (int?)null : Int32.Parse(estatus);

                using (var db = new iRouteEntities())
                {
                    var lista_pedidos_iroute = db.spOrdersDetail_Express(fechaIni.ToString("s"), fechaFin.ToString("s"), orden, sel_estatus_int).ToList();

                    if (lista_pedidos_iroute != null)
                    {
                        pedidos = lista_pedidos_iroute.Select(item => new ViewModelOrdenes
                        {
                            orden = item.orden.ToString(),
                            fecha_orden = String.IsNullOrEmpty(item.fecha_orden.ToString()) ? null : (DateTime?)item.fecha_orden,
                            metodo_compra = item.metodo_compra.ToString(),
                            ciudad_compra = item.ciudad_compra.ToString(),
                            cliente_nombre = item.cliente_nombre.ToString(),
                            cliente_correo = item.cliente_correo.ToString(),
                            cliente_telefono = item.cliente_telefono.ToString(),
                            cliente_direccion = item.cliente_direccion.ToString(),
                            piezas = (int?)item.piezas,
                            fecha_recolectada = String.IsNullOrEmpty(item.fecha_recolectada.ToString()) ? null : (DateTime?)item.fecha_recolectada,
                            metodo_entrega = item.metodo_entrega.ToString(),
                            numero_guia = item.numero_guia is null ? string.Empty : item.numero_guia.ToString(),
                            fecha_entrega = String.IsNullOrEmpty(item.fecha_entrega.ToString()) ? null : (DateTime?)item.fecha_entrega,
                            estatus = item.estatus_gnc.ToString(),
                            total_orden = (decimal?)item.total_orden,
                            tienda_origen = item.tienda_origen.ToString(),
                            tienda_surtido = item.tienda_surtido.ToString(),
                            paqueteria = String.IsNullOrEmpty(item.paqueteria) ? string.Empty : item.paqueteria.ToString(),
                            metodo_pago = (string)item.metodo_pago,
                            tiempo_preparacion = (float)((String.IsNullOrEmpty(item.TO2_Tiempo_de_procesamiento_surtido.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO2_Tiempo_de_procesamiento_surtido.ToString()))
                                + (String.IsNullOrEmpty(item.TO3_Tiempo_de_generacion_de_guia.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO3_Tiempo_de_generacion_de_guia.ToString()))),
                            tiempo_recoleccion = (float)(String.IsNullOrEmpty(item.T4_Tiempo_de_recoleccion.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T4_Tiempo_de_recoleccion.ToString())),
                            tiempo_transito = (float)(String.IsNullOrEmpty(item.T5_Tiempo_de_tránsito.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T5_Tiempo_de_tránsito.ToString())),
                            sla_promesa = item.entregados_a_tiempo_gnc.ToString(),
                            tiempo_total = item.Tiempo_Real.HasValue
                                ? (float)Math.Round((double)item.Tiempo_Real.Value, 2)
                                : 0f,
                            tracking_url = item.tracking_url,
                            id_tienda_surtido = item.id_tienda_surtido.ToString(),
                            //    // pedido.membresia = item.membresia;
                            //    // pedido.tienda_ubicacion = String.IsNullOrEmpty(item.tienda_ubicacion) ? string.Empty : item.tienda_ubicacion.ToString();
                        }).ToList();
                    }
                }

                return pedidos;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error" + ex.Message);
                return new List<ViewModelOrdenes>();
            }
        }

        private List<ViewModelOrdenes> ObtenerPedidosPickup(DateTime fechaIni, DateTime fechaFin, string orden, string estatus)
        {
            var dbIroute = new iRouteEntities();

            var pedidos = new List<ViewModelOrdenes>();
            var estatus_selecionados = estatus.Split(',');
            List<ViewModelOrdenes> lista_pickup = new List<ViewModelOrdenes>();
            var temp = new List<string>();

            foreach (var a in estatus_selecionados)
            {
                if (a.Contains("1"))
                {
                    temp.Add("4");
                }
                else if (a.Contains("2"))
                {
                    temp.Add("15");
                }
                else if (a.Contains("5"))
                {
                    temp.Add("17");
                }
                else if (a.Contains("6"))
                {
                    temp.Add("29");
                }
                else if (a.Contains("all"))
                {
                    temp.Add("all");
                }
            }

            var fechaIniDate = fechaIni;
            var fechaFinDate = fechaFin.AddDays(1);

            using (var db = new EOMNotifyEntities())
            {
                var db2 = _contextCRM;

                var resultadosBase = (
                    from t1 in db.EOMNotification_HeaderPickUp.Where(w =>
                        (w.OrderDate.HasValue && w.OrderDate >= fechaIniDate && w.OrderDate <= fechaFinDate) &&
                        w.MetodoEntrega == "pickup" &&
                        (string.IsNullOrEmpty(orden) || w.OrderNumber == orden)) // Condición unificada para orden
                    from t2 in db.EOMNotification_Detail.Where(o => t1.OrderNumber == o.order_number).OrderByDescending(o => o.fecha_creacion).Take(1).DefaultIfEmpty()
                    from t2Fullfilled in db.EOMNotification_Detail.Where(o => t1.OrderNumber == o.order_number && o.item_status_description == "Fulfilled").OrderByDescending(o => o.fecha_creacion).Take(1).DefaultIfEmpty()
                    from t3 in db.EOMNotification_Header.Where(h => t1.OrderNumber == h.orden_number).OrderByDescending(h => h.fecha_creacion).Take(1).DefaultIfEmpty()
                    select new
                    {
                        t1,
                        t2,
                        t2Fullfilled,
                        t3,
                        customerId = t3.customer_crm_id
                    })
                    .ToList();

                var resultadosConTienda = resultadosBase.Select(x =>
                {
                    int? supplierCode = null;
                    if (int.TryParse(x.t2?.supplier_name, out int parsed))
                        supplierCode = parsed;

                    var tienda = dbIroute.Tienda.FirstOrDefault(t => t.store_code == supplierCode);

                    return new
                    {
                        x.t1,
                        x.t2,
                        x.t2Fullfilled,
                        x.t3,
                        t4 = tienda,
                        x.customerId
                    };
                }).ToList();

                lista_pickup = resultadosConTienda.Select(x =>
                {
                    float? tiempoTotal = null;
                    if (x.t1.OrderDate.HasValue && x.t2?.fecha_creacion.HasValue == true)
                    {
                        DateTime fechaOrden = x.t1.OrderDate.Value;
                        DateTime fechaCreacion = x.t2.fecha_creacion.Value;

                        // Si no hay información de tienda, usar cálculo normal
                        if (x.t4?.opening_hour == null || x.t4?.closing_hour == null)
                        {
                            TimeSpan diferencia = fechaCreacion - fechaOrden;
                            tiempoTotal = (float)diferencia.TotalHours;
                        }
                        else
                        {
                            // Parsear horarios de la tienda (asumiendo formato HH:mm o solo HH)
                            TimeSpan horarioApertura;
                            TimeSpan horarioCierre;

                            if (!TimeSpan.TryParse(x.t4.opening_hour.ToString(), out horarioApertura))
                            {
                                // Si no se puede parsear, intentar como entero (hora)
                                if (int.TryParse(x.t4.opening_hour.ToString(), out int horaApertura))
                                    horarioApertura = new TimeSpan(horaApertura, 0, 0);
                                else
                                    horarioApertura = new TimeSpan(10, 0, 0); // Default 10:00 AM
                            }

                            if (!TimeSpan.TryParse(x.t4.closing_hour.ToString(), out horarioCierre))
                            {
                                // Si no se puede parsear, intentar como entero (hora)
                                if (int.TryParse(x.t4.closing_hour.ToString(), out int horaCierre))
                                    horarioCierre = new TimeSpan(horaCierre, 0, 0);
                                else
                                    horarioCierre = new TimeSpan(21, 0, 0); // Default 9:00 PM
                            }

                            TimeSpan horaOrden = fechaOrden.TimeOfDay;
                            DateTime fechaInicioCalculo;

                            // Condición 1: Si la orden se hizo antes del horario de apertura
                            if (horaOrden < horarioApertura)
                            {
                                // Empezar a contar desde el horario de apertura del mismo día
                                fechaInicioCalculo = fechaOrden.Date.Add(horarioApertura);
                            }
                            // Condición 2: Si la orden se hizo después del horario de cierre
                            else if (horaOrden > horarioCierre)
                            {
                                // Sumar un día y empezar desde la hora de apertura del día siguiente
                                fechaInicioCalculo = fechaOrden.Date.AddDays(1).Add(horarioApertura);
                            }
                            // Condición 3: Orden dentro del horario de la tienda
                            else
                            {
                                // Usar la fecha de orden normal
                                fechaInicioCalculo = fechaOrden;
                            }

                            // Calcular diferencia desde la fecha de inicio calculada
                            TimeSpan diferencia = fechaCreacion - fechaInicioCalculo;

                            // Asegurar que el tiempo no sea negativo
                            if (diferencia.TotalHours < 0)
                            {
                                // Si resulta negativo, usar cálculo normal
                                diferencia = fechaCreacion - fechaOrden;
                            }

                            tiempoTotal = (float)diferencia.TotalHours;
                        }
                    }

                    return new ViewModelOrdenes
                    {
                        orden = x.t1.OrderNumber,
                        fecha_orden = x.t1.OrderDate,
                        metodo_compra = x.t1.MetodoCompra,
                        ciudad_compra = x.t1.Ciudad,
                        tienda_origen = x.t1.TiendaId + " - " + x.t1.Tienda,
                        tienda_surtido = (x.t4?.store_code.ToString() ?? "N/A") + " - " + (x.t4?.description ?? "N/A"),
                        cliente_direccion = (x.t4?.address1 ?? "") + ", " + (x.t4?.address2 ?? "") + ", " + (x.t4?.city ?? "") + ", " + (x.t4?.zipcode.ToString() ?? ""),
                        fecha_entrega = x.t2Fullfilled?.fecha_creacion ?? null,
                        id_tienda_surtido = x.t2?.supplier_name,
                        cliente_nombre = x.t1.NombreCliente + " " + x.t1.ApellidoCliente,
                        cliente_telefono = x.t1.TelefonoCliente,
                        cliente_correo = x.t1.CorreoCliente,
                        metodo_pago = x.t1.MetodoPago,
                        metodo_entrega = x.t1.MetodoEntrega,
                        piezas = x.t1.TotalPiezas,
                        estatus_id = x.t2?.item_status_id,
                        estatus = (
                            x.t2?.item_status_id == "4" ? "Pendiente" :
                            x.t2?.item_status_id == "15" ? "Surtida" :
                            x.t2?.item_status_id == "17" ? "Entregada" :
                            x.t2?.item_status_id == "29" ? "Cancelada" :
                            x.t2?.item_status_description
                        ),
                        tiempo_total = tiempoTotal.HasValue
                                ? (float)Math.Round((double)tiempoTotal.Value, 2)
                                : 0f, // Solo se calcula cuando orden no es nulo
                        total_orden = x.t1.TotalOrden
                    };
                }).ToList();

                if (temp.Contains("all") == false)
                {
                    lista_pickup = lista_pickup.Where(w => temp.Contains(w.estatus_id)).ToList();
                }

                if (lista_pickup != null)
                {
                    pedidos.AddRange(lista_pickup);
                }
            }

            return pedidos;
        }

        private List<ViewModelOrdenes> ObtenerPedidosUTF(DateTime fechaIni, DateTime fechaFin, string orden, string estatus)
        {
            var dbIroute = new iRouteEntities();

            var pedidos = new List<ViewModelOrdenes>();
            List<ViewModelOrdenes> lista_pickup = new List<ViewModelOrdenes>();

            var fechaIniDate = fechaIni;
            var fechaFinDate = fechaFin.AddDays(1);

            using (var db = new EOMNotifyEntities())
            {
                var db2 = _contextCRM;
                var resultadosBase = (
                    from t2 in db.EOMNotification_Detail.Where(o =>
                        (string.IsNullOrEmpty(orden) || o.order_number == orden))
                    .OrderByDescending(o => o.fecha_creacion)
                    .Take(1)
                    .DefaultIfEmpty()

                    where t2 != null && t2.item_status_id == "40"

                    from t1 in db.EOMNotification_Header.Where(w =>
                        (w.order_date.HasValue && w.order_date >= fechaIniDate && w.order_date <= fechaFinDate) &&
                        (string.IsNullOrEmpty(orden) || w.orden_number == orden))
                    
                    let t3 = db.EOMNotification_Detail
                        .Where(o => t1.orden_number == o.order_number)
                        .GroupBy(o => o.sku)
                        .Select(g => new
                        {
                            sku = g.Key,
                            total_quantity = g.Sum(x => x.quantity)
                        })
                        .ToList()
                    select new
                    {
                        t1,
                        t2,
                        totalPiezas = t3.Sum(x => x.total_quantity)
                    })
                    .OrderByDescending(x => x.t1.order_date)
                    .ToList();

                var resultadosConTienda = resultadosBase.Select(x =>
                {
                    int? supplierCode = null;
                    if (int.TryParse(x.t2.supplier_name, out int parsed))
                        supplierCode = parsed;

                    var tienda = dbIroute.Tienda.FirstOrDefault(t => t.store_code == supplierCode);

                    return new
                    {
                        x.t1,
                        x.t2,
                        x.totalPiezas,
                        t4 = tienda,
                    };
                }).ToList();


                lista_pickup = resultadosConTienda.Select(x =>
                {
                    float? horasTotal = null;
                    if (x.t1.order_date.HasValue && x.t2?.fecha_creacion.HasValue == true)
                    {
                        TimeSpan diferencia = x.t2.fecha_creacion.Value - x.t1.order_date.Value;
                        horasTotal = (float)diferencia.TotalHours; // Conversión explícita a float
                    }

                    return new ViewModelOrdenes
                    {
                        orden = x.t1.orden_number,
                        fecha_orden = x.t1.order_date,
                        metodo_compra = x.t1.affiliate_externalid == "1198" ? "En linea" : "En tienda",
                        ciudad_compra = x.t4.city,
                        tienda_origen = x.t1.affiliate_externalid + " - " + x.t4.description,
                        tienda_surtido = x.t4.store_code + " - " + x.t4.description,
                        cliente_direccion = x.t4.address1 + ", " + x.t4.address2 + ", " + x.t4.city + ", " + x.t4.zipcode,
                        id_tienda_surtido = x.t2?.supplier_name,
                        cliente_nombre = x.t1.customer_firstname + " " + x.t1.customer_lastname,
                        cliente_telefono = null,
                        cliente_correo = x.t1.customer_email,
                        metodo_pago = null,
                        metodo_entrega = null,
                        piezas = x.totalPiezas,
                        estatus_id = x.t2?.item_status_id,
                        estatus = (
                            x.t2?.item_status_id == "4" ? "Pendiente" :
                            x.t2?.item_status_id == "15" ? "Surtida" :
                            x.t2?.item_status_id == "17" ? "Entregada" :
                            x.t2?.item_status_id == "29" ? "Cancelada" :
                            x.t2?.item_status_description
                        ),
                        tiempo_total = x.t1.order_date.HasValue && x.t2?.fecha_creacion.HasValue == true
                            ? (float)(x.t2.fecha_creacion.Value - x.t1.order_date.Value).TotalHours
                            : (float?)null,
                        total_orden = (decimal?)x.t1.order_total,
                        // tienda_ubicacion = x.t1.Direccion1 + ", " + x.t1.Ciudad + ", " + x.t1.Estado + ", " + x.t1.CodigoPostal
                    };
                }).ToList();

                if (lista_pickup != null)
                {
                    pedidos.AddRange(lista_pickup);
                }
            }

            return pedidos;
        }
    }
}
