using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using TorreControl.Models.DTO;
using TorreControl.Services;

namespace TorreControl.Controllers
{
    public class VentasController : Controller
    {
        private readonly VentasService _ventasService;

        public VentasController(VentasService ventasService)
        {
            _ventasService = ventasService;
        }

        // GET: Ventas
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> ObtenerDatosDeVentas(string dateFrom, string dateEnd)
        {
            try
            {
                if (string.IsNullOrEmpty(dateFrom) || string.IsNullOrEmpty(dateEnd))
                {
                    return Json(new { error = "No se recibieron los parámetros esperados." }, JsonRequestBehavior.AllowGet);
                }
                responseTotalForHeaderDTO totalVentaGNCWeb = await _ventasService.TotalForHeaderWeb(dateFrom, dateEnd);

                return Json(totalVentaGNCWeb, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error ObtenerDatosDeVentas: " + ex);
                return Json(new { error = "Error ObtenerDatosDeVentas" }, JsonRequestBehavior.AllowGet);
            }

        }

        public ActionResult VentasPorCanal()
        {
            return View();
        }
    }
}