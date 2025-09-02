using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using TorreControl.Services;

namespace TorreControl.Controllers
{
    public class TorreControlController : Controller
    {
        private readonly TorreControlService _torreControlService;

        public TorreControlController(TorreControlService torreControlService)
        {
            _torreControlService = torreControlService;
        }

        [HttpGet]
        public async Task<ActionResult> GetDataCanceladosPrePickup(DateTime FechaIni, DateTime FechaFin)
        {
            try
            {
                var dataOrdenesCanceladasPrePickup = await _torreControlService.GetDataOrdenesCanceladosPrePickup(FechaIni, FechaFin);
                var jsonSettings = new JsonSerializerSettings
                {
                    DateFormatHandling = DateFormatHandling.IsoDateFormat,
                    DateTimeZoneHandling = DateTimeZoneHandling.Local,
                    DateFormatString = "yyyy-MM-dd HH:mm:ss",
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    Formatting = Formatting.Indented,
                    NullValueHandling = NullValueHandling.Include
                };

                //return Json(new { error = false, message = "", data = dataOrdenesCanceladasPrePickup }, JsonRequestBehavior.AllowGet);
                var jsonResult = JsonConvert.SerializeObject(new { error = false, message = "", data = dataOrdenesCanceladasPrePickup }, jsonSettings);
                return Content(jsonResult, "application/json");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return Json(new { error = true, message = "Error al intentar consultar la lista de ordenes canceladas Pre-Pickup; " + ex.ToString() }, JsonRequestBehavior.AllowGet);
            }
        }

        // POST: TorreControl/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: TorreControl/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

    }
}
