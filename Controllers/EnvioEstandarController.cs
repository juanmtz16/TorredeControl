using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Irony.Parsing;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Renci.SshNet.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Runtime.Remoting.Messaging;
using System.Security.Policy;
using System.Text;
//using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.Services.Protocols;
using System.Xml.Serialization;
using TorreControl.Models;
using TorreControl.Models.Carrier;
using TorreControl.Models.EOM;
using TorreControl.OrderServiceWS;
using TorreControl.Services;
using TorreControl.Services.Carriers;
using TorreControl.Services.EOM;
using DataTable = System.Data.DataTable;
using JsonSerializer = System.Text.Json.JsonSerializer;
using Orders = TorreControl.Models.Orders;
using OrderServ = TorreControl.Services;

namespace TorreControl.Controllers
{
    public class EnvioEstandarController : Controller
    {
        public SqlConnection conn = null;
        private readonly string fuseApiHost = WebConfigurationManager.AppSettings["FuseApiHost"].ToString();
        private readonly string basicUser = WebConfigurationManager.AppSettings["BasicUser"].ToString(); // Usuario
        private readonly string basicPassword = WebConfigurationManager.AppSettings["BasicPassword"].ToString(); // Contraseña
        private readonly CRMEntities _contextCRM;
        private readonly iPickEntities _contextiPick;
        private readonly EnvioEstandarService _envioEstandarService;
        private readonly iRouteEntities _iRouteEntities;
        public EnvioEstandarController(CRMEntities cRMEntities, iPickEntities ipickEntities, EnvioEstandarService envioEstandarService, iRouteEntities iRouteEntities)
        {
            _contextCRM = cRMEntities;
            _contextiPick = ipickEntities;
            _envioEstandarService = envioEstandarService;
            _iRouteEntities = iRouteEntities;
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
                        // *** CORRECCIÓN: Inicializa OrderDetails aquí, al inicio del bloque ***
                        orderData.OrderDetails = new OrderDetails();
                        // *** OBTENER TIENDA QUE SURTE DE EOM ***
                        using (var dbEOM = new EOMNotifyEntities())
                        {
                            var eomDetail = await dbEOM.EOMNotification_Detail
                                .Where(w => w.order_number == pedido)
                                .FirstOrDefaultAsync();

                            if (eomDetail != null)
                            {
                                // Asignar el nombre del proveedor si se encuentra
                                orderData.OrderDetails.SupplierName = eomDetail.supplier_name;
                            }
                            else
                            {
                                // Opcional: Asignar un valor por defecto si no se encuentra
                                orderData.OrderDetails.SupplierName = "N/A";
                            }
                        }
                        // *** INICIO DE LA LÓGICA DE DETALLE POR PRODUCTO ***

                        // 1. Obtener todos los detalles del pedido desde EOM una sola vez
                        //    Se necesita un nuevo using para EOMNotifyEntities
                        List<EOMNotification_Detail> eomDetalles;
                        using (var dbEOM = new EOMNotifyEntities())
                        {
                            eomDetalles = await dbEOM.EOMNotification_Detail
                                .Where(d => d.order_number == pedido)
                                .ToListAsync();
                        }

                        // 2. Crear un diccionario para una búsqueda rápida por SKU
                        var eomDetallesPorSku = eomDetalles
                            .GroupBy(d => d.sku)
                            .ToDictionary(g => g.Key, g => g.First());

                        // 🔹 Obtener tienda si supplier_name es un código numérico
                        string tiendaDisplay = "N/A";
                        using (var dbiRoute = new iRouteEntities())
                        {
                            var firstDetail = eomDetalles.FirstOrDefault();
                            if (firstDetail != null)
                            {
                                int storeCode;
                                if (int.TryParse(firstDetail.supplier_name, out storeCode))
                                {
                                    var tienda = await dbiRoute.Tienda
                                        .Where(t => t.store_code == storeCode)
                                        .FirstOrDefaultAsync();

                                    tiendaDisplay = tienda != null
                                        ? $"{tienda.store_code} - {tienda.description}"
                                        : firstDetail.supplier_name;
                                }
                                else
                                {
                                    tiendaDisplay = firstDetail.supplier_name;
                                }
                            }
                        }

                        // *** FIN DE LA LÓGICA DE DETALLE POR PRODUCTO ***
                        // ******************************************

                        var serializer = new XmlSerializer(typeof(Orders));
                        Orders result = new Orders();

                        double order_amount, order_ship, order_tax, order_total;

                        using (TextReader reader = new StringReader(pedidodet.file_xml))
                        {
                            result = (Orders)serializer.Deserialize(reader);
                        }

                        var canalVenta = "";
                        using (var dbiRoute = new iRouteEntities())
                        {
                            var relCanalVentaTienda = dbiRoute.Rel_CanalVentaTienda.ToList();
                            var CanalVentaCatalogo = dbiRoute.CanalVentaCatalogo.ToList();

                            var canalVentaId = relCanalVentaTienda
                                .Where(w => w.tienda_id == Convert.ToInt32(pedidodet.externalAff_id))
                                .Select(w => (int?)w.canal_venta_id) // lo hago nullable para manejar FirstOrDefault
                                .FirstOrDefault() ?? 4;
                            canalVenta = CanalVentaCatalogo
                                .Where(w => w.id == canalVentaId)
                                .Select(w => w.nombreCanal)
                                .FirstOrDefault();
                        }

                        if (result.order.OrderExternalOrderID != null)
                        {
                            orderData.OrderDetails = new OrderDetails();
                            orderData.OrderDetails.OrderExternalOrderID = result.order.OrderExternalOrderID.ToString();
                            DateTime orderDate = DateTime.Parse(result.order.OrderDate);
                            orderData.OrderDetails.OrderDate = orderDate;
                            orderData.OrderDetails.OrderType = result.order.OrderType;
                            orderData.OrderDetails.OrderSalesPerson = canalVenta;
                            orderData.OrderDetails.OrderStatus = result.order.OrderStatusId == "4" ? "Ordered" : string.Empty;
                            //orderData.OrderDetails.PayMethod = 

                            // 🔹 Asignamos el nombre de la tienda
                            orderData.OrderDetails.SupplierName = tiendaDisplay ?? "N/A";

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
                                    ItemTotal = item_total,
                                    ProductSupplier = new ProductSupplier
                                    {
                                        SupplierName = eomDetallesPorSku.ContainsKey(prod.ItemProduct.ProductPartNo)
                                        ? eomDetallesPorSku[prod.ItemProduct.ProductPartNo].supplier_name
                                        : "N/A"
                                    }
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

            // Validar si la orden se encuentra en ipick (RECUPERADAS) ********* Verificar si el pedido comienza con "9" **********
            if (!string.IsNullOrEmpty(pedido) && pedido.StartsWith("9"))
            {
                using (var dbipick = new iPickEntities())
                using (var dbEOM = new EOMNotifyEntities())
                using (var dbiroute = new iRouteEntities())
                {

                    // ********************* Obtener datos de Ipick ***********************
                    var pedidodet = await dbipick.SupplyOrder
                        .Where(w => w.ExternalOrderId.Contains(pedido))
                        .FirstOrDefaultAsync();

                    if (pedidodet == null)
                    {
                        detalle.No_pedido = "Pedido no encontrado";
                        return View();
                    }

                    var pedidoreq = await dbipick.Request
                        .Where(w => w.Id == pedidodet.RequestId)
                        .FirstOrDefaultAsync();

                    // Extraer correo del campo Description
                    string correo = null;
                    if (!string.IsNullOrEmpty(pedidoreq?.Description))
                    {
                        var match = Regex.Match(pedidoreq.Description, @"[\w\.-]+@[\w\.-]+\.\w+");
                        if (match.Success)
                        {
                            correo = match.Value;
                        }
                    }

                    var externalData = await dbipick.ExternalDestination
                        .Where(e => e.ExternalId == correo)
                        .FirstOrDefaultAsync();

                    var totales = await dbipick.SuppliedSheet
                        .Where(e => e.RequestId == pedidodet.RequestId)
                        .FirstOrDefaultAsync();

                    // *********************** Obtener datos de EOM ************************
                    var pedidodetEOM = await dbEOM.EOMNotification_Header
                        .Where(w => w.orden_number == pedido)
                        .OrderByDescending(w => w.fecha_creacion)
                        .FirstOrDefaultAsync();

                    var eomdetail = await dbEOM.EOMNotification_Detail
                        .Where(w => w.order_number == pedido)
                        .OrderByDescending(w => w.fecha_creacion)
                        .FirstOrDefaultAsync();

                    if (pedidodetEOM == null)
                    {
                        detalle.No_pedido = "Pedido no encontrado";
                        return View();
                    }

                    // PRODUCTOS
                    var detalles = await dbEOM.EOMNotification_Detail
                        .Where(d => d.order_number == pedido)
                        .OrderByDescending(w => w.fecha_creacion)
                        .ToListAsync();

                    // Agrupar por SKU para evitar repetidos
                    var articulosUnicos = detalles
                        .GroupBy(d => d.sku)
                        .Select(g => g.First()) // Solo tomar uno por SKU
                        .ToList();

                    // *********************** Obtener datos de Iroute ************************
                    // Obtener todos los SKUs únicos
                    var skus = articulosUnicos.Select(a => a.sku).ToList();

                    // Obtener productos desde Iroute.Producto
                    var productos = await dbiroute.Producto
                        .Where(p => skus.Contains(p.sku))
                        .ToDictionaryAsync(p => p.sku, p => p.description);

                    // Obtener tienda de manera segura usando int.TryParse
                    Tienda tienda = null;
                    int storeCode;
                    if (int.TryParse(eomdetail.supplier_name, out storeCode))
                    {
                        tienda = await dbiroute.Tienda
                            .Where(t => t.store_code == storeCode)
                            .FirstOrDefaultAsync();
                    }

                    var relCanalVentaTienda = dbiroute.Rel_CanalVentaTienda.ToList();
                    var CanalVentaCatalogo = dbiroute.CanalVentaCatalogo.ToList();

                    //var canalVentaId = relCanalVentaTienda
                    //    .Where(w => w.tienda_id == Convert.ToInt32(pedidoreq.OrderSourceId))
                    //    .Select(w => (int?)w.canal_venta_id) // lo hago nullable para manejar FirstOrDefault
                    //    .FirstOrDefault() ?? 4;
                    var canalVenta = CanalVentaCatalogo
                        .Where(w => w.id == totales.SalesChannel)
                        .Select(w => w.nombreCanal)
                        .FirstOrDefault();

                    string tiendaDisplay = tienda != null
                    ? $"{tienda.store_code} - {tienda.description}"
                    : eomdetail.supplier_name;

                    orderData.OrderDetails = new OrderDetails
                    {
                        OrderExternalOrderID = pedido,
                        OrderDate = (DateTime)pedidodetEOM.order_date,
                        OrderType = pedidodetEOM.order_type,
                        SupplierName = tiendaDisplay,
                        OrderSalesPerson = canalVenta,
                        OrderStatus = pedidodetEOM.OrderStatus
                    };

                    orderData.OrderShipping = new OrderShipping
                    {
                        OrderContact = pedidodetEOM.customer_firstname + " " + pedidodetEOM.customer_lastname,
                        OrderShippingAddress1 = externalData.Street + " " + externalData.Number,
                        OrderShippingAddress2 = externalData.Suburb,
                        OrderShippingCity = externalData.City,
                        OrderShippingStateProvince = externalData.State,
                        OrderShippingZip = externalData.PostalCode,
                        OrderShippingPhone = externalData.Phone
                    };

                    orderData.OrderCustomer = new OrderCustomer2
                    {
                        CustomerFirstName = pedidodetEOM.customer_firstname,
                        CustomerLastName = pedidodetEOM.customer_lastname,
                        CustomerEmail = pedidodetEOM.customer_email
                    };

                    orderData.OrderSupplierEvents = new List<OrderSupplierEvent>
                        {
                            new OrderSupplierEvent
                            {
                                EventDesc1 = "Orden Recuperada",
                                EventDate = pedidodet.CreatedDate?.ToString("yyyy-MM-ddTHH:mm:ss") ?? DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")
                            }
                        };
                    // Obtener historial de eventos del SP getEOMSupplyHistory
                    var lista_track = dbipick.getEOMSupplyHistory(pedido).ToList();

                    if (lista_track != null && lista_track.Count > 0)
                    {
                        foreach (var item in lista_track)
                        {
                            orderData.OrderSupplierEvents.Add(new OrderSupplierEvent
                            {
                                EventDesc1 = item.EventDesc,
                                EventDesc2 = item.EventDesc2,
                                EventCode = item.CodeEvent,
                                EventDate = item.fecha_reg?.ToString("yyyy-MM-ddTHH:mm:ss")
                            });
                        }
                    }
                    ;

                    orderData.OrderItems = articulosUnicos.Select(d => new OrderItem
                    {
                        ProductPartNo = d.sku,
                        ProductCode = productos.ContainsKey(d.sku)
                        ? $"{productos[d.sku]}"
                        : d.sku, // Si no se encuentra, muestra solo el SKU
                        ItemQuantity = d.quantity,
                        ItemPrice = (decimal)d.item_price,
                        ItemTotal = (decimal)d.item_total,
                        ItemStatus = d.item_status_description,
                        ProductSupplier = new ProductSupplier
                        {
                            SupplierName = d.supplier_name // <-- aquí asignas el nombre del proveedor desde EOMNotification_Detail
                        }
                    }).ToList();

                    orderData.OrderTotals = new OrderTotals
                    {
                        OrderAmountSubTotal = (decimal)totales.Subtotal,
                        OrderAmountTax = (decimal)totales.IVA,
                        OrderAmountShipping = (decimal)totales.ShippingCosts,
                        OrderDiscountDetailsTotal = (decimal)totales.Discount,
                        OrderAmountTotal = (decimal)totales.Total,
                    };

                    return View(orderData);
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

                var canalVenta = "";
                using (var dbiRoute = new iRouteEntities())
                {
                    var relCanalVentaTienda = dbiRoute.Rel_CanalVentaTienda.ToList();
                    var CanalVentaCatalogo = dbiRoute.CanalVentaCatalogo.ToList();

                    var canalVentaId = relCanalVentaTienda
                        .Where(w => w.tienda_id == Convert.ToInt32(pedidodet.affiliate_externalid))
                        .Select(w => (int?)w.canal_venta_id) // lo hago nullable para manejar FirstOrDefault
                        .FirstOrDefault() ?? 4;
                    canalVenta = CanalVentaCatalogo
                        .Where(w => w.id == canalVentaId)
                        .Select(w => w.nombreCanal)
                        .FirstOrDefault();
                }

                detalle.Email = pedidodet.customer_email;

                var url = $"{fuseApiHost}/cxf/clickandcollect/orders/api/v1/order?orderNumber={pedido}&email={pedidodet.customer_email}";

                if (!_httpClient.DefaultRequestHeaders.Contains("Authorization"))
                {
                    var byteArray = Convert.ToBase64String(ASCIIEncoding.ASCII.GetBytes(string.Format("{0}:{1}", basicUser, basicPassword)));
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Basic", byteArray);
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
                    orderData.OrderDetails.OrderSalesPerson = canalVenta;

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
            // Forzar el uso de TLS 1.2
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

            var client = new HttpClient();
            var token = WebConfigurationManager.AppSettings["GNC_REST_Token"].ToString();

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var urlOrder = WebConfigurationManager.AppSettings["GNC_REST"].ToString();
                var url = $"{urlOrder}/{pedido}";
                var response = await client.GetAsync(url);

                var jsonResponse = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return Json(new
                    {
                        encontrado = false,
                        errorHttp = (int)response.StatusCode,
                        mensaje = $"Error en respuesta HTTP: {response.ReasonPhrase}",
                        detalle = jsonResponse
                    }, JsonRequestBehavior.AllowGet);
                }

                JObject jsonData;
                try
                {
                    jsonData = JObject.Parse(jsonResponse);
                }
                catch (JsonReaderException jsonEx)
                {
                    return Json(new
                    {
                        encontrado = false,
                        mensaje = "Error al parsear JSON",
                        detalle = jsonEx.Message,
                        raw = jsonResponse
                    }, JsonRequestBehavior.AllowGet);
                }

                VMOrderMagento model;
                try
                {
                    model = JsonConvert.DeserializeObject<VMOrderMagento>(jsonResponse);
                }
                catch (Exception deserializationEx)
                {
                    return Json(new
                    {
                        encontrado = false,
                        mensaje = "Error al deserializar a VMOrderMagento",
                        detalle = deserializationEx.Message,
                        raw = jsonResponse
                    }, JsonRequestBehavior.AllowGet);
                }

                var status = jsonData["status"]?.ToString()?.ToLowerInvariant();

                if (string.IsNullOrWhiteSpace(status))
                {
                    return Json(new { encontrado = false, mensaje = "Estado vacío o no encontrado" }, JsonRequestBehavior.AllowGet);
                }

                return Json(new
                {
                    encontrado = true,
                    status = status,
                    datos = model
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    encontrado = false,
                    mensaje = "Excepción general atrapada",
                    detalle = ex.Message + " " + ex.InnerException,
                    stacktrace = ex.StackTrace
                }, JsonRequestBehavior.AllowGet);
            }
        }


        public async Task<ActionResult> ConsultaPedidosMag(string pedido)
        {
            var client = new HttpClient();
            var token = WebConfigurationManager.AppSettings["GNC_REST_Token"].ToString();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var urlOrder = WebConfigurationManager.AppSettings["GNC_REST"].ToString();
            var response = await client.GetAsync($"{urlOrder}/{pedido}");

            if (!response.IsSuccessStatusCode)
            {
                return View("ErrorConsulta");
            }

            var jsonResponse = await response.Content.ReadAsStringAsync();
            var model = JsonConvert.DeserializeObject<VMOrderMagento>(jsonResponse);

            var db = new iRouteEntities();
            var store_id = db.PedidoHeader_Alterno.Where(w => w.no_pedido == pedido).Select(w => w.externalAff_id).FirstOrDefault();
            var canal_venta_id = db.Rel_CanalVentaTienda.Where(w => w.tienda_id == store_id).Select(w => (int?)w.canal_venta_id).FirstOrDefault() ?? 4;
            var nombre_canal = db.CanalVentaCatalogo.Where(w => (w.id == canal_venta_id)).Select(w => w.nombreCanal).FirstOrDefault();

            //model.canal_venta = nombre_canal;
            ViewBag.CanalVenta = nombre_canal;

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
                vlEstatus.Add(new SelectListItem
                {
                    Value = "9",
                    Text = "Conversion"
                });
                ViewData["Estatus"] = vlEstatus;
            }

            using (var db = new iRouteEntities())
            {
                var vlMetodoCompra = new List<SelectListItem>();
                vlMetodoCompra.Add(new SelectListItem { Value = "", Text = "Todos" });
                var lista_canal = db.CanalVentaCatalogo.ToList();
                foreach (var item in lista_canal)
                {
                    vlMetodoCompra.Add(new SelectListItem { Value = item.nombreCanal, Text = item.nombreCanal });
                }
                ViewData["MetodosCompra"] = vlMetodoCompra;
            }

            ViewBag.FechaIni = fechaIni.ToString("yyyy-MM-dd");
            ViewBag.FechaFin = fechaFin.ToString("yyyy-MM-dd");
            ViewBag.op = 0;

            // Retornar vista vacía - los datos se cargarán via AJAX
            return View(new List<ViewModelOrdenes>());
        }

        //public ActionResult ConsultaOrdenesRefresh(string orden, DateTime prmFechaIni, DateTime prmFechaFin, string sel_estatus, string sel_metodo)
        //{
        //    if (HttpContext.Session["Usuario_ID"] == null)
        //    {
        //        Session.Clear();   // Elimina todos los valores de la sesión
        //        Session.Abandon(); // Finaliza la sesión actual

        //        Response.Redirect(Url.Action("LogIn", "Home"));
        //    }

        //    DateTime fechaIni = new DateTime();
        //    DateTime fechaFin = new DateTime();
        //    if (prmFechaIni != null && prmFechaFin != null)
        //    {
        //        fechaFin = Convert.ToDateTime(prmFechaFin).Date.AddDays(1);
        //        fechaIni = Convert.ToDateTime(prmFechaIni).Date;
        //    }
        //    else
        //    {
        //        fechaFin = DateTime.Today.AddDays(1);
        //        fechaIni = fechaFin.AddDays(-1);
        //    }
        //    orden = String.IsNullOrEmpty(orden) ? null : orden;
        //    sel_metodo = String.IsNullOrEmpty(sel_metodo) ? "all" : sel_metodo;
        //    int? sel_estatus_int = sel_estatus == "all" ? (int?)null : Int32.Parse(sel_estatus);


        //    using (var db = new iPickEntities())
        //    {
        //        var vlEstatus = new List<SelectListItem>();
        //        vlEstatus.Add(new SelectListItem { Value = "all", Text = "Todos" });
        //        var lista_estatus = db.EstatusGNC.ToList();
        //        foreach (var item in lista_estatus)
        //        {
        //            vlEstatus.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.estatus_gnc });
        //        }

        //    }

        //    List<PedidoHeader> pedidos = new List<PedidoHeader>();
        //    List<ViewModelOrdenes> headers = new List<ViewModelOrdenes>();

        //    try
        //    {
        //        if (sel_metodo == "all" || sel_metodo == "shipping")
        //        {
        //            //consulta pedidos Estandar-Shipping
        //            using (var db = new iPickEntities())
        //            {
        //                //var vlEstatus = db.EstatusGNC.Select
        //                //    (x => new SelectListItem { Value = x.Id.ToString(), Text = x.estatus_gnc }).ToList();
        //                //ViewData["Estatus"] = vlEstatus;


        //                var lista_pedidos_ipick = db.SpOrdersDetail_Estandar(fechaIni.ToString("s"), fechaFin.ToString("s"), orden, sel_estatus_int.ToString()).ToList();

        //                if (lista_pedidos_ipick != null)
        //                {
        //                    foreach (var item in lista_pedidos_ipick)
        //                    {
        //                        var pedido = new ViewModelOrdenes();
        //                        pedido.requestId = item.RequestId;
        //                        pedido.orden = item.orden.ToString();
        //                        pedido.fecha_orden = String.IsNullOrEmpty(item.fecha_orden.ToString()) ? null : (DateTime?)item.fecha_orden;
        //                        pedido.metodo_compra = item.metodo_entrega.ToString();
        //                        pedido.ciudad_compra = item.ciudad_compra.ToString();
        //                        pedido.cliente_nombre = item.cliente_nombre.ToString();
        //                        pedido.cliente_correo = item.cliente_correo.ToString();
        //                        pedido.cliente_telefono = item.cliente_telefono.ToString();
        //                        pedido.cliente_direccion = item.cliente_direccion.ToString();
        //                        pedido.piezas = (int?)item.piezas;
        //                        pedido.fecha_recolectada = String.IsNullOrEmpty(item.fecha_recolectada.ToString()) ? null : (DateTime?)item.fecha_recolectada;
        //                        pedido.metodo_entrega = item.metodo_entrega.ToString();
        //                        pedido.numero_guia = item.numero_guia is null ? string.Empty : item.numero_guia.ToString();
        //                        pedido.fecha_entrega = String.IsNullOrEmpty(item.fecha_entrega.ToString()) ? null : (DateTime?)item.fecha_entrega;
        //                        //estatus_carrier = item.estatus_gnc.ToString(),
        //                        pedido.estatus = item.estatus_gnc.ToString();
        //                        pedido.total_orden = (decimal?)Convert.ToDecimal(String.Format("{0:0.00}", item.total_orden));
        //                        pedido.tienda_origen = item.tienda_origen.ToString();
        //                        pedido.tienda_surtido = item.tienda_surtido.ToString();
        //                        // RequestId--> 18
        //                        pedido.paqueteria = String.IsNullOrEmpty(item.paqueteria) ? string.Empty : item.paqueteria.ToString();
        //                        pedido.metodo_pago = (string)item.metodo_pago;
        //                        ////t1_orden = dr.GetValue(21).ToString(),
        //                        pedido.tiempo_preparacion = (float)(Convert.ToDouble(String.Format("{0:0.00}",
        //                                (String.IsNullOrEmpty(item.TO2_surtido.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO2_surtido.ToString()))
        //                                + (String.IsNullOrEmpty(item.TO3_generacion_guia.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO3_generacion_guia.ToString()))
        //                                )));
        //                        pedido.tiempo_recoleccion = (float)(Convert.ToDouble(String.Format("{0:0.00}",
        //                            String.IsNullOrEmpty(item.T4_Tiempo_de_recoleccion.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T4_Tiempo_de_recoleccion.ToString()))));
        //                        pedido.tiempo_transito = (float)(Convert.ToDouble(String.Format("{0:0.00}", String.IsNullOrEmpty(item.T5_Tiempo_de_tránsito.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T5_Tiempo_de_tránsito.ToString()))));
        //                        pedido.sla_promesa = item.entregados_a_tiempo_gnc.ToString();
        //                        //orden_perfecta = dr.GetValue(28).ToString(),
        //                        pedido.tiempo_total = (float)(Convert.ToDouble(String.Format("{0:0.00}", String.IsNullOrEmpty(item.Tiempo_Real.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.Tiempo_Real.ToString()))));
        //                        pedido.id_tienda_surtido = item.id_tienda_surtido;
        //                        headers.Add(pedido);
        //                    }
        //                }

        //            }
        //        }

        //        if (sel_metodo == "all" || sel_metodo == "express")
        //        {
        //            //consulta pedidos Express
        //            using (var db = new iRouteEntities())
        //            {
        //                var lista_pedidos_iroute = db.spOrdersDetail_Express(fechaIni.ToString("s"), fechaFin.ToString("s"), orden, sel_estatus_int).ToList();

        //                if (lista_pedidos_iroute != null)
        //                {
        //                    foreach (var item in lista_pedidos_iroute)
        //                    {
        //                        var pedido = new ViewModelOrdenes();

        //                        pedido.orden = item.orden.ToString();
        //                        pedido.fecha_orden = String.IsNullOrEmpty(item.fecha_orden.ToString()) ? null : (DateTime?)item.fecha_orden;
        //                        pedido.metodo_compra = item.metodo_entrega.ToString();
        //                        pedido.ciudad_compra = item.ciudad_compra.ToString();
        //                        pedido.cliente_nombre = item.cliente_nombre.ToString();
        //                        pedido.cliente_correo = item.cliente_correo.ToString();
        //                        pedido.cliente_telefono = item.cliente_telefono.ToString();
        //                        pedido.cliente_direccion = item.cliente_direccion.ToString();
        //                        pedido.piezas = (int?)item.piezas;
        //                        pedido.fecha_recolectada = String.IsNullOrEmpty(item.fecha_recolectada.ToString()) ? null : (DateTime?)item.fecha_recolectada;
        //                        pedido.metodo_entrega = item.metodo_entrega.ToString();
        //                        pedido.numero_guia = item.numero_guia is null ? string.Empty : item.numero_guia.ToString();
        //                        pedido.fecha_entrega = String.IsNullOrEmpty(item.fecha_entrega.ToString()) ? null : (DateTime?)item.fecha_entrega;
        //                        //estatus_carrier = item.estatus_gnc.ToString(),
        //                        pedido.estatus = item.estatus_gnc.ToString();
        //                        pedido.total_orden = (decimal?)item.total_orden;
        //                        pedido.tienda_origen = item.tienda_origen.ToString();
        //                        pedido.tienda_surtido = item.tienda_surtido.ToString();
        //                        // RequestId--> 18
        //                        pedido.paqueteria = String.IsNullOrEmpty(item.paqueteria) ? string.Empty : item.paqueteria.ToString();
        //                        pedido.metodo_pago = (string)item.metodo_pago;
        //                        ////t1_orden = dr.GetValue(21).ToString(),
        //                        pedido.tiempo_preparacion = (float)((String.IsNullOrEmpty(item.TO2_Tiempo_de_procesamiento_surtido.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO2_Tiempo_de_procesamiento_surtido.ToString()))
        //                        + (String.IsNullOrEmpty(item.TO3_Tiempo_de_generacion_de_guia.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO3_Tiempo_de_generacion_de_guia.ToString())));
        //                        pedido.tiempo_recoleccion = (float)(String.IsNullOrEmpty(item.T4_Tiempo_de_recoleccion.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T4_Tiempo_de_recoleccion.ToString()));
        //                        pedido.tiempo_transito = (float)(String.IsNullOrEmpty(item.T5_Tiempo_de_tránsito.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T5_Tiempo_de_tránsito.ToString()));
        //                        pedido.sla_promesa = item.entregados_a_tiempo_gnc.ToString();
        //                        //orden_perfecta = dr.GetValue(28).ToString(),
        //                        pedido.tiempo_total = (float)(String.IsNullOrEmpty(item.Tiempo_Real.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.Tiempo_Real.ToString()));
        //                        pedido.id_tienda_surtido = item.id_tienda_surtido.ToString();
        //                        headers.Add(pedido);
        //                    }
        //                }
        //            }
        //        }

        //        if (sel_metodo == "all" || sel_metodo == "pickup")
        //        {

        //            // Relacionar estatus 
        //            var estatus_selecionados = sel_estatus.Split(',');
        //            var temp = new List<string>();
        //            var estatus = string.Empty;

        //            foreach (var a in estatus_selecionados)
        //            {
        //                if (a.Contains("1"))
        //                {
        //                    temp.Add("4");
        //                }
        //                else if (a.Contains("2"))
        //                {
        //                    temp.Add("15");
        //                }
        //                else if (a.Contains("5"))
        //                {
        //                    temp.Add("17");
        //                }
        //                else if (a.Contains("6"))
        //                {
        //                    temp.Add("29");
        //                }
        //                else if (a.Contains("all"))
        //                {
        //                    temp.Add("all");
        //                }
        //            }


        //            //consulta pedidos Pickup
        //            using (var db = new EOMNotifyEntities())
        //            {
        //                using (var dbiRoute = new iRouteEntities())
        //                {
        //                    List<EOMNotification_HeaderPickUp> lista_pedidos_pickup = new List<EOMNotification_HeaderPickUp>();
        //                    List<ViewModelOrdenes> lista_pickup = new List<ViewModelOrdenes>();

        //                    if (orden != null)
        //                    {
        //                        //lista_pedidos_pickup = db.EOMNotification_HeaderPickUp.Where(w => (w.OrderDate >= fechaIni && w.OrderDate <= fechaFin) && w.MetodoEntrega == "pickup" && w.OrderNumber == orden).ToList();

        //                        lista_pickup = (from t1 in db.EOMNotification_HeaderPickUp.Where(w => (w.OrderDate >= fechaIni && w.OrderDate <= fechaFin) && w.MetodoEntrega == "pickup" && w.OrderNumber == orden)
        //                                        from t2 in db.EOMNotification_Detail.Where(o => t1.OrderNumber == o.order_number).OrderByDescending(o => o.fecha_creacion).Take(1).DefaultIfEmpty()
        //                                        select new ViewModelOrdenes
        //                                        {
        //                                            orden = t1.OrderNumber,
        //                                            fecha_orden = t1.OrderDate,
        //                                            metodo_compra = t1.MetodoCompra,
        //                                            ciudad_compra = t1.Ciudad,
        //                                            tienda_origen = t1.Tienda,
        //                                            tienda_surtido = t2.supplier_name,
        //                                            id_tienda_surtido = t2.supplier_name,
        //                                            cliente_nombre = t1.NombreCliente + " " + t1.ApellidoCliente,
        //                                            cliente_direccion = null,
        //                                            cliente_telefono = t1.TelefonoCliente,
        //                                            cliente_correo = t1.CorreoCliente,
        //                                            metodo_pago = t1.MetodoPago,
        //                                            metodo_entrega = t1.MetodoEntrega,
        //                                            piezas = t1.TotalPiezas,
        //                                            estatus_id = t2.item_status_id,
        //                                            estatus = (
        //                                            t2.item_status_id == "4" ? "Pendiente" :
        //                                            t2.item_status_id == "15" ? "Surtida" :
        //                                            t2.item_status_id == "17" ? "Entregada" :
        //                                            t2.item_status_id == "29" ? "Cancelada" : t2.item_status_description
        //                                            ),
        //                                            total_orden = t1.TotalOrden
        //                                        }).ToList();

        //                        if (temp.Contains("all") == false)
        //                        {
        //                            lista_pickup = lista_pickup.Where(w => temp.Contains(w.estatus_id)).ToList();
        //                        }
        //                    }
        //                    else
        //                    {
        //                        //lista_pedidos_pickup = db.EOMNotification_HeaderPickUp.Where(w => (w.OrderDate >= fechaIni && w.OrderDate <= fechaFin) && w.MetodoEntrega == "pickup").ToList();
        //                        lista_pickup = (from t1 in db.EOMNotification_HeaderPickUp.Where(w => (w.OrderDate >= fechaIni && w.OrderDate <= fechaFin) && w.MetodoEntrega == "pickup")
        //                                        from t2 in db.EOMNotification_Detail.Where(o => t1.OrderNumber == o.order_number).OrderByDescending(o => o.fecha_creacion).Take(1).DefaultIfEmpty()
        //                                        select new ViewModelOrdenes
        //                                        {
        //                                            orden = t1.OrderNumber,
        //                                            fecha_orden = t1.OrderDate,
        //                                            metodo_compra = t1.MetodoCompra,
        //                                            ciudad_compra = t1.Ciudad,
        //                                            tienda_origen = t1.Tienda,
        //                                            tienda_surtido = t2.supplier_name,
        //                                            id_tienda_surtido = t2.supplier_name,
        //                                            cliente_nombre = t1.NombreCliente + " " + t1.ApellidoCliente,
        //                                            cliente_direccion = null,
        //                                            cliente_telefono = t1.TelefonoCliente,
        //                                            cliente_correo = t1.CorreoCliente,
        //                                            metodo_pago = t1.MetodoPago,
        //                                            metodo_entrega = t1.MetodoEntrega,
        //                                            piezas = t1.TotalPiezas,
        //                                            estatus_id = t2.item_status_id,
        //                                            estatus = (
        //                                            t2.item_status_id == "4" ? "Pendiente" :
        //                                            t2.item_status_id == "15" ? "Surtida" :
        //                                            t2.item_status_id == "17" ? "Entregada" :
        //                                            t2.item_status_id == "29" ? "Cancelada" : t2.item_status_description
        //                                            ),
        //                                            total_orden = t1.TotalOrden
        //                                        }).ToList();

        //                        if (temp.Contains("all") == false)
        //                        {
        //                            lista_pickup = lista_pickup.Where(w => temp.Contains(w.estatus_id)).ToList();
        //                        }

        //                    }

        //                    //var lista_ids_remover = new  List<int>();
        //                    //var lista_pedidos_pickup_filtrada = List<EOMNotification_HeaderPickUp>();
        //                    //foreach (var item in lista_pedidos_pickup) {
        //                    //    var ob_estatus = db.EOMNotification_Detail.OrderByDescending(o => o.fecha_creacion).Where(w => w.order_number == item.OrderNumber).FirstOrDefault();

        //                    //    if (temp.Contains("all") == true)
        //                    //    {
        //                    //        if (ob_estatus != null)
        //                    //        {
        //                    //            if (ob_estatus.item_status_id == "4")
        //                    //            {
        //                    //                estatus = "Pendiente";
        //                    //            }
        //                    //            else if (ob_estatus.item_status_id == "15")
        //                    //            {
        //                    //                estatus = "Surtida";
        //                    //            }
        //                    //            else if (ob_estatus.item_status_id == "17")
        //                    //            {
        //                    //                estatus = "Entregada";
        //                    //            }
        //                    //            else if (ob_estatus.item_status_id == "29")
        //                    //            {
        //                    //                estatus = "Cancelada";
        //                    //            }
        //                    //            else
        //                    //            {
        //                    //                estatus = ob_estatus.item_status_description;
        //                    //            }
        //                    //        }
        //                    //        else {
        //                    //            estatus = "Pendiente";
        //                    //        }  
        //                    //    }
        //                    //    else {
        //                    //        if (ob_estatus == null)
        //                    //        {
        //                    //            estatus = "Pendiente";
        //                    //            if (temp.Contains("4") == false)
        //                    //            {
        //                    //                lista_ids_remover.Add(item.Id);
        //                    //            }
        //                    //            else {
        //                    //                item.Estatus = estatus;
        //                    //            }
        //                    //        }
        //                    //        else { 
        //                    //            if (temp.Contains(ob_estatus.item_status_id) == true)
        //                    //            {

        //                    //                if (ob_estatus.item_status_id == "4")
        //                    //                {
        //                    //                    estatus = "Pendiente";
        //                    //                }
        //                    //                else if (ob_estatus.item_status_id == "15")
        //                    //                {
        //                    //                    estatus = "Surtida";
        //                    //                }
        //                    //                else if (ob_estatus.item_status_id == "17")
        //                    //                {
        //                    //                    estatus = "Entregada";
        //                    //                }
        //                    //                else if (ob_estatus.item_status_id == "29")
        //                    //                {
        //                    //                    estatus = "Cancelada";
        //                    //                }
        //                    //                else
        //                    //                {
        //                    //                    estatus = ob_estatus.item_status_description;
        //                    //                }
        //                    //                //item.Estatus = estatus;
        //                    //            }
        //                    //            else {
        //                    //                // lista_pedidos_pickup.Remove(item);
        //                    //                lista_ids_remover.Add(item.Id);
        //                    //            }
        //                    //        }

        //                    //    }
        //                    //    item.Estatus = estatus;
        //                    //}
        //                    //lista_pedidos_pickup.RemoveAll(x => lista_ids_remover.Contains(x.Id));


        //                    if (lista_pickup != null)
        //                    {
        //                        headers.AddRange(lista_pickup);
        //                        //foreach (var item in lista_pedidos_pickup)
        //                        //{
        //                        //    var pedido = new ViewModelOrdenes();

        //                        //    //identificar estatus 
        //                        //    //var lista_estatus = db.EOMNotification_Detail.Where(w => w.order_number == item.OrderNumber).ToList();
        //                        //    //var ob_estatus = lista_estatus.OrderByDescending(o => o.fecha_creacion).FirstOrDefault();
        //                        //    //var estatus = string.Empty;

        //                        //    //if (ob_estatus != null)
        //                        //    //{
        //                        //    //    if (ob_estatus.item_status_id == "4")
        //                        //    //    {
        //                        //    //        estatus = "Pendiente";
        //                        //    //    }
        //                        //    //    else if (ob_estatus.item_status_id == "15")
        //                        //    //    {
        //                        //    //        estatus = "Surtida";
        //                        //    //    }
        //                        //    //    else if (ob_estatus.item_status_id == "17")
        //                        //    //    {
        //                        //    //        estatus = "Entregada";
        //                        //    //    }
        //                        //    //    else if (ob_estatus.item_status_id == "29")
        //                        //    //    {
        //                        //    //        estatus = "Cancelada";
        //                        //    //    }
        //                        //    //    else
        //                        //    //    {
        //                        //    //        estatus = ob_estatus.item_status_description;
        //                        //    //    }
        //                        //    //}

        //                        //    pedido.orden = item.OrderNumber.ToString();
        //                        //    pedido.fecha_orden = String.IsNullOrEmpty(item.OrderDate.ToString()) ? null : item.OrderDate;
        //                        //    pedido.metodo_compra = item.MetodoCompra.ToString();
        //                        //    pedido.ciudad_compra = item.Ciudad.ToString();
        //                        //    pedido.cliente_nombre = String.Format("{0} {1}", item.NombreCliente, item.ApellidoCliente);
        //                        //    pedido.cliente_correo = item.CorreoCliente.ToString();
        //                        //    pedido.cliente_telefono = item.TelefonoCliente.ToString();
        //                        //    pedido.cliente_direccion = null; //item.cliente_direccion.ToString();
        //                        //    pedido.piezas = (int?)item.TotalPiezas;
        //                        //    pedido.fecha_recolectada = null; // String.IsNullOrEmpty(item.fecha_recolectada.ToString()) ? null : item.fecha_recolectada;
        //                        //    pedido.metodo_entrega = item.MetodoEntrega.ToString();
        //                        //    pedido.numero_guia = null; //item.numero_guia is null ? string.Empty : item.numero_guia.ToString();
        //                        //    pedido.fecha_entrega = null; //String.IsNullOrEmpty(item.fecha_entrega.ToString()) ? null : item.fecha_entrega;
        //                        //    pedido.estatus = item.Estatus;
        //                        //    pedido.total_orden = (decimal?)item.TotalOrden;
        //                        //    var id_tienda_origen= Int32.Parse(item.TiendaId);
        //                        //    pedido.tienda_origen = dbiRoute.Tienda.Where(w=>w.store_code == id_tienda_origen).Select(s=> s.description).FirstOrDefault();
        //                        //    var id_tienda = Convert.ToInt32(db.EOMNotification_Detail.Where(iw => iw.order_number == item.OrderNumber.ToString() && iw.supplier_name != string.Empty).OrderByDescending(o => o.fecha_creacion).Select(ins => ins.supplier_name).FirstOrDefault());
        //                        //    pedido.tienda_surtido = dbiRoute.Tienda.Where(w => w.store_code == id_tienda).Select(s => s.description).FirstOrDefault();  //item.affiliate_externalid.ToString();                                                                                                                                                                                             // RequestId--> 18
        //                        //    pedido.paqueteria = null; //String.IsNullOrEmpty(item.paqueteria) ? string.Empty : item.paqueteria.ToString();
        //                        //    pedido.metodo_pago = (string)item.MetodoPago;
        //                        //    pedido.tiempo_preparacion = null;//(float)((String.IsNullOrEmpty(item.TO2_Tiempo_de_procesamiento_surtido.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO2_Tiempo_de_procesamiento_surtido.ToString()))                // + (String.IsNullOrEmpty(item.TO3_Tiempo_de_generacion_de_guia.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO3_Tiempo_de_generacion_de_guia.ToString())));
        //                        //    pedido.tiempo_recoleccion = null; //(float)(String.IsNullOrEmpty(item.T4_Tiempo_de_recoleccion.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T4_Tiempo_de_recoleccion.ToString()));
        //                        //    pedido.tiempo_transito = null; //(float)(String.IsNullOrEmpty(item.T5_Tiempo_de_tránsito.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T5_Tiempo_de_tránsito.ToString()));
        //                        //    pedido.sla_promesa = null;//item.entregados_a_tiempo_gnc.ToString();
        //                        //    pedido.tiempo_total = null; //(float)(String.IsNullOrEmpty(item.Tiempo_Real.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.Tiempo_Real.ToString()));
        //                        //    pedido.id_tienda_surtido = db.EOMNotification_Detail.Where(w => w.order_number == item.OrderNumber.ToString()).Select(s => s.supplier_name).FirstOrDefault(); // item.id_tienda_surtido.ToString();
        //                        //    headers.Add(pedido);
        //                        //}
        //                    }
        //                }
        //            }

        //        }
        //    }
        //    catch (Exception)
        //    {
        //        return View(headers);
        //    }

        //    TempData["ordenes_result"] = JsonConvert.SerializeObject(headers);
        //    ViewBag.FechaIni = "" + fechaIni.Year.ToString() + "-" + fechaIni.Month.ToString("D2") + "-" + fechaIni.Day.ToString("D2");
        //    ViewBag.FechaFin = "" + fechaFin.Year.ToString() + "-" + fechaFin.Month.ToString("D2") + "-" + fechaFin.Day.ToString("D2");

        //    return View(headers);
        //}

        public async Task<ActionResult> ConsultaOrdenDetalle(ViewModelOrdenes Result)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
            {
                Session.Clear();   // Elimina todos los valores de la sesión
                Session.Abandon(); // Finaliza la sesión actual

                Response.Redirect(Url.Action("LogIn", "Home"));
            }
            try
            {
                DateTime fechaOrdenActual = Convert.ToDateTime(Result.fecha_orden);
                var jsonResult = await this.ObtenerOrdenes(Result.orden, fechaOrdenActual, fechaOrdenActual, "all", "all", "", true);
                dynamic jsonData = jsonResult.Data;
                ViewModelOrdenes modelo = new ViewModelOrdenes();
                if (jsonData.success)
                {
                    var ordenes = ((IEnumerable<dynamic>)jsonData.data).ToList();
                    if (ordenes.Count > 0)
                    {
                        // Obtener el primer (y único) registro
                        var ordenDetalle = ordenes.First();

                        // Crear el modelo con los datos obtenidos
                        modelo = new ViewModelOrdenes
                        {
                            requestId = ordenDetalle.requestId,
                            orden = ordenDetalle.orden,
                            metodo_compra = ordenDetalle.metodo_compra,
                            ciudad_compra = ordenDetalle.ciudad_compra,
                            cliente_nombre = ordenDetalle.cliente_nombre,
                            cliente_correo = ordenDetalle.cliente_correo,
                            cliente_telefono = ordenDetalle.cliente_telefono,
                            cliente_direccion = ordenDetalle.cliente_direccion,
                            piezas = ordenDetalle.piezas,
                            id_tienda_surtido = ordenDetalle.id_tienda_surtido,
                            desc_tienda_surtido = ordenDetalle.desc_tienda_surtido,
                            metodo_entrega = ordenDetalle.metodo_entrega,
                            numero_guia = ordenDetalle.numero_guia,
                            tiempo_preparacion = ordenDetalle.tiempo_preparacion,
                            tiempo_recoleccion = ordenDetalle.tiempo_recoleccion,
                            tiempo_transito = ordenDetalle.tiempo_transito,
                            tiempo_total = ordenDetalle.tiempo_total,
                            total_orden = ordenDetalle.total_orden,
                            metodo_pago = ordenDetalle.metodo_pago,
                            desc_carrier = ordenDetalle.desc_carrier,
                            estatus = ordenDetalle.estatus,
                            estatus_recoleccion = ordenDetalle.estatus_recoleccion,
                            estatus_carrier = ordenDetalle.estatus_carrier,
                            estatus_id = ordenDetalle.estatus_id,
                            sla_promesa = ordenDetalle.sla_promesa,
                            orden_perfecta = ordenDetalle.orden_perfecta,
                            tienda_origen = ordenDetalle.tienda_origen,
                            tienda_surtido = ordenDetalle.tienda_surtido,
                            paqueteria = ordenDetalle.paqueteria,
                            arch_guia = ordenDetalle.arch_guia,
                            // Convertir las fechas de string a DateTime
                            fecha_orden = ordenDetalle.fecha_orden,
                            fecha_recolectada = ordenDetalle.fecha_recolectada,
                            fecha_entrega = ordenDetalle.fecha_entrega,
                            distancia = ordenDetalle.distancia,
                            recuperado = ordenDetalle.recuperado,
                        };
                    }
                }

                VMapi dataClickAndCoollect = null;
                VMOrderMagento dataMagento = null;

                if (modelo.orden != null && !modelo.recuperado)
                {
                    dataClickAndCoollect = await getDataClickAndCollect(modelo);

                    //UpdateModel(modelo);
                    if (modelo.metodo_entrega == "express" || modelo.metodo_entrega == "Next day")
                    {
                        if (modelo.estatus == "Pendiente" || modelo.estatus == "Espera next day")
                        {
                            await ObtenerExpress(modelo);
                        }
                        else
                        {
                            await AsignarProductos(modelo, dataClickAndCoollect);
                            AsignarTracking(modelo, dataClickAndCoollect);
                        }

                    }
                    if (modelo.metodo_entrega == "shipping" ||
                        modelo.metodo_entrega == "pickup" ||
                        modelo.estatus == "Unable to Fulfill")
                    {
                        await AsignarProductos(modelo, dataClickAndCoollect);
                        AsignarTracking(modelo, dataClickAndCoollect);
                        if (modelo.metodo_entrega == "shipping")
                        {
                            //Consulta Carriers disponibles 
                            using (var db = new iPickEntities())
                            {
                                var supplyid = db.SupplyOrder.Where(w => w.RequestId == modelo.requestId).Select(s => s.Id).FirstOrDefault();
                                var lista_carriers = CarrierService.GetAllCarrierPriority(supplyid, (int)modelo.requestId);

                                if (lista_carriers != null)
                                {
                                    modelo.carriers = new List<ViewModelOrdenCarriers>();

                                    foreach (var item in lista_carriers)
                                    {
                                        var data_carrier = db.CarriersCatalog.Where(w => w.Id == item.CarrierId).FirstOrDefault();
                                        if (data_carrier != null)
                                        {
                                            modelo.carriers.Add(new ViewModelOrdenCarriers()
                                            {
                                                CarrierId = item.CarrierId,
                                                Description = data_carrier.ShortName,
                                                Logo = $"logo_{data_carrier.ShortName}"

                                            });
                                        }

                                    }
                                }
                            }
                        }
                        if (modelo.estatus == "Unable to Fulfill")
                        {
                            modelo.tracking = new List<ViewModelOrdenTracking>();
                            modelo.tracking.Add(new ViewModelOrdenTracking()
                            {
                                no_pedido = modelo.orden,
                                descripcion_evento = "Orden Creada",
                                fecha_reg = modelo.fecha_orden
                            });
                        }
                    }
                    if (modelo.metodo_entrega == "Conversion")
                    {
                        await AsignarProductosAlterno(modelo);

                        modelo.tracking = new List<ViewModelOrdenTracking>();
                        modelo.tracking.Add(new ViewModelOrdenTracking()
                        {
                            no_pedido = modelo.orden,
                            descripcion_evento = "Orden Creada",
                            fecha_reg = modelo.fecha_orden
                        });
                    }
                    if (modelo.metodo_entrega == "UTF")
                    {
                        await AsignarProductos(modelo, dataClickAndCoollect);
                        AsignarTracking(modelo, dataClickAndCoollect);
                    }
                }
                else
                {
                    if (modelo.recuperado)
                    {
                        if (modelo.metodo_entrega == "shipping")
                        {
                            await ObtenerShippingViewModelOrdenes(modelo);
                        }
                        else if (modelo.estatus == "Unable to Fulfill")
                        {
                            await ObtenerUTFViewModelOrdenes(modelo);
                        }
                    }
                    else
                    {
                       
                        dataMagento = await getDataMagento(Result.orden);
                        if (dataMagento != null)
                        {
                            modelo = await MapearDatosMagentoAOrdenes(dataMagento);
                        }
                    }
                }

                // Integrar los totales y notificaciones dependiendo la ruta
                if (Result.origin == "individual")
                {
                    modelo.origin = Result.origin;
                    modelo = await IntegracionDataTotalesNotificaciones(modelo, dataClickAndCoollect, dataMagento);
                }

                return View(modelo);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error al procesar la consulta: " + ex.Message;
                return View(new ViewModelOrdenes());
            }
        }

