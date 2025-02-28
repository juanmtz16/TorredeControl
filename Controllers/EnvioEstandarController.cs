using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;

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
            var dbdatalake = new EOMNotifyEntities();
            var info1 = (dbdatalake.EOMNotification_Header.Where(w => w.orden_number == no_pedido).Select(s => s.orden_number).ToList());
            Console.WriteLine("Contenido de info1: " + string.Join(", ", info1)); // Esto lo imprime en la consola del servidor
            if (info1 != null)
            {
                if (info1.Count() > 0)
                {
                    return Json(new { result = true, info1 }, JsonRequestBehavior.AllowGet); // Orden válida
                }
                else
                {
                    return Json(new { result = false, info1 }, JsonRequestBehavior.AllowGet); // Orden no válida
                }
            }
            else
            {
                return Json(new { result = false, info1 }, JsonRequestBehavior.AllowGet);
            }
            // using (var db = new GNCiPickEntities()) {
            //var info = db.getEOMSupplyHistory(no_pedido).ToList();
            // }
        }
    }
}
