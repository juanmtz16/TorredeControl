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
        //public ActionResult ConsultaOrdenes()
        //{
        //    return View();
        //}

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


        public ActionResult ConsultaOrdenes(int? op, DateTime? prmFechaIni=null, DateTime? prmFechaFin = null)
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
            List<ViewModelOrdenesDistancia> headers = new List<ViewModelOrdenesDistancia>();

            using (var db = new iRouteEntities())
            {
                pedidos = db.PedidoHeader.Where(w => w.status_id == 9 && (w.last_update >= fechaIni && w.last_update <= fechaFin) || w.status_id == 10 && w.last_update >= fechaIni && w.last_update <= fechaFin).ToList();

                foreach (var reg in pedidos)
                {
                    HistoricoEstatusRappi historico = new HistoricoEstatusRappi();

                    historico = db.HistoricoEstatusRappi.Where(w => w.no_pedido == reg.no_pedido && w.estatus_rappi == "9").FirstOrDefault();

                    if (historico == null)
                    {
                        ViewModelOrdenesDistancia header = new ViewModelOrdenesDistancia();
                        ExternalDestination external = new ExternalDestination();
                        external = db.ExternalDestination.Where(w => w.no_pedido == reg.no_pedido).FirstOrDefault();
                        header.Orden = reg.no_pedido;
                        header.Tienda_ID = reg.id_tienda_origen;
                        if (reg.id_tienda_origen != 0 || reg.id_tienda_origen != null)
                            header.TiendaAsignada = header.Tienda_ID + " - " + db.Tienda.Where(w => w.store_code == reg.id_tienda_origen).Select(s => s.description).FirstOrDefault();
                        else
                            header.TiendaAsignada = "No tiene Tienda asignada";
                        header.Piezas = reg.cantidad_articulos;
                        DateTime vlFechaComprada = (DateTime)external.fecha_creacion;
                        header.FechaComprada = vlFechaComprada;
                        header.FechaAceptado = reg.acepted_date;
                        header.FechaEntrega = reg.last_update;
                        header.Distancia = Math.Round(decimal.Parse(reg.distancia, CultureInfo.InvariantCulture), 2);
                        header.Motivo = db.LogCancelacion.Where(w => w.no_pedido == header.Orden).Select(s => s.motivo).ToList().LastOrDefault();
                        if (reg.id_tienda_origen != 0 && reg.id_tienda_origen != null)
                        {
                            using (var merch = new me_xpr_01Entities())
                            {
                                string vlstorecode = Convert.ToInt32(reg.id_tienda_origen).ToString("D4");

                                ATARI_LOCATION_REGION_ZONE_V region_zona = new ATARI_LOCATION_REGION_ZONE_V();
                                region_zona = merch.ATARI_LOCATION_REGION_ZONE_V.Where(w => w.location_code == vlstorecode).FirstOrDefault();
                                header.Region = region_zona.Region;
                                header.Zona = region_zona.Zona;
                            }
                        }

                        ViewBag.Status_ID = reg.status_id;

                        headers.Add(header);
                    }
                }
            }

            ViewBag.FechaIni = "" + fechaIni.Year.ToString() + "-" + fechaIni.Month.ToString("D2") + "-" + fechaIni.Day.ToString("D2");
            ViewBag.FechaFin = "" + fechaFin.Year.ToString() + "-" + fechaFin.Month.ToString("D2") + "-" + fechaFin.Day.ToString("D2");

            return View(headers);
        }


    }
}