        // --------------- Inicio ------------
        // Obtiene datos de la API clickandcollect
        private async Task<VMapi> getDataClickAndCollect(ViewModelOrdenes modelo)
        {
            try
            {
                VMapi orderData = null;

                var url = $"{fuseApiHost}/cxf/clickandcollect/orders/api/v1/order?orderNumber={modelo.orden}&email={modelo.cliente_correo}";

                if (!_httpClient.DefaultRequestHeaders.Contains("Authorization"))
                {
                    var byteArray = Convert.ToBase64String(ASCIIEncoding.ASCII.GetBytes(string.Format("{0}:{1}", basicUser, basicPassword)));
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", byteArray);
                }

                HttpResponseMessage response;
                try
                {
                    response = await _httpClient.GetAsync(url);
                }
                catch (TaskCanceledException)
                {
                    // Timeout -> tratar como no disponible y devolver null (no romper el flujo)
                    System.Diagnostics.Debug.WriteLine("getDataClickAndCollect: timeout al llamar al servicio externo.");
                    return null;
                }

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = "Error al obtener los datos del API clickandcollect.";
                    return null;
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<VMapi>(jsonResponse);

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en getDataClickAndCollect: " + ex.Message);
                throw;
            }
        }

        // Obtiene datos de la API Magento
        private async Task<VMOrderMagento> getDataMagento(string orden)
        {
            try
            {
                VMOrderMagento remoteModel = null;

                var client = new HttpClient();
                var token = WebConfigurationManager.AppSettings["GNC_REST_Token"]?.ToString();
                if (!string.IsNullOrEmpty(token))
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var urlOrder = WebConfigurationManager.AppSettings["GNC_REST"]?.ToString();
                if (string.IsNullOrEmpty(urlOrder))
                {
                    System.Diagnostics.Debug.WriteLine("getDataMagento: URL de la API no configurada.");
                    return null;
                }

                HttpResponseMessage response;
                response = await client.GetAsync($"{urlOrder}/{orden}");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = "Error al obtener los datos del API clickandcollect.";
                    return remoteModel;
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();

                try
                {
                    remoteModel = JsonConvert.DeserializeObject<VMOrderMagento>(jsonResponse);
                }
                catch
                {
                    return null;
                }

                return remoteModel;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en getDataMagento: " + ex.Message);
                throw;
            }
        }

