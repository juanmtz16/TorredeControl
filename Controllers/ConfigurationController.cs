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
                ConfListStoreWithCarriersAndListCarriers responseCarrierByStore = await _configurationService.GetDataCarrierByStore();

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
        public async Task<JsonResult> SaveChangesShippingStore()
        {
            try
            {
                // Leer el contenido raw del request para debugging
                string rawContent = "";
                using (var reader = new System.IO.StreamReader(Request.InputStream))
                {
                    Request.InputStream.Position = 0;
                    rawContent = reader.ReadToEnd();
                }
                System.Diagnostics.Debug.WriteLine($"Raw JSON received: {rawContent}");

                // Deserializar manualmente
                var data = Newtonsoft.Json.JsonConvert.DeserializeObject<SaveListConfCarrierByStoreDTO>(rawContent);

                System.Diagnostics.Debug.WriteLine($"Deserialized storeId: {data?.storeId}");
                System.Diagnostics.Debug.WriteLine($"Deserialized data count: {data?.data?.Count ?? 0}");

                if (data?.data != null)
                {
                    foreach (var item in data.data)
                    {
                        System.Diagnostics.Debug.WriteLine($"Item: storeId={item.storeId}, carrierId={item.carrierId}, priority={item.priority}");
                    }
                }

                if (data == null)
                {
                    return Json(new { error = true, message = "No se pudieron deserializar los datos" }, JsonRequestBehavior.AllowGet);
                }

                var response = await _configurationService.SaveChangesShippingStore(data);
                return Json(new { error = response.error, message = response.message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error completo: " + ex.ToString());
                return Json(new { error = true, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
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