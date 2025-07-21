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
    public class ConfigurationController : Controller
    {
        private readonly ConfigurationService _configurationService;
        public ConfigurationController(ConfigurationService configurationService)
        {
            _configurationService = configurationService;
        }

        // Vistas
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Carriers()
        {
            return View();
        }

        // Endpoints
        [HttpGet]
        public async Task<JsonResult> GetCarrierByStore()
        {
            try
            {
                List<LocationWithCarriersDTO> responseCarrierByStore = await _configurationService.GetDataCarrierByStore();

                return Json(responseCarrierByStore, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error ObtenerDatosDeVentas: " + ex);
                return Json(new { error = "Error al intentar consultar la lista de configuración; " + ex.ToString() }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpGet]
        public async Task<JsonResult> GetShippingStore()
        {
            try
            {
                List<ConfLocationDTO> responseShippingStore = await _configurationService.GetShippingStore();

                return Json(responseShippingStore, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error ObtenerDatosDeVentas: " + ex);
                return Json(new { error = "Error al intentar consultar la lista de tiendas por agregar; " + ex.ToString() }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public async Task<JsonResult> CreateShippingStore(List<ConfCarrierByStoreDTO> data)
        {
            try
            {
                var response = await _configurationService.CreateShippingStore(data);

                return Json(new { error = response.error, message = response.message }, JsonRequestBehavior.AllowGet); ;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error createShippingStore: " + ex);
                return Json(new { error = true, message = "Error en createShippingStore " + ex.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> ActiveOrDeactiveShippingStore(ConfCarrierByStoreDTO data)
        {
            try
            {
                var response = await _configurationService.ActiveOrDeactivateStoreShipping(data);

                return Json(new { error = response.error, message = response.message }, JsonRequestBehavior.AllowGet); ;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error createShippingStore: " + ex);
                return Json(new { error = true, message = "Error en createShippingStore " + ex.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> UpdateOrderShippingStore(List<ConfCarrierByStoreDTO> data)
        {
            try
            {
                var response = await _configurationService.UpdateStoreShippingPriorities(data);

                return Json(new { error = response.error, message = response.message }, JsonRequestBehavior.AllowGet); ;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error createShippingStore: " + ex);
                return Json(new { error = true, message = "Error en createShippingStore " + ex.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}