        private async Task AsignarProductos(ViewModelOrdenes modelo, VMapi orderData)
        {
            if (orderData == null)
                return;

            if (orderData?.OrderItems == null || !orderData.OrderItems.Any())
                return;

            int tienda = 0;
            bool tiendaValida = false;

            // Intentar parsear id_tienda_surtido de forma segura
            if (!string.IsNullOrEmpty(modelo.id_tienda_surtido))
            {
                if (int.TryParse(modelo.id_tienda_surtido, out tienda))
                {
                    tiendaValida = true;
                }
            }

            // Si no se pudo parsear id_tienda_surtido, intentar extraer desde tienda_surtido
            if (!tiendaValida && !string.IsNullOrEmpty(modelo.tienda_surtido))
            {
                var parts = modelo.tienda_surtido.Split('-');
                if (parts.Length > 0 && int.TryParse(parts[0].Trim(), out tienda))
                {
                    tiendaValida = true;
                }
            }

            // Validar si tenemos una tienda válida para consultar inventario
            if (!tiendaValida)
            {
                System.Diagnostics.Debug.WriteLine($"AsignarProductos: No se pudo obtener id_tienda válido. id_tienda_surtido: '{modelo.id_tienda_surtido}', tienda_surtido: '{modelo.tienda_surtido}'. Se listarán productos sin inventario.");
            }

            var skus = orderData.OrderItems.Select(s => s.ProductPartNo).ToArray();
            List<dynamic> inventario = new List<dynamic>();

            // Solo consultar inventario si tenemos una tienda válida
            if (tiendaValida)
            {
                try
                {
                    using (var db = new iRouteEntities())
                    {
                        inventario = db.Inventario
                            .Where(w => w.store == tienda && skus.Contains(w.sku))
                            .ToList<dynamic>();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"AsignarProductos: Error al consultar inventario: {ex.Message}");
                    // Continuar sin inventario
                }
            }

            // Listar productos con o sin inventario
            modelo.products = new List<ViewModelOrdenProduct>();

            foreach (var item in orderData.OrderItems)
            {
                var inv = tiendaValida && inventario.Any()
                    ? inventario.FirstOrDefault(i => i.sku == item.ProductPartNo)
                    : null;

                modelo.products.Add(new ViewModelOrdenProduct
                {
                    sku = item.ProductPartNo,
                    descripcion = item.ProductCode,
                    qttyOrdered = item.ItemQuantity,
                    qttySupply = item.ItemQuantity,
                    item_status = item.ItemStatus,
                    inventario_disponible = inv?.balance ?? 0, // 0 si no hay inventario
                    item_price = item.ItemPrice,
                    item_total = item.ItemTotal
                });
            }

            System.Diagnostics.Debug.WriteLine($"AsignarProductos: Se listaron {modelo.products.Count} productos. Inventario consultado: {tiendaValida}");
        }

