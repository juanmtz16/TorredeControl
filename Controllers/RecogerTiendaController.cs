using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TorreControl.Controllers
{
    public class RecogerTiendaController : Controller
    {
        // GET: RecogerTienda
        public ActionResult Pendientes()
        {
            return View();
        }

        public ActionResult Tiempos()
        {
            return View();
        }

        public ActionResult Upselling()
        {
            return View();
        }
    }
}