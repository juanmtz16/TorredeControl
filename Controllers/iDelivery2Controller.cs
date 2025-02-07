using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using TorreControl.Models;

namespace TorreControl.Controllers
{
    public class iDelivery2Controller : Controller
    {
        // GET: iDelivery2
        public ActionResult Index()
        {
            if (HttpContext.Session["Usuario_ID"] == null)
                return RedirectToAction("LogIn", "Home");
            List<ViewModeliDeliveryAlterno> list = new List<ViewModeliDeliveryAlterno>();
            List<PedidoHeader_Alterno> header = new List<PedidoHeader_Alterno>();
            try
            {
                using (var db = new iRouteEntities())
                {
                    header = db.PedidoHeader_Alterno.Where(w => w.status_id == 3).ToList();

                    foreach (var item in header)
                    {
                        ViewModeliDeliveryAlterno reg = new ViewModeliDeliveryAlterno();
                        ExternalDestination_Alterno destination = new ExternalDestination_Alterno();

                        destination = db.ExternalDestination_Alterno.Where(w => w.no_pedido == item.no_pedido).FirstOrDefault();

                        reg.Cliente = destination.nombre + " " + destination.apellido;
                        reg.Correo = destination.email;
                        reg.Telefono = destination.telefono;
                        reg.Cant = Convert.ToInt32(item.cantidad_articulos);
                        reg.Orden = item.no_pedido;
                        reg.Monto = Math.Round(Convert.ToDecimal(item.total_pedido), 2);

                        list.Add(reg);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return View(list);
        }

        public ActionResult Detalle(string no_pedido)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
                return RedirectToAction("LogIn", "Home");

            List<ViewModelDetalle> list = new List<ViewModelDetalle>();

            try
            {
                List<PedidoDetail_Alterno> detail_Alternos = new List<PedidoDetail_Alterno>();
                using (var db = new iRouteEntities())
                {
                    detail_Alternos = db.PedidoDetail_Alterno.Where(w => w.no_pedido == no_pedido).ToList();

                    foreach (var item in detail_Alternos)
                    {
                        ViewModelDetalle reg = new ViewModelDetalle();

                        reg.sku = item.sku;
                        reg.precio = item.precio;
                        reg.Descripcion = db.Producto.Where(w => w.sku == item.sku).Select(s => s.description).FirstOrDefault().ToString();
                        reg.cantidad = item.cantidad;

                        list.Add(reg);
                    }
                }
                ViewBag.no_pedido = no_pedido;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return View(list);
        }

        public ActionResult DetalleCliente(string no_pedido)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
                return RedirectToAction("LogIn", "Home");
            ExternalDestination_Alterno external = new ExternalDestination_Alterno();
            List<ViewModelDetalle> list = new List<ViewModelDetalle>();
            List<PedidoDetail_Alterno> detail_Alternos = new List<PedidoDetail_Alterno>();
            try
            {
                using (var db = new iRouteEntities())
                {
                    external = db.ExternalDestination_Alterno.Where(w => w.no_pedido == no_pedido).FirstOrDefault();

                    detail_Alternos = db.PedidoDetail_Alterno.Where(w => w.no_pedido == no_pedido).ToList();

                    foreach (var item in detail_Alternos)
                    {
                        ViewModelDetalle reg = new ViewModelDetalle();

                        reg.sku = item.sku;
                        reg.precio = Math.Round((decimal)item.precio,2);
                        reg.Descripcion = db.Producto.Where(w => w.sku == item.sku).Select(s => s.description).FirstOrDefault().ToString();
                        reg.cantidad = item.cantidad;

                        list.Add(reg);
                    }

                    ViewBag.DetalleAlterno = list;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return View(external);
        }

        public ActionResult Aceptar(string no_pedido)
        {
            try
            {
                PedidoHeader_Alterno pedidoHeader = new PedidoHeader_Alterno();
                using (var db = new iRouteEntities())
                {
                    pedidoHeader = db.PedidoHeader_Alterno.Where(w => w.no_pedido == no_pedido).FirstOrDefault();

                    if (pedidoHeader.status_id == 3)
                    {
                        pedidoHeader.status_id = 4;
                        pedidoHeader.last_update = DateTime.Now;

                        LogEstatusTienda_Alterno log = new LogEstatusTienda_Alterno()
                        {
                            no_pedido = no_pedido,
                            status_id = 4,
                            motivo = "Aceptado SAC",
                            fecha = pedidoHeader.last_update,
                            detalle = "Fue Aceptado por Servicio al Cliente"
                        };

                        db.LogEstatusTienda_Alterno.Add(log);

                        db.SaveChanges();

                        return Json(1, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json("Ya no esta disponible para Express", JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Rechazar(string no_pedido)
        {
            try
            {
                PedidoHeader_Alterno pedidoHeader = new PedidoHeader_Alterno();
                using (var db = new iRouteEntities())
                {
                    pedidoHeader = db.PedidoHeader_Alterno.Where(w => w.no_pedido == no_pedido).FirstOrDefault();

                    if (pedidoHeader.status_id == 3)
                    {
                        pedidoHeader.status_id = 5;
                        pedidoHeader.last_update = DateTime.Now;

                        LogEstatusTienda_Alterno log = new LogEstatusTienda_Alterno()
                        {
                            no_pedido = no_pedido,
                            status_id = 5,
                            motivo = "Rechazado SAC",
                            fecha = pedidoHeader.last_update,
                            detalle = "Fue Rechazado por Servicio al Cliente"
                        };

                        db.LogEstatusTienda_Alterno.Add(log);

                        db.SaveChanges();

                        return Json(1, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json("Ya no esta disponible para Express", JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult RepConvertidos()
        {

            return View();
        }

        public ActionResult RepConvertidosRefresh(DateTime prmFechaIni, DateTime prmFechaFin)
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
            List<LogEstatusTienda_Alterno> list = new List<LogEstatusTienda_Alterno>();
            List<ViewModelConvertidos> viewModel = new List<ViewModelConvertidos>();

            try
            {
                using (var db = new iRouteEntities())
                {
                    list = db.LogEstatusTienda_Alterno.Where(w => w.fecha >= fechaIni && w.fecha <= fechaFin && w.motivo == "Aceptado SAC").ToList();

                    foreach (var item in list)
                    {
                        ViewModelConvertidos reg = new ViewModelConvertidos();
                        ExternalDestination_Alterno external = new ExternalDestination_Alterno();
                        PedidoHeader_Alterno pedido = new PedidoHeader_Alterno();

                        pedido = db.PedidoHeader_Alterno.Where(w => w.no_pedido == item.no_pedido).FirstOrDefault();

                        external = db.ExternalDestination_Alterno.Where(w => w.no_pedido == item.no_pedido).FirstOrDefault();

                        reg.no_pedido = item.no_pedido;
                        reg.FechaConvertido = Convert.ToDateTime(item.fecha);
                        reg.Cliente = external.nombre + " " + external.apellido;
                        reg.CantProd = Convert.ToInt32(pedido.cantidad_articulos);
                        reg.Total = Math.Round(Convert.ToDecimal(pedido.total_pedido), 2);

                        viewModel.Add(reg);
                    }
                }
            }
            catch (Exception ex)
            {

            }

            ViewBag.FechaIni = "" + fechaIni.Year.ToString() + "-" + fechaIni.Month.ToString("D2") + "-" + fechaIni.Day.ToString("D2");
            ViewBag.FechaFin = "" + fechaFin.Year.ToString() + "-" + fechaFin.Month.ToString("D2") + "-" + fechaFin.Day.ToString("D2");
            return View(viewModel);
        }

        public ActionResult PedidosMarketplace()
        {
            return View();
        }
        public ActionResult ConversionAutomatica()
        {
            return View();
        }
    }
}