        private async Task AsignarProductosAlterno(ViewModelOrdenes modelo)
        {
            int tienda = 0;
            bool tiendaValida = false;

            // Obtener tienda
            if (!string.IsNullOrEmpty(modelo.id_tienda_surtido) &&
                int.TryParse(modelo.id_tienda_surtido, out tienda))
            {
                tiendaValida = true;
            }
            else if (!string.IsNullOrEmpty(modelo.tienda_surtido))
            {
                var parts = modelo.tienda_surtido.Split('-');
                if (parts.Length > 0 && int.TryParse(parts[0].Trim(), out tienda))
                    tiendaValida = true;
            }

            modelo.products = new List<ViewModelOrdenProduct>();

            using (var db = new iRouteEntities())
            {
                // Encabezado
                var pedido = db.PedidoHeader_Alterno
                    .Where(w => w.no_pedido == modelo.orden)
                    .OrderByDescending(w => w.create_date)
                    .FirstOrDefault();

                if (pedido == null)
                    return;

                // Detalle
                var productos = db.PedidoDetail_Alterno
                    .Where(w => w.no_pedido == modelo.orden)
                    .ToList();

                if (!productos.Any())
                    return;

                var skus = productos.Select(p => p.sku).ToList();

                var descripciones = db.Producto
                    .Where(p => skus.Contains(p.sku))
                    .ToDictionary(p => p.sku, p => p.description);

                List<dynamic> inventario = new List<dynamic>();

                if (tiendaValida)
                {
                    inventario = db.Inventario
                        .Where(i => i.store == tienda && skus.Contains(i.sku))
                        .ToList<dynamic>();
                }

                foreach (var p in productos)
                {
                    var inv = tiendaValida
                        ? inventario.FirstOrDefault(i => i.sku == p.sku)
                        : null;

                    decimal precio = Convert.ToDecimal(p.precio ?? 0);
                    int cantidad = p.cantidad ?? 0;

                    modelo.products.Add(new ViewModelOrdenProduct
                    {
                        sku = p.sku,
                        descripcion = descripciones.TryGetValue(p.sku, out var desc)
                                        ? desc
                                        : "Sin descripción",
                        qttyOrdered = cantidad,
                        qttySupply = cantidad,
                        item_status = "En espera",
                        inventario_disponible = inv?.balance ?? 0,
                        item_price = precio,
                        item_total = precio * cantidad
                    });
                }
            }

            System.Diagnostics.Debug.WriteLine(
                $"AsignarProductosAlterno: {modelo.products.Count} productos cargados. Inventario: {tiendaValida}");
        }

        private void AsignarTracking(ViewModelOrdenes modelo, VMapi orderData)
        {
            if (orderData == null)
                return;

            if (orderData.OrderSupplierEvents == null || !orderData.OrderSupplierEvents.Any())
                return;

            modelo.tracking = new List<ViewModelOrdenTracking>();

            foreach (var evt in orderData.OrderSupplierEvents)
            {
                modelo.tracking.Add(new ViewModelOrdenTracking
                {
                    no_pedido = evt.OrderID,
                    fecha_reg = evt.ParsedEventDate,
                    CodeEvent = evt.EventCode,
                    descripcion_evento = evt.EventDesc1,
                    extra = evt.EventDesc2
                });
            }
        }

        private async Task<ViewModelOrdenes> IntegracionDataTotalesNotificaciones(ViewModelOrdenes modelo, VMapi orderData, VMOrderMagento dataMagento)
        {

            if (modelo == null)
                return null;

            try
            {
                if (modelo.OrderTotals == null)
                    modelo.OrderTotals = new OrderTotals();

                // Branch Express / Next day
                if (string.Equals(modelo.metodo_entrega, "express", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(modelo.metodo_entrega, "Next day", StringComparison.OrdinalIgnoreCase))
                {

                    if (dataMagento != null)
                    {
                        modelo.OrderTotals.OrderAmountSubTotal = dataMagento?.base_subtotal ?? 0;
                        modelo.OrderTotals.OrderAmountTax = dataMagento?.base_tax_amount ?? 0;
                        modelo.OrderTotals.OrderAmountShipping = dataMagento?.base_shipping_amount ?? 0;
                        modelo.OrderTotals.OrderDiscountDetailsTotal = (dataMagento?.base_subtotal_incl_tax ?? 0) - (dataMagento?.base_grand_total ?? 0);
                        modelo.OrderTotals.OrderAmountTotal = dataMagento?.base_grand_total ?? 0;
                    }
                    else if (orderData != null)
                    {
                        if (orderData.OrderTotals != null)
                            modelo.OrderTotals = orderData.OrderTotals;

                    }

                    return modelo;
                }
                // Branch ClickAndCollect / other
                else
                {

                    if (orderData != null)
                    {
                        if (orderData.OrderTotals != null)
                            modelo.OrderTotals = orderData.OrderTotals;

                        if (orderData.OrderNotificationsEvents != null)
                            modelo.OrderNotificationsEvents = orderData.OrderNotificationsEvents;
                    }

                    return modelo;
                }
            }
            catch (Exception ex)
            {
                // Registrar/loggear si existe infraestructura de logging; como fallback usar ViewBag
                ViewBag.Error = ViewBag.Error ?? $"Excepción IntegracionDataTotalesNotificaciones: {ex.Message}";
                return modelo;
            }
        }

        private async Task<ViewModelOrdenes> MapearDatosMagentoAOrdenes(VMOrderMagento dataMagento)
        {
            if (dataMagento == null)
                return null;

            try
            {
                var modelo = new ViewModelOrdenes();

                // Información básica de la orden
                modelo.orden = dataMagento.increment_id;
                modelo.estatus = dataMagento.status;

                // Información del cliente
                modelo.cliente_nombre = $"{dataMagento.customer_firstname} {dataMagento.customer_lastname}";
                modelo.cliente_correo = dataMagento.customer_email;

                // Dirección y datos de facturación
                if (dataMagento.billing_address != null)
                {
                    modelo.cliente_telefono = dataMagento.billing_address.telephone;
                    modelo.ciudad_compra = dataMagento.billing_address.city;

                    // Construir dirección completa
                    var direccionCompleta = string.Empty;
                    if (dataMagento.billing_address.street != null && dataMagento.billing_address.street.Any())
                    {
                        direccionCompleta = string.Join(", ", dataMagento.billing_address.street);
                    }
                    direccionCompleta += $", {dataMagento.billing_address.city}, {dataMagento.billing_address.region}, CP: {dataMagento.billing_address.postcode}";
                    modelo.cliente_direccion = direccionCompleta;
                }

                // Información de fechas
                if (DateTime.TryParse(dataMagento.created_at, out DateTime fechaCreacion))
                {
                    modelo.fecha_orden = fechaCreacion;
                }

                if (DateTime.TryParse(dataMagento.updated_at, out DateTime fechaActualizacion))
                {
                    // Puedes usar esta fecha según tu lógica de negocio
                    // Por ejemplo, si el estatus es "complete", podría ser fecha_entrega
                    if (dataMagento.status?.ToLower() == "complete")
                    {
                        modelo.fecha_entrega = fechaActualizacion;
                    }
                }

                // Método de entrega
                modelo.metodo_entrega = dataMagento.shipping_description;

                // Determinar tipo de entrega basado en la descripción
                if (!string.IsNullOrEmpty(dataMagento.shipping_description))
                {
                    var shippingLower = dataMagento.shipping_description.ToLower();
                    if (shippingLower.Contains("express"))
                        modelo.metodo_compra = "express";
                    else if (shippingLower.Contains("next day"))
                        modelo.metodo_compra = "Next day";
                    else if (shippingLower.Contains("domicilio") || shippingLower.Contains("estándar"))
                        modelo.metodo_compra = "standard";
                }

                // Información de pago
                if (dataMagento.payment != null)
                {
                    modelo.metodo_pago = dataMagento.payment.method;
                    modelo.numero_guia = dataMagento.payment.last_trans_id;
                }

                // Totales de la orden
                modelo.total_orden = dataMagento.base_grand_total;

                modelo.OrderTotals = new OrderTotals
                {
                    OrderAmountSubTotal = dataMagento.base_subtotal,
                    OrderAmountTax = dataMagento.base_tax_amount,
                    OrderAmountShipping = dataMagento.base_shipping_amount,
                    OrderDiscountDetailsTotal = Math.Abs(dataMagento.base_discount_amount),
                    OrderAmountTotal = dataMagento.base_grand_total
                };

                // Productos
                if (dataMagento.items != null && dataMagento.items.Any())
                {
                    modelo.products = new List<ViewModelOrdenProduct>();
                    modelo.piezas = 0;

                    foreach (var item in dataMagento.items)
                    {
                        modelo.products.Add(new ViewModelOrdenProduct
                        {
                            sku = item.sku,
                            descripcion = item.name,
                            qttyOrdered = item.qty_ordered,
                            qttySupply = item.qty_ordered,
                            item_status = dataMagento.status,
                            inventario_disponible = 0, // No disponible desde Magento
                            item_price = item.price,
                            item_total = item.row_total
                        });

                        modelo.piezas += item.qty_ordered;
                    }
                }

                // Tracking/Historial de estatus
                if (dataMagento.status_histories != null && dataMagento.status_histories.Any())
                {
                    modelo.tracking = new List<ViewModelOrdenTracking>();

                    foreach (var history in dataMagento.status_histories)
                    {
                        if (DateTime.TryParse(history.created_at, out DateTime fechaEvento))
                        {
                            modelo.tracking.Add(new ViewModelOrdenTracking
                            {
                                no_pedido = dataMagento.increment_id,
                                fecha_reg = fechaEvento,
                                CodeEvent = history.status,
                                descripcion_evento = history.comment,
                                extra = string.Empty
                            });
                        }
                    }

                    // Ordenar por fecha descendente (más reciente primero)
                    modelo.tracking = modelo.tracking.OrderByDescending(t => t.fecha_reg).ToList();
                }

                // Información adicional de estatus según el historial más reciente
                if (modelo.tracking != null && modelo.tracking.Any())
                {
                    var ultimoEstatus = modelo.tracking.First();
                    modelo.estatus_id = ultimoEstatus.CodeEvent;
                }

                // Determinar si la orden está completada/entregada
                //modelo.recuperado = dataMagento.status?.ToLower() == "complete";

                System.Diagnostics.Debug.WriteLine($"MapearDatosMagentoAOrdenes: Orden {modelo.orden} mapeada exitosamente desde Magento.");

                return modelo;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en MapearDatosMagentoAOrdenes: {ex.Message}");
                throw;
            }
        }

        private async Task ObtenerExpress(ViewModelOrdenes modelo)
        {
            using (var db = new iRouteEntities())
            using (var dbEOM = new EOMNotifyEntities())
            {
                var id_tienda = Int32.Parse(modelo.id_tienda_surtido);
                if (modelo.estatus == "Espera next day")
                {
                    var productos = (
                    from pd in db.PedidoDetail_Alterno
                    join inv in db.Inventario on pd.sku equals inv.sku
                    where (pd.no_pedido == modelo.orden && inv.store == id_tienda)
                    select new ViewModelOrdenProduct
                    {
                        sku = pd.sku,
                        descripcion = db.Producto.Where(w => w.sku == pd.sku).Select(s => s.description).FirstOrDefault(),
                        qttyOrdered = (int)pd.cantidad,
                        // qttySupply = (dbEOM.EOMNotification_Detail.Where(w=> w.order_number == modelo.orden && w.item_status_id == "15" && w.sku==pd.sku ).ToList()).Sum(x => x.quantity),
                        es_UTF = "0",
                        inventario_disponible = (int)inv.balance,
                        item_price = (Decimal)pd.precio,
                        item_total = (Decimal)pd.precio * (int)pd.cantidad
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
                            vmprod.item_status = dbEOM.EOMNotification_Detail
                                                    .Where(w => w.order_number == modelo.orden && w.sku == item.sku)
                                                    .OrderByDescending(x => x.fecha_creacion)
                                                    .Select(x => x.item_status_description)
                                                    .FirstOrDefault();
                            vmprod.es_UTF = item.es_UTF;
                            vmprod.inventario_disponible = item.inventario_disponible;
                            vmprod.item_price = Math.Round(item.item_price, 2);
                            vmprod.item_total = Math.Round(item.item_total, 2);
                            modelo.products.Add(vmprod);
                        }
                    }
                }
                else
                {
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
                        inventario_disponible = (int)inv.balance,
                        item_price = (Decimal)pd.precio,
                        item_total = (Decimal)pd.precio * (int)pd.cantidad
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
                            vmprod.item_status = dbEOM.EOMNotification_Detail
                                                    .Where(w => w.order_number == modelo.orden && w.sku == item.sku)
                                                    .OrderByDescending(x => x.fecha_creacion)
                                                    .Select(x => x.item_status_description)
                                                    .FirstOrDefault();
                            vmprod.es_UTF = item.es_UTF;
                            vmprod.inventario_disponible = item.inventario_disponible;
                            vmprod.item_price = Math.Round(item.item_price, 2);
                            vmprod.item_total = Math.Round(item.item_total, 2);
                            modelo.products.Add(vmprod);
                        }
                    }

                }

            }

