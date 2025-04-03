using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Globalization;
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

namespace TorreControl.Controllers
{
    public class EnvioEstandarController : Controller
    {
        public SqlConnection conn = null;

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

        public ActionResult ConsultaPedidosUrl()
        {
            return View();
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
                OrderServ.GetConfiguration conf = new OrderServ.GetConfiguration();
                var client_name = conf.GetClientName_EOM();
                var guid_soap = conf.GetGUID_EOM();

                OrderServ.Orders result;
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
                    // Fallo - intenta de nuevo 
                    OrderServiceSoapClient client1 = new OrderServiceSoapClient();
                    var exist = client.GetOrderByOrderNumber(client_name, guid_soap, no_pedido, "");
                    string xml = exist.OuterXml;

                    var serializer = new XmlSerializer(typeof(OrderServ.Orders));

                    using (TextReader reader = new StringReader(xml))
                    {
                        result = (OrderServ.Orders)serializer.Deserialize(reader);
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

        public ActionResult ConsultaOrdenes(int? op, DateTime? prmFechaIni = null, DateTime? prmFechaFin = null)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
                return RedirectToAction("LogIn");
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
            if (op != null)
                ViewBag.op = op;
            else
                ViewBag.op = 0;


            List<PedidoHeader> pedidos = new List<PedidoHeader>();
            List<ViewModelOrdenes> headers = new List<ViewModelOrdenes>();

			try
			{
				//consulta pedidos Estandar-Shipping
				using (var db = new iPickEntities())
				{
                    var vlEstatus = new List<SelectListItem>();
                    vlEstatus.Add(new SelectListItem { Value = "all", Text = "Todos" });
                    var lista_estatus = db.EstatusGNC.ToList();
                    foreach (var item in lista_estatus)
                    {
                        vlEstatus.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.estatus_gnc });
                    }
                   //var vlEstatus = db.EstatusGNC.Select
                   // (x => new SelectListItem { Value = x.Id.ToString(), Text = x.estatus_gnc }).ToList();

                    ViewData["Estatus"] = vlEstatus;


					var lista_pedidos_ipick = db.SpOrdersDetail_Estandar(fechaIni.ToString("s"), fechaFin.ToString("s"), null, null).ToList();

					if (lista_pedidos_ipick != null)
					{
						foreach (var item in lista_pedidos_ipick)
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
                            pedido.total_orden = (decimal?)Convert.ToDecimal(String.Format("{0:0.00}", item.total_orden));
                            pedido.tienda_origen = item.tienda_origen.ToString();
							pedido.tienda_surtido = item.tienda_surtido.ToString();
							// RequestId--> 18
							pedido.paqueteria = String.IsNullOrEmpty(item.paqueteria) ? string.Empty : item.paqueteria.ToString();
							pedido.metodo_pago = (string)item.metodo_pago;
							////t1_orden = dr.GetValue(21).ToString(),
							pedido.tiempo_preparacion =  (float)(Convert.ToDouble(String.Format("{0:0.00}", 
                                    (String.IsNullOrEmpty(item.TO2_surtido.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO2_surtido.ToString()))
							        + (String.IsNullOrEmpty(item.TO3_generacion_guia.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.TO3_generacion_guia.ToString()))
                                    )));
							pedido.tiempo_recoleccion = (float)(Convert.ToDouble(String.Format("{0:0.00}",
                                String.IsNullOrEmpty(item.T4_Tiempo_de_recoleccion.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T4_Tiempo_de_recoleccion.ToString()))));
							pedido.tiempo_transito = (float)(Convert.ToDouble(String.Format("{0:0.00}",String.IsNullOrEmpty(item.T5_Tiempo_de_tránsito.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.T5_Tiempo_de_tránsito.ToString()))));
							pedido.sla_promesa = item.entregados_a_tiempo_gnc.ToString();
							//orden_perfecta = dr.GetValue(28).ToString(),
							pedido.tiempo_total = (float)(Convert.ToDouble(String.Format("{0:0.00}", String.IsNullOrEmpty(item.Tiempo_Real.ToString()) == true ? decimal.Parse("0.0") : decimal.Parse(item.Tiempo_Real.ToString()))));
							pedido.id_tienda_surtido = item.id_tienda_surtido;
							headers.Add(pedido);
						}
					}

				}

