using Newtonsoft.Json;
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
    public class InventarioController : Controller
    {
        private readonly InventarioService _inventarioService;

        public InventarioController(InventarioService inventarioService)
        {
            _inventarioService = inventarioService;
        }
        // GET: Inventario
        public ActionResult ReporteSinInventario()
        {
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> ObtenerDatosFiltroReporte()
        {
            try
            {
                var listData = await _inventarioService.GetDataFilter();

                return Json(listData, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error ObtenerDatosDFiltroReporte: " + ex);
                return Json(new { error = "Error ObtenerDatosDFiltroReporte" }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public async Task<ActionResult> ObtenerDatosDeReporteTiendasSinInventario(ReporteTiendasSinInventarioRequest request)
        {
            try
            {
                // Log de parámetros recibidos para debugging
                System.Diagnostics.Debug.WriteLine($"DateFrom: {request.DateFrom}");
                System.Diagnostics.Debug.WriteLine($"DateTo: {request.DateTo}");
                System.Diagnostics.Debug.WriteLine($"StoreFilter - SelectAll: {request.StoreFilter?.SelectAll}, Inverted: {request.StoreFilter?.Inverted}, Count: {request.StoreFilter?.Ids?.Count ?? 0}");
                System.Diagnostics.Debug.WriteLine($"ProductFilter - SelectAll: {request.ProductFilter?.SelectAll}, Inverted: {request.ProductFilter?.Inverted}, Count: {request.ProductFilter?.Ids?.Count ?? 0}");
                System.Diagnostics.Debug.WriteLine($"NoOrden: {request.NoOrden}");

                // Convertir fechas
                DateTime fechaInicio = DateTime.ParseExact(request.DateFrom, "yyyy-MM-dd", null);
                DateTime fechaFin = DateTime.ParseExact(request.DateTo, "yyyy-MM-dd", null);

                // Asegurar que los filtros no sean null
                var storeFilter = request.StoreFilter ?? new FilterSelection();
                var productFilter = request.ProductFilter ?? new FilterSelection();

                // Llamar al servicio con los nuevos parámetros
                var listData = await _inventarioService.GetDataStoresWithInsufficientProducts(
                    fechaInicio,
                    fechaFin,
                    storeFilter,
                    productFilter,
                    request.NoOrden
                );

                var jsonSettings = new JsonSerializerSettings
                {
                    DateFormatHandling = DateFormatHandling.IsoDateFormat,
                    DateTimeZoneHandling = DateTimeZoneHandling.Local,
                    DateFormatString = "yyyy-MM-dd HH:mm:ss",
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    Formatting = Formatting.Indented,
                    NullValueHandling = NullValueHandling.Include
                };

                var jsonResult = JsonConvert.SerializeObject(listData, jsonSettings);
                return Content(jsonResult, "application/json");
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Error de formato en fechas: " + ex.Message);
                var errorResponse = JsonConvert.SerializeObject(new { error = "Error en el formato de las fechas" });
                return Content(errorResponse, "application/json");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error ObtenerDatosDeReporteTiendasSinInventario: " + ex);
                var errorResponse = JsonConvert.SerializeObject(new { error = "Error ObtenerDatosDeReporteTiendasSinInventario" });
                return Content(errorResponse, "application/json");
            }
        }
    }
}