            //Consultar tracking
            if (modelo.estatus == "Espera next day" && modelo.metodo_entrega == "Next day")
            {
                modelo.tracking = new List<ViewModelOrdenTracking>();

                modelo.tracking.Add(new ViewModelOrdenTracking()
                {
                    no_pedido = modelo.orden,
                    descripcion_evento = "Orden Creada",
                });
                modelo.tracking.Add(new ViewModelOrdenTracking()
                {
                    no_pedido = modelo.orden,
                    descripcion_evento = "Espera next day",
                });
            }
            else
            {
                using (var db = new iPickEntities())
                {
                    var lista_track = db.getEOMSupplyHistory(modelo.orden).ToList();

                    if (lista_track != null)
                    {
                        modelo.tracking = new List<ViewModelOrdenTracking>();

                        if (modelo.recuperado)
                        {
                            modelo.tracking.Add(new ViewModelOrdenTracking()
                            {
                                no_pedido = modelo.orden,
                                descripcion_evento = "Orden Recuperada",
                            });
                        }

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
        }

        private async Task ObtenerShippingViewModelOrdenes(ViewModelOrdenes modelo)
        {
            try
            {
                // Consultar productos
                modelo.products = new List<ViewModelOrdenProduct>();
                string query = String.Format(@"
                                SELECT
                                    so.ID, SOD.sku, VI.descripcion, SOD.ToSendQtty AS RequestQtty, SOD.SuppliedQtty AS SuppliedQtty,
                                    INV.balance, SOD.Price AS item_price, (SOD.Price * SOD.ToSendQtty) AS item_total
                                FROM SupplyOrderDetail SOD
                                INNER JOIN SupplyOrder SO ON SO.Id=SOD.SupplyOrderId
                                INNER JOIN VIEW_IPICK_PRODUCTOS VI ON VI.sku=SOD.sku
                                INNER JOIN Request R ON R.Id = SO.RequestId
                                INNER JOIN [BDPROSCSQL01\MSSQLINTERNA].[iRoute].dbo.Inventario INV on INV.sku=SOD.sku
                                WHERE SUBSTRING(SO.ExternalOrderId,CHARINDEX('|', SO.ExternalOrderId) + 1,100) = '{0}' and inv.store='{1}'
                                GROUP BY so.ID, SOD.sku,VI.descripcion,SOD.ToSendQtty,SOD.SuppliedQtty,INV.balance, SOD.Price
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

                            modelo.products.Add(new ViewModelOrdenProduct()
                            {
                                sku = dr.GetValue(1).ToString(),
                                descripcion = dr.GetValue(2).ToString(),
                                qttyOrdered = (int?)dr.GetValue(3),
                                qttySupply = (int?)dr.GetValue(4),
                                es_UTF = db.EOMNotification_Detail.Where(w => w.order_number == modelo.orden && w.item_status_id == "40" && w.sku == valor_sku).Select(s => s.item_status_id).FirstOrDefault(),
                                item_status = db.EOMNotification_Detail
                                                .Where(w => w.order_number == modelo.orden && w.sku == valor_sku)
                                                .OrderByDescending(x => x.fecha_creacion)
                                                .Select(x => x.item_status_description).FirstOrDefault(),
                                inventario_disponible = (int?)dr.GetValue(5),
                                item_price = (Decimal)dr.GetValue(6),
                                item_total = (Decimal)dr.GetValue(7)
                            });
                        }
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
                System.Diagnostics.Debug.WriteLine("Error " + ex);
            }

            //Consultar tracking
            using (var db = new iPickEntities())
            {
                var lista_track = db.getEOMSupplyHistory(modelo.orden).ToList();

                if (lista_track != null)
                {
                    modelo.tracking = new List<ViewModelOrdenTracking>();

                    if (modelo.recuperado)
                    {
                        modelo.tracking.Add(new ViewModelOrdenTracking()
                        {
                            no_pedido = modelo.orden,
                            descripcion_evento = "Orden Recuperada",
                        });
                    }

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


            //Consulta Carriers disponibles 
            using (var db = new iPickEntities())
            {
                var supplyid = db.SupplyOrder.Where(w => w.RequestId == modelo.requestId).Select(s => s.Id).FirstOrDefault();
                var lista_carriers = CarrierService.GetAllCarrierPriority(supplyid, (int)modelo.requestId);

                if (lista_carriers != null)
                {
                    modelo.carriers = new List<ViewModelOrdenCarriers>();

                    foreach (var item in lista_carriers)
                    {
                        var data_carrier = db.CarriersCatalog.Where(w => w.Id == item.CarrierId).FirstOrDefault();
                        if (data_carrier != null)
                        {
                            modelo.carriers.Add(new ViewModelOrdenCarriers()
                            {
                                CarrierId = item.CarrierId,
                                Description = data_carrier.ShortName,
                                Logo = $"logo_{data_carrier.ShortName}"

                            });
                        }

                    }
                }
            }
            if (modelo.OrderTotals == null)
                modelo.OrderTotals = new OrderTotals();

            modelo.OrderTotals.OrderAmountTotal = modelo.total_orden ?? 0;
        }

        private async Task ObtenerUTFViewModelOrdenes(ViewModelOrdenes modelo)
        {
            using (var dbEOM = new EOMNotifyEntities())
            using (var db = new iRouteEntities())
            {
                modelo.products = new List<ViewModelOrdenProduct>();

                var products = dbEOM.EOMNotification_Detail.Where(x => x.order_number == modelo.orden).ToList();
                if (products != null)
                {
                    foreach (var item in products)
                    {
                        var description = db.Producto.Where(w => w.sku == item.sku).Select(s => s.description).FirstOrDefault();
                        modelo.products.Add(new ViewModelOrdenProduct()
                        {
                            sku = item.sku,
                            descripcion = description,
                            qttyOrdered = item.quantity,
                            qttySupply = 0,
                            item_status = item.item_status_description,
                            inventario_disponible = 0,
                            item_price = (Decimal)item.item_price,
                            item_total = (Decimal)item.item_price * (int)item.quantity
                        });
                    }
                }
            }

            modelo.tracking = new List<ViewModelOrdenTracking>();
            if (modelo.recuperado)
            {
                modelo.tracking.Add(new ViewModelOrdenTracking()
                {
                    no_pedido = modelo.orden,
                    descripcion_evento = "Orden Recuperada",
                });
            }
            modelo.tracking.Add(new ViewModelOrdenTracking()
            {
                no_pedido = modelo.orden,
                descripcion_evento = "Orden Creada",
                fecha_reg = modelo.fecha_orden
            });

        }

        // --------------- Final ------------
        private DateTime? ConvertirStringADateTime(string fechaStr)
        {
            if (string.IsNullOrEmpty(fechaStr))
                return null;

            try
            {
                // Intentar convertir el formato "dd-MM-yyyy HH:mm:ss"
                return DateTime.ParseExact(fechaStr, "yyyy-MM-dd HH:mm:ss", null);
            }
            catch
            {
                try
                {
                    // Intentar conversión genérica si el formato específico falla
                    return DateTime.Parse(fechaStr);
                }
                catch
                {
                    // Si no se puede convertir, retornar null
                    return null;
                }
            }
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


        public async Task<JsonResult> GenerateAutoLabel(int RequestId)
        {
            VMAlert avm = new VMAlert();
            var listaCarrier = new List<PostalCodeAndStoreViewModel>();
            var orden = await _contextiPick.SupplyOrder.Where(w => w.RequestId == RequestId).FirstOrDefaultAsync();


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
                            TeikerMex _TeikerMex = new TeikerMex();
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

        public async Task<JsonResult> GenerateCarrierLabel(int RequestId, int CarrierId)
        {
            VMAlert avm = new VMAlert();
            var orden = await _contextiPick.SupplyOrder.Where(w => w.RequestId == RequestId).FirstOrDefaultAsync();
            var paqueteria = CarrierService.GetCarrier(CarrierId);

            if (ModelState.IsValid)
            {
                switch (paqueteria)
                {
                    case "DHL":
                        DhlMex _DhlMex = new DhlMex();
                        avm = _DhlMex.DhlRate(orden.Id, orden.ExternalOrderId, RequestId);
                        break;
                    case "99minutos":
                        C99MinutosMex _n99MinutosMex = new C99MinutosMex();
                        avm = _n99MinutosMex.CarrierShipment(orden.Id, orden.ExternalOrderId, RequestId, CarrierId);
                        break;
                    case "Teiker":
                        TeikerMex _TeikerMex = new TeikerMex();
                        avm = _TeikerMex.CarrierShipment(orden.Id, orden.ExternalOrderId, RequestId, CarrierId);
                        break;
                    case "Moova":
                        MoovaMex _MoovaMex = new MoovaMex();
                        avm = _MoovaMex.CarrierShipment(orden.Id, orden.ExternalOrderId, RequestId, CarrierId);
                        break;
                    default:
                        avm.success = false;
                        avm.Message = "No se encuentra disponible el Transportista";
                        break;
                }
                return Json(avm);
            }
            else
            {
                avm.success = false;
                avm.Message = "No se encuentra disponible el Transportista";
                return Json(avm);
            }
        }

        public async Task<JsonResult> ReassignStoreUTF(string correo, string no_pedido)
        {
            try
            {
                // Obtener la orden (asumiendo que también puede ser asíncrono)
                var orden = await ObtenerOrdenAsync(no_pedido);

                // Validar que la orden esté en estatus UTF
                var valid = orden.order.orderItems.item.All(z => z.ItemStatusId == "40");

                VMAlert avm;

                // Actualizar estatus de la orden a: Reroute/ No Stock para mandar a nueva tienda
                if (valid)
                {
                    var eom = new EOMOrders();
                    orden.order.OrderCustomer = new OrderServ.OrderCustomer();
                    orden.order.OrderCustomer.CustomerEmail = correo;
                    var outdata = eom.GetOutModelOrders(orden);

                    avm = await eom.SendUpdateOrdersEOM(outdata);

                    if (avm.success == true)
                    {

                        /* Modifica registros UTF a No Stock, esto causará que la orden ya no aparezca en el visor con estatus UTF, 
                          en caso que la orden vuelva a UTF esta actualización permite que el proceso de Fuse vuelva a registrar UTFs */
                        var reg = UpdateToNoStockEOM(no_pedido);
                    }

                }
                else
                {
                    // La orden no se encuentra con estatus UTF
                    avm = new VMAlert
                    {
                        success = false,
                        Message = "La orden no está en el estatus UTF requerido"
                    };
                }

                return Json(avm);
            }
            catch (Exception ex)
            {
                // Manejo de errores
                var errorAlert = new VMAlert
                {
                    success = false,
                    Message = $"Error al procesar la orden: {ex.Message}"
                };

                return Json(errorAlert);
            }
        }


        public async Task<int> UpdateToNoStockEOM(string orderNumber)
        {
            using (var db = new EOMNotifyEntities())
            {
                var sql = @"UPDATE EOMNotification_Detail 
                   SET item_status_id = @newStatusId, 
                       item_status_description = @newStatusDesc,
                       fecha_modificacion = @fechaMod
                   WHERE item_status_id = @oldStatusId 
                   AND order_number = @orderNumber";

                var rowsAffected = await db.Database.ExecuteSqlCommandAsync(sql,
                    new SqlParameter("@newStatusId", "39"),
                    new SqlParameter("@newStatusDesc", "No Stock/Reroute"),
                    new SqlParameter("@fechaMod", DateTime.Now),
                    new SqlParameter("@oldStatusId", "40"),
                    new SqlParameter("@orderNumber", orderNumber)
                );

                return rowsAffected;
            }
        }
        private async Task<OrderServ.Orders> ObtenerOrdenAsync(string ordenId)
        {
            return await Task.Run(() => ObtenerOrdenUTF(ordenId));
        }


        public OrderServ.Orders ObtenerOrdenUTF(string no_pedido)
        {
            try
            {
                OrderServ.GetConfiguration conf = new OrderServ.GetConfiguration();
                var client_name = conf.GetClientName_EOM();
                var guid_soap = conf.GetGUID_EOM();

                OrderServ.Orders result = null;
                OrderServiceSoapClient client = new OrderServiceSoapClient();

                if (client.InnerChannel.State != System.ServiceModel.CommunicationState.Faulted)
                {
                    var exist = client.GetOrderByOrderNumber(client_name, guid_soap, no_pedido, "");
                    string xml = exist.OuterXml;

                    var serializer = new XmlSerializer(typeof(OrderServ.Orders));

                    using (TextReader reader = new StringReader(xml))
                    {
                        result = (OrderServ.Orders)serializer.Deserialize(reader);
                    }
                }
                else
                {
                    // Reintentar en caso de fallo
                    client = new OrderServiceSoapClient();
                    var exist = client.GetOrderByOrderNumber(client_name, guid_soap, no_pedido, "");
                    string xml = exist.OuterXml;

                    var serializer = new XmlSerializer(typeof(OrderServ.Orders));

                    using (TextReader reader = new StringReader(xml))
                    {
                        result = (OrderServ.Orders)serializer.Deserialize(reader);
                    }
                }

                if (result != null && result.order != null)
                {
                    return result;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error " + ex.Message);
                return null;
            }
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
        public async Task<JsonResult> ObtenerOrdenes(
            string orden = null,
            DateTime? prmFechaIni = null,
            DateTime? prmFechaFin = null,
            string sel_estatus = "all",
            string sel_metodo = "all",
            string sel_metodo_compra = "",
            bool showOrderNextDay = false)
        {
            try
            {
                // Validar sesión
                if (HttpContext.Session["Usuario_ID"] == null)
                {
                    return Json(new { success = false, message = "Sesión expirada" }, JsonRequestBehavior.AllowGet);
                }

                // Configurar fechas
                DateTime fechaFin = prmFechaFin ?? DateTime.Today;
                DateTime fechaIni = prmFechaIni ?? fechaFin;

                // Lista de tareas paralelas
                var tasks = new List<Task<List<ViewModelOrdenes>>>();
                orden = String.IsNullOrEmpty(orden) ? null : orden;

                // Ejecutar consultas en paralelo según filtros
                if (sel_metodo == "all" || sel_metodo == "shipping")
                {
                    tasks.Add(ObtenerPedidosEstandar(fechaIni, fechaFin, orden, sel_estatus));

                    if (sel_estatus == "all" || sel_estatus == "40")
                    {
                        tasks.Add(ObtenerPedidosUTF(fechaIni, fechaFin, orden, sel_estatus));
                    }
                }

                if ((sel_metodo == "all" || sel_metodo == "express" || sel_metodo == "Next day")
                    && sel_estatus != "40")
                {
                    tasks.Add(ObtenerPedidosExpress(fechaIni, fechaFin, orden, sel_estatus));

                    if (showOrderNextDay)
                    {
                        tasks.Add(ObtenerPedidosNextDay(fechaIni, fechaFin, orden));
                    }
                }

                if ((sel_metodo == "all" || sel_metodo == "pickup") && sel_estatus != "40")
                {
                    tasks.Add(ObtenerPedidosPickup(fechaIni, fechaFin, orden, sel_estatus));
                }

                // Órdenes en espera de conversión
                if (
                    (sel_metodo == "all" || sel_metodo == "Conversion") &&
                    (sel_estatus == "all" || sel_estatus == "9")
                )
                {
                    tasks.Add(
                        ObtenerPedidosEnEsperaConversion(fechaIni, fechaFin, orden, sel_estatus)
                    );
                }

                // Esperar todas las consultas en paralelo
                var resultados = await Task.WhenAll(tasks);

                // -------------------- SEPARAR RESULTADOS --------------------

                var pedidosEstandar = new List<ViewModelOrdenes>();
                var pedidosUtf = new List<ViewModelOrdenes>();
                var pedidosOtros = new List<ViewModelOrdenes>();

                foreach (var lista in resultados)
                {
                    foreach (var o in lista)
                    {
                        if (o.metodo_entrega == "shipping")
                        {
                            pedidosEstandar.Add(o);
                        }
                        else if (o.metodo_entrega == "UTF")
                        {
                            pedidosUtf.Add(o);
                        }
                        else
                        {
                            pedidosOtros.Add(o);
                        }
                    }
                }

                // -------------------- LIMPIAR SHIPPING SI EXISTE UTF --------------------

                var ordenesUtf = pedidosUtf
                    .Select(o => o.orden)
                    .ToHashSet();

                pedidosEstandar = pedidosEstandar
                    .Where(ship => !ordenesUtf.Contains(ship.orden))
                    .ToList();


                // -------------------- UNIR TODO --------------------

                var headers = pedidosEstandar
                    .Concat(pedidosUtf)
                    .Concat(pedidosOtros)
                    .ToList();

                // ----------------------------------------------------------------------------------------

                // Aplicar filtros (si es necesario)
                if (!string.IsNullOrEmpty(sel_metodo_compra))
                {
                    headers = headers
                        .Where(h => h.metodo_compra?.Contains(sel_metodo_compra) == true)
                        .ToList();
                }

                // Proyectar resultados
                var dataConFechas = headers.Select(p => new
                {
                    p.requestId,
                    p.orden,
                    p.metodo_compra,
                    p.ciudad_compra,
                    p.cliente_nombre,
                    p.cliente_correo,
                    p.cliente_telefono,
                    p.cliente_direccion,
                    p.piezas,
                    p.tiempo_preparacion,
                    p.tiempo_recoleccion,
                    p.tiempo_transito,
                    tiempo_total = (float)Math.Round(
                        ((p.tiempo_preparacion ?? 0) +
                         (p.tiempo_recoleccion ?? 0) +
                         (p.tiempo_transito ?? 0)), 2),
                    p.id_tienda_surtido,
                    p.desc_tienda_surtido,
                    p.metodo_entrega,
                    p.numero_guia,
                    p.total_orden,
                    p.metodo_pago,
                    p.desc_carrier,
                    p.estatus,
                    p.estatus_id,
                    p.sla_promesa,
                    p.orden_perfecta,
                    p.tienda_origen,
                    p.tienda_surtido,
                    p.paqueteria,
                    p.arch_guia,
                    p.fecha_orden,
                    p.fecha_surtido,
                    p.fecha_recolectada,
                    p.fecha_entrega,
                    p.estatus_carrier,
                    p.estatus_recoleccion,
                    p.distancia,
                    p.recuperado
                }).ToList();

                Response.ContentEncoding = System.Text.Encoding.UTF8;

                var jsonResult = Json(
                    new { success = true, data = dataConFechas },
                    JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;

                return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(
                    new { success = false, message = "Error al obtener los datos: " + ex.Message },
                    JsonRequestBehavior.AllowGet);
            }
        }

        private async Task<List<ViewModelOrdenes>> ObtenerPedidosEstandar(DateTime fechaIni, DateTime fechaFin, string orden, string estatus)
        {
            var pedidos = new List<ViewModelOrdenes>();
            int? sel_estatus_int = estatus == "all" ? (int?)null : Int32.Parse(estatus);

            using (var db = new iPickEntities())
            {
                var dbiRoute = new iRouteEntities();
                var lista_pedidos_ipick = db.SpOrdersDetail_Estandar(fechaIni.ToString("s"), fechaFin.ToString("s"), orden, sel_estatus_int?.ToString()).ToList();
                var lista_limite_tiempo_recoleccion = dbiRoute.Carrier_Pickup_SLA_Limit.Where(e => e.serviceId == 1 && e.active == 1).DefaultIfEmpty().ToList();
                var lista_SLA_status = dbiRoute.SLA_Status.Where(e => e.active == 1).DefaultIfEmpty().ToList();

                if (lista_pedidos_ipick != null)
                {
                    pedidos = lista_pedidos_ipick.Select(item =>
                    {
                        var tiempo_preparacion = CalcularTiempoPreparacion(item.fecha_orden, item.fecha_surtido, String.IsNullOrEmpty(item.opening_hour) ? "0" : item.opening_hour.ToString(), String.IsNullOrEmpty(item.closing_hour) ? "0" : item.closing_hour);
                        var tiempo_recoleccion = CalcularTiempoRecoleccion(item.fecha_surtido, item.fecha_recolectada);
                        var tiempo_transito = CalcularTiempoTransito(item.fecha_recolectada, item.fecha_entrega);
                        if (item.estatus_gnc == "Cancelada")
                            tiempo_transito = 0f;
                        var tiempo_total = (float)Math.Round((tiempo_preparacion + tiempo_recoleccion + tiempo_transito), 2);

                        var idCarrier = 0;
                        switch (item.paqueteria)
                        {
                            case "DHL":
                                idCarrier = 1;
                                break;
                            case "99minutos":
                                idCarrier = 3;
                                break;
                            case "Teiker":
                                idCarrier = 5;
                                break;
                            case "Moova":
                                idCarrier = 6;
                                break;
                            default:
                                idCarrier = 0;
                                break;
                        }


                        var statusTextReco = "";
                        if (item.fecha_surtido.HasValue && !item.fecha_recolectada.HasValue && item.estatus_gnc != "Cancelada")
                            statusTextReco = lista_SLA_status[1].textContent; // En proceso
                        else if (!item.fecha_surtido.HasValue || !item.fecha_recolectada.HasValue)
                            statusTextReco = lista_SLA_status[0].textContent; // N/A
                        else if ((tiempo_recoleccion > lista_limite_tiempo_recoleccion.Where(e => e.carrierId == idCarrier).First().valuePickup))
                            statusTextReco = lista_SLA_status[2].textContent; // No cumplio
                        else
                            statusTextReco = lista_SLA_status[3].textContent; // Cumplio

                        var statusTextEntreg = "";
                        if ((!item.fecha_recolectada.HasValue && !item.fecha_entrega.HasValue) || item.estatus_gnc == "Cancelada")
                            statusTextEntreg = lista_SLA_status[0].textContent; // N/A
                        else if (item.fecha_recolectada.HasValue && !item.fecha_entrega.HasValue && item.estatus_gnc != "Cancelada")
                            statusTextEntreg = lista_SLA_status[1].textContent; // En proceso
                        else if ((tiempo_transito > (lista_limite_tiempo_recoleccion.Where(e => e.carrierId == idCarrier).First().valueSLA * 24.0)))
                            statusTextEntreg = lista_SLA_status[2].textContent; // No cumplio
                        else
                            statusTextEntreg = lista_SLA_status[3].textContent; // Cumplio

                        var esRecuperado = item.orden.ToString().StartsWith("9");

                        return new ViewModelOrdenes
                        {
                            requestId = item.RequestId,
                            orden = item.orden.ToString(),
                            fecha_orden = String.IsNullOrEmpty(item.fecha_orden?.ToString()) ? null : (DateTime?)item.fecha_orden,
                            metodo_compra = item.metodo_compra,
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
                            estatus = item.estatus_gnc,
                            total_orden = (decimal?)Convert.ToDecimal(String.Format("{0:0.00}", item.total_orden)),
                            tienda_origen = item.tienda_origen.ToString(),
                            tienda_surtido = item.tienda_surtido.ToString(),
                            paqueteria = String.IsNullOrEmpty(item.paqueteria) ? string.Empty : item.paqueteria.ToString(),
                            metodo_pago = (string)item.metodo_pago,

                            // Cálculo del tiempo de preparación (fecha_orden a fecha_surtido)
                            tiempo_preparacion = (float)Math.Round(tiempo_preparacion, 2),
                            tiempo_recoleccion = (float)Math.Round(tiempo_recoleccion, 2),
                            tiempo_transito = (float)Math.Round(tiempo_transito, 2),
                            tiempo_total = tiempo_total,

                            estatus_recoleccion = statusTextReco,
                            estatus_carrier = statusTextEntreg,

                            tracking_url = "",
                            id_tienda_surtido = item.id_tienda_surtido,
                            distancia = item.distancia,
                            recuperado = esRecuperado,
                        };
                    }).ToList();
                }
            }

            return pedidos;
        }

        private async Task<List<ViewModelOrdenes>> ObtenerPedidosExpress(DateTime fechaIni, DateTime fechaFin, string orden, string estatus)
        {
            try
            {
                var pedidos = new List<ViewModelOrdenes>();
                int? sel_estatus_int = estatus == "all" ? (int?)null : Int32.Parse(estatus);

                using (var db = new iRouteEntities())
                {
                    var lista_pedidos_iroute = db.spOrdersDetail_Express(fechaIni.ToString("s"), fechaFin.ToString("s"), orden, sel_estatus_int).ToList();
                    var lista_limite_tiempo_recoleccion = db.Carrier_Pickup_SLA_Limit.Where(e => e.serviceId == 2 && e.carrierId == 7 && e.active == 1).Take(1).DefaultIfEmpty().ToList();
                    var lista_SLA_status = db.SLA_Status.Where(e => e.active == 1).DefaultIfEmpty().ToList();

                    if (lista_pedidos_iroute != null)
                    {
                        pedidos = lista_pedidos_iroute.Select(item =>
                        {
                            var tiempo_preparacion = CalcularTiempoPreparacionExpress(item.fecha_orden, item.fecha_surtido, item.opening_hour, item.closing_hour);
                            var tiempo_recoleccion = CalcularTiempoRecoleccion(item.fecha_surtido, item.fecha_recolectada);
                            var tiempo_transito = CalcularTiempoTransito(item.fecha_recolectada, item.fecha_entrega);
                            if (item.estatus_gnc == "Cancelada")
                                tiempo_transito = 0f;
                            var tiempo_total = (float)Math.Round((tiempo_preparacion + tiempo_recoleccion + tiempo_transito), 2);

                            var statusTextReco = "";
                            if (item.fecha_surtido.HasValue && !item.fecha_recolectada.HasValue && item.estatus_gnc != "Cancelada")
                                statusTextReco = lista_SLA_status[1].textContent; // En proceso
                            else if (!item.fecha_surtido.HasValue || !item.fecha_recolectada.HasValue)
                                statusTextReco = lista_SLA_status[0].textContent; // N/A
                            else if ((tiempo_recoleccion > (lista_limite_tiempo_recoleccion.First().valuePickup / 60.0)))
                                statusTextReco = lista_SLA_status[2].textContent; // No cumplio
                            else
                                statusTextReco = lista_SLA_status[3].textContent; // Cumplio

                            var statusTextEntreg = "";
                            if ((!item.fecha_recolectada.HasValue && !item.fecha_entrega.HasValue) || item.estatus_gnc == "Cancelada")
                                statusTextEntreg = lista_SLA_status[0].textContent; // N/A
                            else if (item.fecha_recolectada.HasValue && !item.fecha_entrega.HasValue && item.estatus_gnc != "Cancelada")
                                statusTextEntreg = lista_SLA_status[1].textContent; // En proceso
                            else if ((tiempo_transito > (lista_limite_tiempo_recoleccion.First().valueSLA / 60.0)))
                                statusTextEntreg = lista_SLA_status[2].textContent; // No cumplio
                            else
                                statusTextEntreg = lista_SLA_status[3].textContent; // Cumplio

                            var esRecuperado = item.orden.ToString().StartsWith("9");
                            return new ViewModelOrdenes
                            {
                                orden = item.orden.ToString(),
                                fecha_orden = String.IsNullOrEmpty(item.fecha_orden.ToString()) ? null : (DateTime?)item.fecha_orden,
                                metodo_compra = item.metodo_compra,
                                ciudad_compra = item.ciudad_compra.ToString(),
                                cliente_nombre = item.cliente_nombre.ToString(),
                                cliente_correo = item.cliente_correo.ToString(),
                                cliente_telefono = String.IsNullOrEmpty(item.cliente_telefono) ? item.cliente_telefono : "",
                                cliente_direccion = item.cliente_direccion.ToString(),
                                piezas = (int?)item.piezas,
                                fecha_recolectada = String.IsNullOrEmpty(item.fecha_recolectada.ToString()) ? null : (DateTime?)item.fecha_recolectada,
                                metodo_entrega = item.metodo_entrega.ToString(),
                                numero_guia = item.numero_guia is null ? string.Empty : item.numero_guia.ToString(),
                                fecha_entrega = String.IsNullOrEmpty(item.fecha_entrega.ToString()) ? null : (DateTime?)item.fecha_entrega,
                                estatus = item.estatus_gnc,
                                total_orden = (decimal?)item.total_orden,
                                tienda_origen = item.tienda_origen.ToString(),
                                tienda_surtido = item.tienda_surtido.ToString(),
                                paqueteria = String.IsNullOrEmpty(item.paqueteria) ? string.Empty : item.paqueteria.ToString(),
                                metodo_pago = (string)item.metodo_pago,

                                // Cálculos
                                tiempo_preparacion = (float)Math.Round(tiempo_preparacion, 2),
                                tiempo_recoleccion = (float)Math.Round(tiempo_recoleccion, 2),
                                tiempo_transito = (float)Math.Round(tiempo_transito, 2),
                                tiempo_total = tiempo_total,

                                estatus_recoleccion = statusTextReco,
                                estatus_carrier = statusTextEntreg,

                                tracking_url = item.tracking_url,
                                id_tienda_surtido = item.id_tienda_surtido.ToString(),
                                distancia = item.distancia,
                                recuperado = esRecuperado
                            };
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

        private async Task<List<ViewModelOrdenes>> ObtenerPedidosPickup(DateTime fechaIni, DateTime fechaFin, string orden, string estatus)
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

                var lista_limite_tiempo_recoleccion = dbIroute.Carrier_Pickup_SLA_Limit.Where(e => e.serviceId == 3 && e.carrierId == 0 && e.active == 1).Take(1).DefaultIfEmpty().ToList();
                var lista_SLA_status = dbIroute.SLA_Status.Where(e => e.active == 1).DefaultIfEmpty().ToList();
                var relCanalVentaTienda = dbIroute.Rel_CanalVentaTienda.ToList();
                var CanalVentaCatalogo = dbIroute.CanalVentaCatalogo.ToList();
                var MetodoPagoCatalogo = dbIroute.MetodoPagoCatalogo.ToList();

                var resultadosBase = (
                    from t1 in db.EOMNotification_HeaderPickUp.Where(w =>
                            (!string.IsNullOrEmpty(orden) && w.OrderNumber == orden)
                            ||
                            (string.IsNullOrEmpty(orden) &&
                                w.OrderDate.HasValue &&
                                w.OrderDate >= fechaIniDate &&
                                w.OrderDate <= fechaFinDate
                            )
                            &&
                            w.MetodoEntrega == "pickup"
                        )
                    from t2 in db.EOMNotification_Detail.Where(o => t1.OrderNumber == o.order_number && (o.supplier_name != "")).OrderByDescending(o => o.fecha_creacion).Take(1).DefaultIfEmpty()
                    from t2Ready in db.EOMNotification_Detail.Where(o => t1.OrderNumber == o.order_number && o.item_status_description == "Processed - Ready for Pickup").OrderByDescending(o => o.fecha_creacion).Take(1).DefaultIfEmpty()
                    from t2Fullfilled in db.EOMNotification_Detail.Where(o => t1.OrderNumber == o.order_number && o.item_status_description == "Fulfilled").OrderByDescending(o => o.fecha_creacion).Take(1).DefaultIfEmpty()
                    from t3 in db.EOMNotification_Header.Where(h => t1.OrderNumber == h.orden_number).OrderByDescending(h => h.fecha_creacion).Take(1).DefaultIfEmpty()
                    select new
                    {
                        t1,
                        t2,
                        t2Ready,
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
                        x.t2Ready,
                        x.t2Fullfilled,
                        x.t3,
                        t4 = tienda,
                        x.customerId
                    };
                }).ToList();

                lista_pickup = resultadosConTienda.Select(x =>
                {
                    var estatusGNC = (
                            x.t2?.item_status_id == "4" ? "Pendiente" :
                            x.t2?.item_status_id == "15" ? "Surtida" :
                            x.t2?.item_status_id == "17" ? "Entregada" :
                            x.t2?.item_status_id == "29" ? "Cancelada" :
                            x.t2?.item_status_description
                        );
                    // Cálculo del tiempo de preparación
                    float tiempoPreparacion = 0f;
                    if (x.t1.OrderDate.HasValue && x.t2Ready?.fecha_creacion.HasValue == true)
                    {
                        DateTime fechaOrden = x.t1.OrderDate.Value;
                        DateTime fechaReady = x.t2Ready.fecha_creacion.Value;

                        // Aplicar ajuste de horarios si hay información de tienda
                        if (x.t4?.opening_hour != null && x.t4?.closing_hour != null)
                        {
                            DateTime fechaOrdenAjustada = AjustarFechaOrdenConHorarios(fechaOrden, x.t4.opening_hour, x.t4.closing_hour);
                            TimeSpan diferencia = fechaReady - fechaOrdenAjustada;
                            tiempoPreparacion = diferencia.TotalHours >= 0 ? (float)diferencia.TotalHours : 0f;
                        }
                        else
                        {
                            // Sin información de tienda, usar cálculo normal
                            TimeSpan diferencia = fechaReady - fechaOrden;
                            tiempoPreparacion = (float)diferencia.TotalHours;
                        }
                    }

                    // Cálculo del tiempo de recolección
                    float tiempoRecoleccion = 0f;
                    if (x.t2Ready?.fecha_creacion.HasValue == true && x.t2Fullfilled?.fecha_creacion.HasValue == true)
                    {
                        DateTime fechaReady = x.t2Ready.fecha_creacion.Value;
                        DateTime fechaFulfilled = x.t2Fullfilled.fecha_creacion.Value;

                        TimeSpan diferencia = fechaFulfilled - fechaReady;
                        tiempoRecoleccion = diferencia.TotalHours >= 0 ? (float)diferencia.TotalHours : 0f;
                    }

                    // Cálculo del tiempo total
                    float tiempoTotal = (float)Math.Round((tiempoPreparacion + tiempoRecoleccion), 2);

                    var statusTextPrepa = "";
                    if (x.t1.OrderDate.HasValue == true && x.t2Ready?.fecha_creacion.HasValue == false && estatusGNC != "Cancelada")
                        statusTextPrepa = lista_SLA_status[1].textContent; // En proceso
                    else if (x.t1.OrderDate.HasValue == false || x.t2Ready?.fecha_creacion.HasValue == false || x.t2Ready?.fecha_creacion.HasValue == null)
                        statusTextPrepa = lista_SLA_status[0].textContent; // N/A
                    else if ((tiempoPreparacion > lista_limite_tiempo_recoleccion.First().valuePickup))
                        statusTextPrepa = lista_SLA_status[2].textContent; // No cumplio
                    else
                        statusTextPrepa = lista_SLA_status[3].textContent; // Cumplio

                    var statusTextEntreg = "";
                    if ((x.t2Ready?.fecha_creacion.HasValue == false && x.t2Fullfilled?.fecha_creacion.HasValue == false) || estatusGNC == "Cancelada")
                        statusTextEntreg = lista_SLA_status[0].textContent; // N/A
                    else if (x.t2Ready?.fecha_creacion.HasValue == true && x.t2Fullfilled?.fecha_creacion.HasValue == null && estatusGNC != "Cancelada")
                        statusTextEntreg = lista_SLA_status[1].textContent; // En proceso
                    else if ((tiempoRecoleccion > (lista_limite_tiempo_recoleccion.First().valueSLA * 24.0)))
                        statusTextEntreg = lista_SLA_status[2].textContent; // No cumplio
                    else
                        statusTextEntreg = lista_SLA_status[3].textContent; // Cumplio

                    var canalVentaId = x.t1.canal_venta == 0
                        ? relCanalVentaTienda
                            .Where(w => w.tienda_id == Convert.ToInt32(x.t1.TiendaId))
                            .Select(w => (int?)w.canal_venta_id) // lo hago nullable para manejar FirstOrDefault
                            .FirstOrDefault() ?? 4
                        : x.t1.canal_venta;
                    var canalVenta = CanalVentaCatalogo
                        .Where(w => w.id == canalVentaId)
                        .Select(w => w.nombreCanal)
                        .FirstOrDefault();
                    var metodoPagoString = MetodoPagoCatalogo.Where(w => w.id == x.t1.MetodoPagoId).Select(w => w.decripcion_tc).FirstOrDefault() ?? "Método no identificado";
                    return new ViewModelOrdenes
                    {
                        orden = x.t1.OrderNumber,
                        fecha_orden = x.t1.OrderDate,
                        metodo_compra = canalVenta,
                        ciudad_compra = x.t1.Ciudad,
                        tienda_origen = x.t1.TiendaId + " - " + x.t1.Tienda,
                        tienda_surtido = (x.t4?.store_code.ToString() ?? "N/A") + " - " + (x.t4?.description ?? "N/A"),
                        cliente_direccion = (x.t4?.address1 ?? "") + ", " + (x.t4?.address2 ?? "") + ", " + (x.t4?.city ?? "") + ", " + (x.t4?.zipcode.ToString() ?? ""),
                        fecha_entrega = x.t2Fullfilled?.fecha_creacion ?? null,
                        id_tienda_surtido = x.t2?.supplier_name,
                        cliente_nombre = x.t1.NombreCliente + " " + x.t1.ApellidoCliente,
                        cliente_telefono = x.t1.TelefonoCliente,
                        cliente_correo = x.t1.CorreoCliente,
                        metodo_pago = metodoPagoString,
                        metodo_entrega = x.t1.MetodoEntrega,
                        piezas = x.t1.TotalPiezas,
                        estatus_id = x.t2?.item_status_id,
                        estatus = estatusGNC,
                        tiempo_preparacion = (float)Math.Round(tiempoPreparacion, 2),
                        tiempo_recoleccion = (float)Math.Round(tiempoRecoleccion, 2),
                        tiempo_total = tiempoTotal,

                        estatus_recoleccion = statusTextPrepa, // Preparación del producto
                        estatus_carrier = statusTextEntreg, // Recolección por parte del cliente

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

        private async Task<List<ViewModelOrdenes>> ObtenerPedidosUTF(DateTime fechaIni, DateTime fechaFin, string orden, string estatus)
        {
            var dbIroute = new iRouteEntities();
            var pedidos = new List<ViewModelOrdenes>();
            List<ViewModelOrdenes> lista_pickup = new List<ViewModelOrdenes>();

            var fechaIniDate = fechaIni;
            var fechaFinDate = fechaFin.AddDays(1);

            /* 17/09/2025
             Si la fecha final incluye el dia actual se le debe de restar un dia.
             La recuperación de pedidos UTF solo aplica para ordenes con fecha de orden anterior a la fecha actual.
             De esta forma se asegura que se haya ejecutado la actualizacion de inventario en EOM.
            */
            if (fechaFinDate >= DateTime.Now)
            {
                fechaFinDate = DateTime.Now.AddDays(-1);
            }
            using (var db = new EOMNotifyEntities())
            {
                try
                {
                    var relCanalVentaTienda = dbIroute.Rel_CanalVentaTienda.ToList();
                    var CanalVentaCatalogo = dbIroute.CanalVentaCatalogo.ToList();
                    // PASO 1: Obtener los headers únicos por orden (último registro)
                    var headersQuery = db.EOMNotification_Header
                        .Where(header => header.order_date.HasValue &&
                                       (
                                       (!string.IsNullOrEmpty(orden) && header.orden_number == orden)
                                        ||
                                       (string.IsNullOrEmpty(orden) &&
                                       header.order_date >= fechaIniDate &&
                                       header.order_date <= fechaFinDate)) &&
                                       header.OrderStatus == "Ordered")
                        .AsEnumerable() // Traer a memoria para hacer el GroupBy
                        .GroupBy(header => header.orden_number)
                        .Select(g => g.OrderByDescending(h => h.fecha_creacion)
                                   .FirstOrDefault())
                        .Where(h => h != null)
                        .ToList();

                    // PASO 2: Obtener los números de orden que queremos procesar
                    var ordenesNumeros = headersQuery.Select(h => h.orden_number).ToList();

                    // 1. Detalles históricos SOLO para validar UTF
                    var detallesHistoricos = db.EOMNotification_Detail
                        .Where(d => ordenesNumeros.Contains(d.order_number))
                        .AsEnumerable()
                        .GroupBy(d => d.order_number)
                        .Where(g => g.Any(x => x.item_status_id == "40")) // ALGUNA VEZ UTF
                        .SelectMany(g => g)
                        .ToList();

                    // 2. Último estatus REAL (sin filtro de fecha)
                    var detallesValidos = detallesHistoricos
                        .GroupBy(d => d.order_number)
                        .Select(g => g.OrderByDescending(x => x.fecha_creacion).FirstOrDefault())
                        .Where(d => d != null)
                        .ToList();

                    // Filtrar headers que tienen detalles válidos
                    var ordenesConDetalles = detallesValidos.Select(d => d.order_number).Distinct().ToList();
                    var headersFinales = headersQuery.Where(h => ordenesConDetalles.Contains(h.orden_number)).ToList();

                    // PASO 4: Para cada header, obtener el detalle más reciente
                    var resultadosBase = new List<dynamic>();

                    foreach (var header in headersFinales)
                    {
                        // Obtener el último detalle para esta orden
                        var ultimoDetalle = detallesValidos
                            .FirstOrDefault(d => d.order_number == header.orden_number);

                        // Calcular total de piezas para esta orden
                        var totalPiezas = db.EOMNotification_Detail
                            .Where(o => o.order_number == header.orden_number)
                            .ToList() // Traer a memoria para hacer el GroupBy
                            .GroupBy(o => o.sku)
                            .Sum(g => g.Sum(x => x.quantity));

                        resultadosBase.Add(new
                        {
                            t1 = header,
                            t2 = ultimoDetalle,
                            totalPiezas = totalPiezas
                        });
                    }

                    // PASO 5: Ordenar por fecha de orden
                    var resultadosOrdenados = resultadosBase
                        .OrderByDescending(x => x.t1.order_date)
                        .ToList();

                    // PASO 6: Crear los ViewModels
                    lista_pickup = resultadosOrdenados.Select(x =>
                    {
                        float? horasTotal = null;
                        if (x.t1.order_date != null)
                        {
                            TimeSpan diferencia = x.t2.fecha_creacion - x.t1.order_date;
                            horasTotal = (float)diferencia.TotalHours;
                        }

                        var canalVentaId = relCanalVentaTienda
                        .Where(w => w.tienda_id == Convert.ToInt32(x.t1.affiliate_externalid))
                        .Select(w => (int?)w.canal_venta_id) // lo hago nullable para manejar FirstOrDefault
                        .FirstOrDefault() ?? 4;
                        var canalVenta = CanalVentaCatalogo
                            .Where(w => w.id == canalVentaId)
                            .Select(w => w.nombreCanal)
                            .FirstOrDefault();

                        var esRecuperado = x.t1.orden_number.ToString().StartsWith("9");

                        return new ViewModelOrdenes
                        {
                            orden = x.t1.orden_number,
                            fecha_orden = x.t1.order_date ?? fechaIniDate,
                            metodo_compra = canalVenta,
                            ciudad_compra = "",
                            tienda_origen = x.t1.affiliate_externalid,
                            tienda_surtido = "",
                            cliente_direccion = "",
                            id_tienda_surtido = x.t2?.supplier_name,
                            cliente_nombre = x.t1.customer_firstname + " " + x.t1.customer_lastname,
                            cliente_telefono = null,
                            cliente_correo = x.t1.customer_email,
                            metodo_pago = null,
                            metodo_entrega = "UTF",
                            piezas = x.totalPiezas,
                            estatus_id = x.t2?.item_status_id,
                            estatus = (
                                x.t2?.item_status_id == "4" ? "Pendiente" :
                                x.t2?.item_status_id == "15" ? "Surtida" :
                                x.t2?.item_status_id == "17" ? "Entregada" :
                                x.t2?.item_status_id == "29" ? "Cancelada" :
                                x.t2?.item_status_description
                            ),
                            tiempo_preparacion = 0f,
                            tiempo_recoleccion = 0f,
                            tiempo_transito = 0f,
                            tiempo_total = 0f,
                            total_orden = (decimal?)x.t1.order_total,
                            recuperado = esRecuperado
                        };
                    }).ToList();

                    if (lista_pickup != null)
                    {
                        pedidos.AddRange(lista_pickup);
                    }
                }
                catch (Exception ex)
                {
                    // Log del error para debugging
                    System.Diagnostics.Debug.WriteLine($"Error en ObtenerPedidosUTF: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                    throw; // Re-throw para mantener el comportamiento original
                }
            }

            return pedidos;
        }

        private async Task<List<ViewModelOrdenes>> ObtenerPedidosNextDay(DateTime fechaIni, DateTime fechaFin, string orden)
        {
            try
            {
                var pedidos = new List<ViewModelOrdenes>();

                using (var db = new iRouteEntities())
                {
                    var fechaIniDate = fechaIni.Date;
                    var fechaFinDate = fechaFin.Date;

                    // Consulta LINQ equivalente al SQL
                    var query = from ph in db.PedidoHeader_Alterno
                                where ph.status_id == 9 &&
                                (
                                    // Si se proporciona no_pedido, buscar solo por pedido
                                    (!string.IsNullOrEmpty(orden) && ph.no_pedido == orden)
                                    ||
                                       // Si NO se proporciona no_pedido, buscar por rango de fechas
                                       (string.IsNullOrEmpty(orden) &&
                                       ph.create_date >= fechaIniDate &&
                                       ph.create_date <= fechaFinDate)
                                )
                                join cvc in db.CanalVentaCatalogo on ph.sales_channel equals cvc.id into cvcJoin
                                from cvc in cvcJoin.DefaultIfEmpty()
                                join mpc in db.MetodoPagoCatalogo on ph.payment_type_id equals mpc.id into mpcJoin
                                from mpc in mpcJoin.DefaultIfEmpty()
                                join tio in db.Tienda on ph.externalAff_id equals tio.store_code into tioJoin
                                from tio in tioJoin.DefaultIfEmpty()
                                join ti in db.Tienda on ph.id_tienda_origen equals ti.store_code into tiJoin
                                from ti in tiJoin.DefaultIfEmpty()
                                join ext in db.ExternalDestination_Alterno on ph.no_pedido equals ext.no_pedido
                                join estPd in db.EstatusPedido on ph.status_id equals estPd.id
                                //where (string.IsNullOrEmpty(orden) &&
                                //      ext.fecha_creacion.HasValue &&
                                //      System.Data.Entity.DbFunctions.TruncateTime(ext.fecha_creacion.Value) >= fechaIniDate &&
                                //      System.Data.Entity.DbFunctions.TruncateTime(ext.fecha_creacion.Value) <= fechaFinDate)
                                //      || !string.IsNullOrEmpty(orden)
                                select new
                                {
                                    ph,
                                    ext,
                                    tio,
                                    ti,
                                    cvc,
                                    mpc,
                                    estPd
                                };

                    var resultados = query.ToList();

                    // Obtener límites de SLA
                    var lista_limite_tiempo_recoleccion = db.Carrier_Pickup_SLA_Limit
                        .Where(e => e.serviceId == 4 && e.carrierId == 0 && e.active == 1) // Ajusta serviceId según tu configuración
                        .Take(1)
                        .DefaultIfEmpty()
                        .ToList();

                    var lista_SLA_status = db.SLA_Status
                        .Where(e => e.active == 1)
                        .DefaultIfEmpty()
                        .ToList();

                    if (resultados.Any())
                    {
                        pedidos = resultados.Select(item =>
                        {
                            // Calcular tiempos (ajusta según la lógica de negocio de NextDay)
                            var tiempo_preparacion = 0f;
                            var tiempo_recoleccion = 0f;
                            var tiempo_transito = 0f;


                            var tiempo_total = (float)Math.Round((tiempo_preparacion + tiempo_recoleccion + tiempo_transito), 2);
                            var statusTextReco = "";
                            var statusTextEntreg = "";

                            return new ViewModelOrdenes
                            {
                                orden = item.ph.no_pedido,
                                fecha_orden = item.ph.create_date,
                                metodo_compra = item.cvc?.nombreCanal,
                                ciudad_compra = item.tio?.city ?? "",
                                cliente_nombre = (item.ext.nombre ?? "") + " " + (item.ext.apellido ?? ""),
                                cliente_correo = item.ext.email,
                                cliente_telefono = item.ext.telefono ?? "",
                                cliente_direccion = (item.ext.address1 ?? "") + ", " +
                                                  (item.ext.ciudad ?? "") + ", " +
                                                  (item.ext.codigo_postal ?? ""),
                                piezas = item.ph.cantidad_articulos,
                                fecha_recolectada = null,
                                metodo_entrega = "Next day",
                                numero_guia = string.Empty,
                                fecha_entrega = null,
                                estatus = "Espera next day",
                                total_orden = item.ph.total_pedido,
                                tienda_origen = (item.ti?.store_code.ToString() ?? "") + " - " + (item.ti?.description ?? ""),
                                tienda_surtido = (item.tio?.store_code.ToString() ?? "") + " - " + (item.tio?.description ?? ""),
                                paqueteria = string.Empty,
                                metodo_pago = item.mpc?.decripcion_tc,

                                // Cálculos
                                tiempo_preparacion = (float)Math.Round(tiempo_preparacion, 2),
                                tiempo_recoleccion = (float)Math.Round(tiempo_recoleccion, 2),
                                tiempo_transito = (float)Math.Round(tiempo_transito, 2),
                                tiempo_total = tiempo_total,

                                estatus_recoleccion = statusTextReco,
                                estatus_carrier = statusTextEntreg,

                                tracking_url = null,
                                id_tienda_surtido = item.tio?.store_code.ToString(),

                                recuperado = false // Ajusta según tu lógica de negocio
                            };
                        }).ToList();
                    }
                }

                System.Diagnostics.Debug.WriteLine($"Pedidos NextDay encontrados: {pedidos.Count}");
                return pedidos;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en ObtenerPedidosNextDay: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                Console.WriteLine("Error: " + ex.Message);
                return new List<ViewModelOrdenes>();
            }
        }
        private async Task<List<ViewModelOrdenes>> ObtenerPedidosEnEsperaConversion(DateTime fechaIni, DateTime fechaFin, string orden, string estatus)
        {
            if (estatus != "all" && estatus != "9")
                return new List<ViewModelOrdenes>();

            var pedidos = new List<ViewModelOrdenes>();

            using (var db = new iRouteEntities())
            {
                var fechaIniDate = fechaIni.Date;
                var fechaFinDate = fechaFin.Date.AddDays(1); // incluir todo el día final

                var query = db.PedidoHeader_Alterno
                    .Where(ph =>
                        ph.status_id == 9 &&
                        (
                            // Si viene número de orden, buscar solo esa
                            (!string.IsNullOrEmpty(orden) && ph.no_pedido == orden)
                            ||
                            // Si NO viene orden, filtrar por rango de fechas
                            (string.IsNullOrEmpty(orden) &&
                             ph.create_date >= fechaIniDate &&
                             ph.create_date < fechaFinDate)
                        )
                    )
                    .ToList();

                pedidos = query.Select(ph => new ViewModelOrdenes
                {
                    orden = ph.no_pedido,
                    fecha_orden = ph.create_date,
                    metodo_entrega = "Conversion",
                    estatus = "En espera de conversión",
                    estatus_id = "9",
                    total_orden = ph.total_pedido,

                    tienda_origen = ph.id_tienda_origen.ToString(),
                    tienda_surtido = "Sin tienda de surtido",

                    cliente_nombre = null,
                    cliente_correo = null,
                    cliente_telefono = null,
                    cliente_direccion = null,

                    piezas = ph.cantidad_articulos,
                    metodo_compra = null,
                    metodo_pago = null,

                    tiempo_preparacion = 0f,
                    tiempo_recoleccion = 0f,
                    tiempo_transito = 0f,
                    tiempo_total = 0f,

                    recuperado = false
                }).ToList();
            }

            return pedidos;
        }

        public ActionResult DetalleOrdenUTF(string No_pedido, string email, OrderServ.Orders orden_eom)
        {
            VMOrdRec detalle = new VMOrdRec();
            detalle.Productos = new List<VMdetprod>();  // Inicializamos la lista de productos
            try
            {
                if (orden_eom.order == null)
                {
                    orden_eom = ObtenerOrdenUTF(No_pedido);
                }

                if (orden_eom.order != null)
                {
                    detalle.No_pedido = orden_eom.order.OrderExternalOrderID;
                    detalle.OrderStatus = orden_eom.order.OrderStatus;
                    detalle.Order_date = Convert.ToDateTime(orden_eom.order.OrderDate);
                    detalle.Order_type = orden_eom.order.OrderType;
                    detalle.Email = orden_eom.order.OrderCustomer == null ? email : orden_eom.order.OrderCustomer.CustomerEmail;
                    detalle.Nombres = orden_eom.order.FirstName;
                    detalle.Apellidos = orden_eom.order.LastName;
                    detalle.Total = Convert.ToDecimal(orden_eom.order.OrderAmountTotal);

                    if (orden_eom.order.orderItems != null)
                    {
                        // Agregar cada producto a la lista
                        foreach (var producto in orden_eom.order.orderItems.item)
                        {
                            VMdetprod Productos = new VMdetprod();

                            Productos.SKU = producto.ItemProduct.ProductPartNo;
                            Productos.Descripcion = producto.ItemProduct.ProductCode;
                            Productos.Estatus = producto.ItemStatus;
                            Productos.Cantidad = Int32.Parse(producto.ItemQuantity);
                            Productos.Precio = String.IsNullOrEmpty(producto.ItemPrice) ? 0.00M : Decimal.Parse(producto.ItemPrice);
                            Productos.TotalProducto = String.IsNullOrEmpty(producto.ItemTotal) ? 0.00M : Decimal.Parse(producto.ItemTotal);

                            detalle.Productos.Add(Productos);
                        }
                    }
                }
                else
                {
                    detalle.No_pedido = "Pedido no encontrado"; // Si no se encuentra, muestra un mensaje alternativo
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error " + ex);
            }


            return PartialView(detalle);
        }


        // Método para calcular tiempo de preparación
        private float CalcularTiempoPreparacion(DateTime? fechaOrden, DateTime? fechaSurtido, string openingHour, string closingHour)
        {
            if (fechaOrden == null || fechaSurtido == null || string.IsNullOrEmpty(openingHour) || string.IsNullOrEmpty(closingHour))
                return 0f;

            DateTime fechaOrdenAjustada = AjustarFechaOrdenSegunHorario(fechaOrden.Value, openingHour, closingHour);
            TimeSpan diferencia = fechaSurtido.Value - fechaOrdenAjustada;
            return (float)diferencia.TotalHours;
        }

        // Método para calcular tiempo de recolección
        private float CalcularTiempoRecoleccion(DateTime? fechaSurtido, DateTime? fechaRecolectada)
        {
            if (fechaSurtido == null)
                return 0f;
            else if (fechaSurtido != null && fechaRecolectada == null)
                fechaRecolectada = DateTime.Now;

            TimeSpan diferencia = fechaRecolectada.Value - fechaSurtido.Value;
            return (float)diferencia.TotalHours;
        }

        // Método para calcular tiempo en tránsito
        private float CalcularTiempoTransito(DateTime? fechaRecolectada, DateTime? fechaEntrega)
        {
            if (fechaRecolectada == null)
                return 0f;
            else if (fechaRecolectada != null && fechaEntrega == null)
                fechaEntrega = DateTime.Now;

            TimeSpan diferencia = fechaEntrega.Value - fechaRecolectada.Value;
            return (float)diferencia.TotalHours;
        }

        // Método para calcular tiempo total
        private float CalcularTiempoTotal(DateTime? fechaOrden, DateTime? fechaSurtido, DateTime? fechaRecolectada, DateTime? fechaEntrega, string openingHour, string closingHour)
        {
            if (fechaOrden == null || fechaEntrega == null || string.IsNullOrEmpty(openingHour) || string.IsNullOrEmpty(closingHour))
                return 0f;

            DateTime fechaOrdenAjustada = AjustarFechaOrdenSegunHorario(fechaOrden.Value, openingHour, closingHour);
            TimeSpan diferencia = fechaEntrega.Value - fechaOrdenAjustada;
            return (float)diferencia.TotalHours;
        }

        // Método para ajustar la fecha de orden según horarios de tienda
        private DateTime AjustarFechaOrdenSegunHorario(DateTime fechaOrden, string openingHour, string closingHour)
        {
            // Convertir strings a enteros para las horas
            if (!int.TryParse(openingHour, out int horaApertura) || !int.TryParse(closingHour, out int horaCierre))
                return fechaOrden; // Si no se pueden convertir, retornar fecha original

            int horaOrden = fechaOrden.Hour;

            // Caso 1: Orden realizada antes de la apertura
            if (horaOrden < horaApertura)
            {
                // Ajustar a la hora de apertura del mismo día
                return new DateTime(fechaOrden.Year, fechaOrden.Month, fechaOrden.Day, horaApertura, 0, 0);
            }

            // Caso 2: Orden realizada después del cierre
            if (horaOrden >= horaCierre)
            {
                // Ajustar al siguiente día a la hora de apertura
                DateTime siguienteDia = fechaOrden.AddDays(1);
                return new DateTime(siguienteDia.Year, siguienteDia.Month, siguienteDia.Day, horaApertura, 0, 0);
            }

            // Caso 3: Orden realizada en horario de apertura
            return fechaOrden;
        }

        // Método para convertir formato hh:mm a entero (solo hora)
        private string ConvertirHoraFormatoHHMM(string horaFormato)
        {
            if (string.IsNullOrEmpty(horaFormato))
                return null;

            // Dividir por ':' y tomar solo la parte de las horas
            string[] partes = horaFormato.Split(':');
            if (partes.Length >= 1)
            {
                return partes[0]; // Retornar solo la hora
            }

            return null;
        }

        // Método para ajustar fecha con formato hh:mm (sobrecarga para Express)
        private DateTime AjustarFechaOrdenSegunHorarioExpress(DateTime fechaOrden, string openingHour, string closingHour)
        {
            // Convertir formato hh:mm a solo hora
            string horaAperturaStr = ConvertirHoraFormatoHHMM(openingHour);
            string horaCierreStr = ConvertirHoraFormatoHHMM(closingHour);

            // Usar el método original con los valores convertidos
            return AjustarFechaOrdenSegunHorario(fechaOrden, horaAperturaStr, horaCierreStr);
        }

        // Métodos de cálculo para Express (con conversión de formato)
        private float CalcularTiempoPreparacionExpress(DateTime? fechaOrden, DateTime? fechaSurtido, string openingHour, string closingHour)
        {
            if (fechaOrden == null || fechaSurtido == null || string.IsNullOrEmpty(openingHour) || string.IsNullOrEmpty(closingHour))
                return 0f;

            DateTime fechaOrdenAjustada = AjustarFechaOrdenSegunHorarioExpress(fechaOrden.Value, openingHour, closingHour);
            TimeSpan diferencia = fechaSurtido.Value - fechaOrdenAjustada;
            return (float)diferencia.TotalHours;
        }

        private float CalcularTiempoTotalExpress(DateTime? fechaOrden, DateTime? fechaEntrega, string openingHour, string closingHour)
        {
            if (fechaOrden == null || fechaEntrega == null || string.IsNullOrEmpty(openingHour) || string.IsNullOrEmpty(closingHour))
                return 0f;

            DateTime fechaOrdenAjustada = AjustarFechaOrdenSegunHorarioExpress(fechaOrden.Value, openingHour, closingHour);
            TimeSpan diferencia = fechaEntrega.Value - fechaOrdenAjustada;
            return (float)diferencia.TotalHours;
        }

        // Método para parsear horarios de tienda (maneja múltiples formatos)
        private TimeSpan ParsearHorarioTienda(object horario, TimeSpan defaultValue)
        {
            if (horario == null)
                return defaultValue;

            string horarioStr = horario.ToString();

            // Intentar parsear como TimeSpan (formato HH:mm)
            if (TimeSpan.TryParse(horarioStr, out TimeSpan result))
                return result;

            // Intentar parsear como entero (solo hora)
            if (int.TryParse(horarioStr, out int hora))
                return new TimeSpan(hora, 0, 0);

            return defaultValue;
        }

        // Método para ajustar fecha de orden considerando horarios de tienda (genérico)
        private DateTime AjustarFechaOrdenConHorarios(DateTime fechaOrden, object openingHour, object closingHour)
        {
            TimeSpan horarioApertura = ParsearHorarioTienda(openingHour, new TimeSpan(10, 0, 0));
            TimeSpan horarioCierre = ParsearHorarioTienda(closingHour, new TimeSpan(21, 0, 0));

            TimeSpan horaOrden = fechaOrden.TimeOfDay;

            // Condición 1: Si la orden se hizo antes del horario de apertura
            if (horaOrden < horarioApertura)
            {
                return fechaOrden.Date.Add(horarioApertura);
            }
            // Condición 2: Si la orden se hizo después del horario de cierre
            else if (horaOrden > horarioCierre)
            {
                return fechaOrden.Date.AddDays(1).Add(horarioApertura);
            }
            // Condición 3: Orden dentro del horario de la tienda
            else
            {
                return fechaOrden;
            }
        }
    }
}