                //consulta pedidos Express
                using (var db = new iRouteEntities())
                {
                    var lista_pedidos_iroute = db.spOrdersDetail_Express(fechaIni.ToString("s"), fechaFin.ToString("s"), null, null).ToList();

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
            catch (Exception ex)
            {
                return View(headers);
            }
            TempData["ordenes_result"] = JsonConvert.SerializeObject(headers);
            ViewBag.FechaIni = "" + fechaIni.Year.ToString() + "-" + fechaIni.Month.ToString("D2") + "-" + fechaIni.Day.ToString("D2");
            ViewBag.FechaFin = "" + fechaFin.Year.ToString() + "-" + fechaFin.Month.ToString("D2") + "-" + fechaFin.Day.ToString("D2");

            return View(headers);
        }

        public ActionResult ConsultaOrdenesRefresh(string orden, DateTime prmFechaIni, DateTime prmFechaFin, string sel_estatus, string sel_metodo)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
                return RedirectToAction("LogIn");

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
            int? sel_estatus_int = sel_estatus == "all" ? (int?)null: Int32.Parse(sel_estatus);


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
                if (sel_metodo == "all" || sel_metodo == "shipping") { 
                //consulta pedidos Estandar-Shipping
                using (var db = new iPickEntities())
                {
                    //var vlEstatus = db.EstatusGNC.Select
                    //    (x => new SelectListItem { Value = x.Id.ToString(), Text = x.estatus_gnc }).ToList();
                    //ViewData["Estatus"] = vlEstatus;


                    var lista_pedidos_ipick = db.SpOrdersDetail_Estandar(fechaIni.ToString("s"), fechaFin.ToString("s"), orden, sel_estatus_int).ToList();

                    if (lista_pedidos_ipick != null)
                    {
                        foreach (var item in lista_pedidos_ipick)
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
                        var lista_pedidos_iroute = db.spOrdersDetail_Express(fechaIni.ToString("s"), fechaFin.ToString("s"), orden, Int32.Parse(sel_estatus)).ToList();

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
            }
            catch (Exception ex)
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
                return RedirectToAction("LogIn");

			// Call UpdateModel and let it do it's magic.
			if (modelo != null) {
				UpdateModel(modelo);
				if (modelo.metodo_entrega == "express")
				{
					// Agregar productos de pedido express
					using (var db = new iRouteEntities())
					{
						var productos = (
						from pd in db.PedidoDetail
						join inv in db.Inventario on pd.sku equals inv.sku
						where (pd.no_pedido == modelo.orden && inv.store == Int32.Parse(modelo.id_tienda_surtido))
						select new ViewModelOrdenProduct
						{
							sku = pd.sku,
							descripcion = db.Producto.Where(w => w.sku == pd.sku).Select(s => s.description).FirstOrDefault(),
							qttyOrdered = (int)pd.cantidad,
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
								vmprod.inventario_disponible = item.inventario_disponible;
								modelo.products.Add(item);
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
                                modelo.products.Add(new ViewModelOrdenProduct()
                                {
                                    sku = dr.GetValue(1).ToString(),
                                    descripcion = dr.GetValue(2).ToString(),
                                    qttyOrdered = (int?)dr.GetValue(4),
                                    inventario_disponible = (int?)dr.GetValue(5)
                                });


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

						if (lista_track != null) {
                            modelo.tracking = new List<ViewModelOrdenTracking>();

							foreach (var item in lista_track) {
                                modelo.tracking.Add(new ViewModelOrdenTracking()
                                {
                                    no_pedido = item.pedido,
                                    fecha_reg = item.fecha_reg,
                                    CodeEvent= item.CodeEvent,
                                    descripcion_evento = item.EventDesc,
									extra = item.EventDesc2
                                });
                            }
                        }
					}

                }
				else if (modelo.metodo_entrega == "pickup") { 
				 //PENDIENTE

				}
            }


		

            return View(modelo);
        }


    }
}
