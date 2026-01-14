using Antlr.Runtime.Tree;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Office2013.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml;
using DocumentFormat.OpenXml.Wordprocessing;
using Irony.Parsing;
using Microsoft.Ajax.Utilities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Renci.SshNet;
using Renci.SshNet.Common;
using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Services.Protocols;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using TorreControl.Models;
using TorreControl.OrderServiceWS;
using TorreControl.Services;
using OrderServ = TorreControl.Services;

namespace TorreControl.Controllers
{
    public class HomeController : Controller
    {
        //Variables Globales de fechas        
        private static DateTime vgFechaFin = DateTime.Today.AddDays(1);
        private static DateTime vgFechaIni = vgFechaFin.AddDays(-1);
        private static DateTime vgFechaFin2 = DateTime.Today;
        private static DateTime vgFechaIni2 = DateTime.Today;
        private readonly UtfOrdersService _utfService = new UtfOrdersService();

        [HttpGet]
        [OutputCache(NoStore = true, Duration = 0)]
        public ActionResult LogIn()
        {
            // Si el usuario ya inició sesión, redirige según su rol
            if (HttpContext.Session["Usuario_ID"] != null)
            {
                int rol = Convert.ToInt32(HttpContext.Session["Usuario_ID"]);

                switch (rol)
                {
                    case 1: // SysAdmin
                    case 2: // TorreControl
                    case 3: // ServicioCliente
                    case 4: // OperacionTiendas
                    case 5: // OperacionDigital
                        return RedirectToAction("FlujoOTD", "Home");

                    case 6: // GestionInventarios
                    case 8: // PlaneacionDeLaDemanda
                    case 10: // Finanzas
                        return RedirectToAction("Dashboard", "EnvioEstandar");

                    case 7: // Marketplaces
                        return RedirectToAction("RepInfoArt", "Home");

                    case 9: // CEDIS
                        return RedirectToAction("FlujoOTD", "Home");

                    default:
                        return RedirectToAction("LogIn", "Home");
                }
            }



            return View();
        }

        //POST: Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult LogIn(Usuarios model, string returnUrl)
        {
            var db = new iRouteEntities();

            string vlUsername = model.Username;
            string vlPassword = model.Password;

            Log.Information("LogIn Usuario {0}", vlUsername);
            Usuarios login = db.Usuarios.FirstOrDefault(w => w.Username == vlUsername);

            if (login != null)
            {
                if (ActiveDirectoryValidation(vlUsername, vlPassword))
                //if (login != null)
                {
                    int rol = db.Perfil_Usuarios
                                .Where(w => w.Perfil_ID == login.Perfil_ID)
                                .Select(s => s.Perfil_ID)
                                .FirstOrDefault();

                    // Guardar en sesión
                    HttpContext.Session["Usuario_ID"] = rol;
                    HttpContext.Session["Usuario"] = vlUsername;

                    // Redirección según rol
                    switch (rol)
                    {
                        case 1: // SysAdmin
                        case 2: // TorreControl
                        case 3: // ServicioCliente
                        case 4: // OperacionTiendas
                        case 5: // OperacionDigital
                            return RedirectToAction("FlujoOTD", "Home");

                        case 6: // GestionInventarios
                            return RedirectToAction("Dashboard", "EnvioEstandar");

                        case 7: // Marketplaces
                            return RedirectToAction("RepInfoArt", "Home");

                        case 8: // PlaneacionDeLaDemanda
                            return RedirectToAction("Dashboard", "EnvioEstandar");

                        case 9: // CEDIS
                            return RedirectToAction("FlujoOTD", "Home");

                        case 10: // Finanzas
                            return RedirectToAction("Dashboard", "EnvioEstandar");

                        default:
                            return RedirectToAction("LogIn", "Home");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Error en Credenciales");
                }
            }
            else
            {
                ModelState.AddModelError("", "No se encontró el usuario");
            }

            return View();
        }


        protected bool ActiveDirectoryValidation(string username, string password)
        {
            string appSetting1 = ConfigurationManager.AppSettings["Domain"];
            string appSetting2 = ConfigurationManager.AppSettings["LDAP"];
            string str = username;
            string username1 = appSetting1 + "\\" + str;
            DirectoryEntry searchRoot = new DirectoryEntry(appSetting2, username1, password);
            try
            {
                SearchResult one = new DirectorySearcher(searchRoot)
                {
                    Filter = string.Format("(&(objectCategory=person)(objectClass=user)(samaccountname={0}*))", (object)username)
                }.FindOne();
                if (one == null)
                    return false;
                this.Session["user"] = (object)one.Properties["samaccountname"][0].ToString();
                this.Session["userName"] = (object)one.Properties["displayname"][0].ToString();
                return true;
            }
            catch (Exception)
            {

                //ex.ToString();
                return false;
            }
        }
        // Cerrar Sesion
        public ActionResult LogOut()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("LogIn", "Home");
        }
        public ActionResult IndexPedidos()
        {
            if (HttpContext.Session["Usuario_ID"] == null)
                return LogOut();

            DateTime fechaFin = DateTime.Today.AddDays(1);
            DateTime fechaIni = fechaFin.AddDays(-1);
            ViewBag.FechaActual = DateTime.Now.Date;
            ViewBag.Usuario_ID = HttpContext.Session["Usuario_ID"];
            int preparacion = 0;
            int transito = 0;
            int entregados = 0;
            int cancelados = 0;
            int porAceptar = 0;
            int preAsignados = 0;
            int retrasoRecoleccion = 0;
            int retrasoEntrega = 0;
            int shipping = 0;
            int canceladasprepickup = 0;
            int canceladaspostpickup = 0;
            List<PedidoHeader> pedidoscancelados = new List<PedidoHeader>();
            List<RappiIncidencias> incidencias = new List<RappiIncidencias>();
            vgFechaFin = DateTime.Today.AddDays(1);
            vgFechaIni = vgFechaFin.AddDays(-1);

            try
            {
                using (var db = new iRouteEntities())
                {
                    preAsignados = db.PedidoHeader.Where(w => w.status_id == 1 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    porAceptar = db.PedidoHeader.Where(w => w.status_id == 2 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    preparacion = db.PedidoHeader.Where(w => w.status_id == 4 && (w.last_update >= fechaIni && w.last_update <= fechaFin) || w.status_id == 6 && w.last_update >= fechaIni && w.last_update <= fechaFin).Count();
                    transito = db.PedidoHeader.Where(w => w.status_id == 13 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    entregados = db.PedidoHeader.Where(w => w.status_id == 14 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    cancelados = db.PedidoHeader.Where(w => w.status_id == 9 && (w.last_update >= fechaIni && w.last_update <= fechaFin) || w.status_id == 10 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    List<SP_ReporteEnTiempo_Result> result = db.SP_ReporteEnTiempo(fechaIni, fechaFin).ToList();
                    //retrasoRecoleccion = Convert.ToInt32(result[0].PedidosFueraTiempo);
                    shipping = db.PedidoHeader.Where(w => w.status_id == 8 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    //retrasoRecoleccion = Convert.ToInt32(result.Where(w=>w.PedidosEnTiempo != "NA").Select(s=>s.PedidosFueraTiempo).FirstOrDefault().ToString());

                    pedidoscancelados = db.PedidoHeader.Where(w => w.status_id == 9 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).ToList();

                    incidencias = db.RappiIncidencias.Where(w => w.fecha_acept >= fechaIni && w.fecha_acept <= fechaFin).ToList();

                    foreach (var item in incidencias)
                    {
                        HistoricoEstatusRappi historico = new HistoricoEstatusRappi();

                        PedidoHeader pedido = db.PedidoHeader.Where(w => w.no_pedido == item.no_pedido).FirstOrDefault();

                        if (pedido.status_id == 4 || pedido.status_id == 6)
                        {
                            historico = db.HistoricoEstatusRappi.Where(w => w.no_pedido == item.no_pedido && w.estatus_rappi == "9").FirstOrDefault();

                            if (historico == null)
                            {
                                retrasoRecoleccion = retrasoRecoleccion + 1;
                                preparacion = preparacion - 1;
                            }
                        }
                    }

                    foreach (var pedido in pedidoscancelados)
                    {
                        HistoricoEstatusRappi registro = new HistoricoEstatusRappi();

                        registro = db.HistoricoEstatusRappi.Where(w => w.no_pedido == pedido.no_pedido && w.estatus_rappi == "9").FirstOrDefault();

                        if (registro == null)
                            canceladasprepickup = canceladasprepickup + 1;
                        else
                            canceladaspostpickup = canceladaspostpickup + 1;
                    }

                }

                ViewBag.FechaHoy = "" + DateTime.Now.Year.ToString() + "-" + DateTime.Now.Month.ToString("D2") + "-" + DateTime.Now.Day.ToString("D2");

                ViewBag.preAsignados = preAsignados;
                ViewBag.PorAceptar = porAceptar;
                ViewBag.Preparacion = preparacion;
                ViewBag.Transito = transito;
                ViewBag.Entregados = entregados;
                ViewBag.Cancelados = cancelados;
                ViewBag.retrasoRecoleccion = retrasoRecoleccion;
                ViewBag.retrasoEntrega = retrasoEntrega;
                ViewBag.Shipping = shipping;

                ViewBag.canceladasprepickup = canceladasprepickup;
                ViewBag.canceladaspostpickup = canceladaspostpickup;

                ViewBag.Total = preAsignados + porAceptar + shipping + preparacion + transito + entregados + retrasoRecoleccion + retrasoEntrega + canceladaspostpickup + canceladasprepickup;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            ViewBag.Tiempo = 0;

            return View();
        }

        public ActionResult IndexPedidosRefresh(DateTime prmFechaIni, DateTime prmFechaFin)
        {
            //DateTime fechaFin = prmFechaIni.AddDays(1);
            DateTime vlFechaIni = prmFechaIni.Date;
            DateTime vlFechaFin = prmFechaFin.Date.AddDays(1);
            ViewBag.FechaActual = DateTime.Now.Date;
            int preparacion = 0;
            int transito = 0;
            int entregados = 0;
            int cancelados = 0;
            int porAceptar = 0;
            int preAsignados = 0;
            int retrasoRecoleccion = 0;
            int retrasoEntrega = 0;
            int shipping = 0;
            int canceladasprepickup = 0;
            int canceladaspostpickup = 0;
            List<PedidoHeader> pedidoscancelados = new List<PedidoHeader>();
            vgFechaIni = vlFechaIni;
            vgFechaFin = vlFechaFin;

            try
            {
                using (var db = new iRouteEntities())
                {
                    preAsignados = db.PedidoHeader.Where(w => w.status_id == 1 && (w.last_update >= vlFechaIni && w.last_update <= vlFechaFin)).Count();
                    porAceptar = db.PedidoHeader.Where(w => w.status_id == 2 && (w.last_update >= vlFechaIni && w.last_update <= vlFechaFin)).Count();
                    preparacion = db.PedidoHeader.Where(w => w.status_id == 4 && (w.last_update >= vlFechaIni && w.last_update <= vlFechaFin) || w.status_id == 6 && w.last_update >= vlFechaIni && w.last_update <= vlFechaFin).Count();
                    transito = db.PedidoHeader.Where(w => w.status_id == 13 && (w.last_update >= vlFechaIni && w.last_update <= vlFechaFin)).Count();
                    entregados = db.PedidoHeader.Where(w => w.status_id == 14 && (w.last_update >= vlFechaIni && w.last_update <= vlFechaFin)).Count();
                    cancelados = db.PedidoHeader.Where(w => w.status_id == 9 && (w.last_update >= vlFechaIni && w.last_update <= vlFechaFin) || w.status_id == 10 && (w.last_update >= vlFechaIni && w.last_update <= vlFechaFin)).Count();
                    List<SP_ReporteEnTiempo_Result> result = db.SP_ReporteEnTiempo(vlFechaIni, vlFechaFin).ToList();
                    retrasoRecoleccion = Convert.ToInt32(result[0].PedidosFueraTiempo);
                    shipping = db.PedidoHeader.Where(w => w.status_id == 8 && (w.last_update >= vlFechaIni && w.last_update <= vlFechaFin)).Count();
                    //retrasoRecoleccion = Convert.ToInt32(result.Where(w=>w.PedidosEnTiempo != "NA").Select(s=>s.PedidosFueraTiempo).FirstOrDefault().ToString());

                    pedidoscancelados = db.PedidoHeader.Where(w => w.status_id == 9 && (w.last_update >= vlFechaIni && w.last_update <= vlFechaFin)).ToList();

                    foreach (var pedido in pedidoscancelados)
                    {
                        HistoricoEstatusRappi registro = new HistoricoEstatusRappi();

                        registro = db.HistoricoEstatusRappi.Where(w => w.no_pedido == pedido.no_pedido && w.estatus_rappi == "9").FirstOrDefault();

                        if (registro == null)
                            canceladasprepickup = canceladasprepickup + 1;
                        else
                            canceladaspostpickup = canceladaspostpickup + 1;
                    }
                }

                ViewBag.FechaIni = prmFechaIni.Date.ToShortDateString();
                ViewBag.FechaFin = prmFechaFin.Date.ToShortDateString();

                ViewBag.preAsignados = preAsignados;
                ViewBag.PorAceptar = porAceptar;
                ViewBag.Preparacion = preparacion;
                ViewBag.Transito = transito;
                ViewBag.Entregados = entregados;
                ViewBag.Cancelados = cancelados;
                ViewBag.retrasoRecoleccion = retrasoRecoleccion;
                ViewBag.retrasoEntrega = retrasoEntrega;
                ViewBag.Shipping = shipping;

                ViewBag.canceladasprepickup = canceladasprepickup;
                ViewBag.canceladaspostpickup = canceladaspostpickup;

                ViewBag.Total = preAsignados + porAceptar + shipping + preparacion + transito + entregados + retrasoRecoleccion + retrasoEntrega + canceladaspostpickup + canceladasprepickup;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            ViewBag.Tiempo = 0;
            return View();
        }

        public ActionResult IndexCuadricular(DateTime prmFechaIni, DateTime prmFechaFin)
        {
            DateTime vlFechaIni = prmFechaIni.Date;
            DateTime vlFechaFin = prmFechaFin.Date.AddDays(1);
            List<PedidoHeader> pedidoscancelados = new List<PedidoHeader>();
            List<ViewModelIndexCuadricular> model = new List<ViewModelIndexCuadricular>();

            try
            {
                using (var db = new iRouteEntities())
                {

                    for (DateTime fecha = vlFechaIni; fecha < vlFechaFin; fecha = fecha.AddDays(1))
                    {
                        ViewModelIndexCuadricular reg = new ViewModelIndexCuadricular();
                        DateTime vlfechacicloFin = fecha.Date.AddDays(1);

                        reg.Fecha = fecha.ToString("dd-MMM");

                        reg.PorAsignar = db.PedidoHeader.Where(w => w.status_id == 1 && (w.create_date >= fecha && w.create_date <= vlfechacicloFin)).Count();
                        reg.ReasignadosOmni = db.PedidoHeader.Where(w => w.status_id == 8 && (w.create_date >= fecha && w.create_date <= vlfechacicloFin)).Count();
                        reg.PorAceptar = db.PedidoHeader.Where(w => w.status_id == 2 && (w.create_date >= fecha && w.create_date <= vlfechacicloFin)).Count();
                        reg.Preparacion = db.PedidoHeader.Where(w => w.status_id == 4 && (w.create_date >= fecha && w.create_date <= vlfechacicloFin) || w.status_id == 6 && w.last_update >= fecha && w.last_update <= vlfechacicloFin).Count();
                        reg.RetrasoRecoleccion = Convert.ToInt32(db.SP_ReporteEnTiempo(fecha, vlfechacicloFin).Select(s => s.PedidosFueraTiempo).FirstOrDefault());
                        reg.CanceladasPrePickup = 0;
                        reg.CanceladasPostPickup = 0;
                        reg.Transito = db.PedidoHeader.Where(w => w.status_id == 13 && (w.create_date >= fecha && w.create_date <= vlfechacicloFin)).Count();
                        reg.RetrasoEntrega = 0;
                        reg.Entregados = db.PedidoHeader.Where(w => w.status_id == 14 && (w.create_date >= fecha && w.create_date <= vlfechacicloFin)).Count();

                        pedidoscancelados = db.PedidoHeader.Where(w => w.status_id == 9 && (w.create_date >= fecha && w.create_date <= vlfechacicloFin)).ToList();

                        foreach (var pedido in pedidoscancelados)
                        {
                            HistoricoEstatusRappi registro = new HistoricoEstatusRappi();

                            registro = db.HistoricoEstatusRappi.Where(w => w.no_pedido == pedido.no_pedido && w.estatus_rappi == "9").FirstOrDefault();

                            if (registro == null)
                                reg.CanceladasPrePickup = reg.CanceladasPrePickup + 1;
                            else
                                reg.CanceladasPostPickup = reg.CanceladasPostPickup + 1;
                        }
                        model.Add(reg);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return View(model);
        }

        public ActionResult IndexPorcentajes(DateTime prmFechaIni, DateTime prmFechaFin)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
                return LogOut();

            DateTime fechaIni = prmFechaIni.Date;
            DateTime fechaFin = prmFechaFin.Date.AddDays(1);
            ViewBag.FechaActual = DateTime.Now.Date;
            ViewBag.Usuario_ID = HttpContext.Session["Usuario_ID"];
            int preparacion = 0;
            int transito = 0;
            int entregados = 0;
            int cancelados = 0;
            int porAceptar = 0;
            int preAsignados = 0;
            int retrasoRecoleccion = 0;
            int retrasoEntrega = 0;
            int shipping = 0;
            int canceladasprepickup = 0;
            int canceladaspostpickup = 0;
            List<PedidoHeader> pedidoscancelados = new List<PedidoHeader>();
            List<RappiIncidencias> incidencias = new List<RappiIncidencias>();

            try
            {
                using (var db = new iRouteEntities())
                {
                    preAsignados = db.PedidoHeader.Where(w => w.status_id == 1 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    porAceptar = db.PedidoHeader.Where(w => w.status_id == 2 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    preparacion = db.PedidoHeader.Where(w => w.status_id == 4 && (w.last_update >= fechaIni && w.last_update <= fechaFin) || w.status_id == 6 && w.last_update >= fechaIni && w.last_update <= fechaFin).Count();
                    transito = db.PedidoHeader.Where(w => w.status_id == 13 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    entregados = db.PedidoHeader.Where(w => w.status_id == 14 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    cancelados = db.PedidoHeader.Where(w => w.status_id == 9 && (w.last_update >= fechaIni && w.last_update <= fechaFin) || w.status_id == 10 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    List<SP_ReporteEnTiempo_Result> result = db.SP_ReporteEnTiempo(fechaIni, fechaFin).ToList();
                    //retrasoRecoleccion = Convert.ToInt32(result[0].PedidosFueraTiempo);
                    shipping = db.PedidoHeader.Where(w => w.status_id == 8 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    //retrasoRecoleccion = Convert.ToInt32(result.Where(w=>w.PedidosEnTiempo != "NA").Select(s=>s.PedidosFueraTiempo).FirstOrDefault().ToString());

                    pedidoscancelados = db.PedidoHeader.Where(w => w.status_id == 9 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).ToList();

                    incidencias = db.RappiIncidencias.Where(w => w.fecha_acept >= fechaIni && w.fecha_acept <= fechaFin).ToList();



                    foreach (var pedido in pedidoscancelados)
                    {
                        HistoricoEstatusRappi registro = new HistoricoEstatusRappi();

                        registro = db.HistoricoEstatusRappi.Where(w => w.no_pedido == pedido.no_pedido && w.estatus_rappi == "9").FirstOrDefault();

                        if (registro == null)
                            canceladasprepickup = canceladasprepickup + 1;
                        else
                            canceladaspostpickup = canceladaspostpickup + 1;
                    }

                }

                ViewBag.FechaHoy = "" + DateTime.Now.Year.ToString() + "-" + DateTime.Now.Month.ToString("D2") + "-" + DateTime.Now.Day.ToString("D2");


                ViewBag.Total = preAsignados + porAceptar + shipping + preparacion + transito + entregados + retrasoRecoleccion + retrasoEntrega + canceladaspostpickup + canceladasprepickup;


                ViewBag.preAsignados = Math.Round((float)(preAsignados / (float)(ViewBag.Total)) * 100, 2);
                ViewBag.PorAceptar = Math.Round((float)(porAceptar / (float)(ViewBag.Total)) * 100, 2);
                ViewBag.Preparacion = Math.Round((float)(preparacion / (float)(ViewBag.Total)) * 100, 2);
                ViewBag.Transito = Math.Round((float)(transito / (float)(ViewBag.Total)) * 100, 2);
                var vlEntregados = Math.Round((float)(entregados / (float)(ViewBag.Total)) * 100, 2);
                ViewBag.Entregados = Math.Round((float)(entregados / (float)ViewBag.Total) * 100, 2);
                ViewBag.Cancelados = Math.Round((float)(cancelados / ViewBag.Total) * 100, 2);
                ViewBag.retrasoRecoleccion = Math.Round((float)(retrasoRecoleccion / (float)(ViewBag.Total)) * 100, 2);
                ViewBag.retrasoEntrega = Math.Round((float)(retrasoEntrega / (float)(ViewBag.Total)) * 100, 2);
                ViewBag.Shipping = Math.Round((float)(shipping / (float)ViewBag.Total) * 100, 2);
                ViewBag.canceladasprepickup = Math.Round((float)(canceladasprepickup / (float)ViewBag.Total) * 100, 2);
                ViewBag.canceladaspostpickup = Math.Round((float)(canceladaspostpickup / (float)ViewBag.Total) * 100, 2);

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return View();
        }

        public ActionResult Index(int? op, DateTime prmFechaIni, DateTime prmFechaFin)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
                return LogOut();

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

                        ViewBag.Status_ID = reg.status_id;

                        headers.Add(header);
                    }
                    else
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
                        header.FechaRecolectada = db.HistoricoEstatusRappi.Where(w => w.no_pedido == header.Orden && w.estatus_rappi == "9").Select(s => s.create_date).FirstOrDefault();
                        DateTime vltiempo = new DateTime();
                        vltiempo = Convert.ToDateTime(db.HistoricoEstatusRappi.Where(w => w.no_pedido == header.Orden && (w.estatus_rappi == "14" || w.estatus_rappi == "17")).Select(s => s.create_date).FirstOrDefault());
                        //TimeSpan spam = Convert.ToDateTime(header.FechaEntrega).Subtract(vltiempo);
                        //header.Tiempo = Convert.ToInt32(spam.TotalMinutes);                        
                        header.FechaEntrega = vltiempo;
                        header.Distancia = Math.Round(decimal.Parse(reg.distancia, CultureInfo.InvariantCulture), 2);

                        ViewBag.Status_ID = reg.status_id;

                        headers.Add(header);
                    }
                }
            }

            ViewBag.FechaIni = "" + prmFechaIni.Year.ToString() + "-" + prmFechaIni.Month.ToString("D2") + "-" + prmFechaIni.Day.ToString("D2");
            ViewBag.FechaFin = "" + prmFechaFin.Year.ToString() + "-" + prmFechaFin.Month.ToString("D2") + "-" + prmFechaFin.Day.ToString("D2");

            return View(headers);
        }

        public JsonResult CancelarTorreControl(string no_pedido)
        {
            try
            {
                using (var db = new iRouteEntities())
                {
                    var order = db.PedidoHeader.Where(x => x.no_pedido == no_pedido).FirstOrDefault();

                    order.status_id = 10;
                    order.last_update = DateTime.Now;

                    db.SaveChanges();
                }
                return Json(1, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult CancelacionTotalTorreControl(string no_pedido)
        {
            try
            {
                using (var db = new iRouteEntities())
                {
                    var order = db.PedidoHeader.Where(x => x.no_pedido == no_pedido).FirstOrDefault();

                    order.status_id = 12;
                    order.last_update = DateTime.Now;

                    db.SaveChanges();
                }
                return Json(1, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult CancelarRappi(string no_pedido)
        {
            bool result = false;
            try
            {
                BOrders bo = new BOrders();

                result = bo.CancelarOrdenRappi(no_pedido);

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Recuperar(string no_pedido)
        {
            try
            {
                Log.Information("Recuperar  {0} | Inicio de recuperacion del pedido, proceso: {1}", no_pedido, System.Diagnostics.Process.GetCurrentProcess().Id);

                BOrders bo = new BOrders();
                var db = new iRouteEntities();
                Serializer S = new Serializer();
                GetXMLFile filex = new GetXMLFile();

                PedidoHeader header = db.PedidoHeader.Where(w => w.no_pedido == no_pedido).FirstOrDefault();
                Models.Orders oredn = S.SerializeXMLtoObject(header.file_xml);
                var nuevo_no_pedido = "9" + no_pedido.Substring(1);
                header.no_pedido_nuevo = "9" + no_pedido.Substring(1);
                header.last_update = DateTime.Now;
                header.status_id = 7;
                oredn.order.OrderExternalOrderID = header.no_pedido_nuevo;
                string shippingxml = filex.GenerateXML(oredn);


                DateTime t = DateTime.Now;
                int saved = bo.GuardarXML_OUT_Shipping(nuevo_no_pedido, shippingxml, String.Format("{0}_{1}{2}{3}{4}{5}{6}_OUT.xml", header.no_pedido_nuevo, t.Year, t.Month, t.Day, t.Hour, t.Minute, t.Second));
                if (saved != 1)
                {
                    Log.Information("Recuperar {0} | fallo en validacion, no se recupera la orden", no_pedido);
                    return Json("No se recuperó la orden, inténtelo más tarde.", JsonRequestBehavior.AllowGet);
                }
                db.SaveChanges();
                return Json("Se recuperó la orden correctamente.", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Information("Recuperar  {0} | excepcion: {1}", no_pedido, String.Concat(ex.Message, " ", ex.InnerException));
                Console.WriteLine("Error al intentar recuperar la orden, Error: " + ex.Message);
                return Json("No se recuperó la orden, inténtelo más tarde.", JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Transito(int? op)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
                return LogOut();

            if (op != null)
                ViewBag.op = op;
            else
                ViewBag.op = 0;
            DateTime fechaFin = DateTime.Today.AddDays(1);
            DateTime fechaIni = fechaFin.AddDays(-1);
            List<ViewModelEnTransito> enTransito = new List<ViewModelEnTransito>();
            List<PedidoHeader> pedidos = new List<PedidoHeader>();
            List<ViewModelOrdenesDistancia> viewmodel = new List<ViewModelOrdenesDistancia>();

            using (var db = new iRouteEntities())
            {
                pedidos = db.PedidoHeader.Where(w => w.status_id == 13 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).ToList();

                foreach (var item in pedidos)
                {
                    ViewModelOrdenesDistancia reg = new ViewModelOrdenesDistancia();
                    ExternalDestination external = new ExternalDestination();
                    external = db.ExternalDestination.Where(w => w.no_pedido == item.no_pedido).FirstOrDefault();
                    reg.Orden = item.no_pedido;
                    reg.Tienda_ID = item.id_tienda_origen;
                    reg.TiendaAsignada = db.Tienda.Where(w => w.store_code == item.id_tienda_origen).Select(s => s.description).FirstOrDefault();
                    reg.Piezas = item.cantidad_articulos;
                    DateTime vlFechaComprada = (DateTime)external.fecha_creacion;
                    reg.FechaComprada = vlFechaComprada;
                    reg.FechaAceptado = item.acepted_date;
                    reg.FechaRecolectada = item.last_update;
                    DateTime vlAceptado = (DateTime)reg.FechaAceptado;
                    DateTime vlRecolecata = (DateTime)reg.FechaRecolectada;
                    TimeSpan spam = vlRecolecata.Subtract(vlAceptado);
                    reg.Tiempo = Convert.ToInt32(spam.TotalMinutes);
                    reg.Distancia = Math.Round(decimal.Parse(item.distancia, CultureInfo.InvariantCulture), 2);
                    //TimeSpan spam = (DateTime)item.last_update.Subtract(DateTime.Now);
                    //reg.TiempoEnTransito = Convert.ToInt32(spam.TotalMinutes) * -1;
                    //reg.tracking_url = item.tracking_url;

                    viewmodel.Add(reg);
                }
            }

            return View(viewmodel);
        }

        public ActionResult TransitoRefresh(DateTime FechaIni, DateTime FechaFin)
        {
            List<ViewModelEnTransito> enTransito = new List<ViewModelEnTransito>();
            List<PedidoHeader> pedidos = new List<PedidoHeader>();

            using (var db = new iRouteEntities())
            {
                pedidos = db.PedidoHeader.Where(w => w.status_id == 13 && (w.last_update >= FechaIni.Date && w.last_update <= FechaFin)).ToList();

                foreach (var item in pedidos)
                {
                    ViewModelEnTransito reg = new ViewModelEnTransito();

                    reg.no_pedido = item.no_pedido;
                    reg.id_tienda_origen = item.id_tienda_origen;
                    reg.tienda = db.Tienda.Where(w => w.store_code == item.id_tienda_origen).Select(s => s.description).FirstOrDefault();
                    reg.cantidad_articulos = item.cantidad_articulos;
                    reg.last_update = (DateTime)item.last_update;
                    TimeSpan spam = reg.last_update.Subtract(DateTime.Now);
                    reg.TiempoEnTransito = Convert.ToInt32(spam.TotalMinutes);
                    reg.tracking_url = item.tracking_url;

                    enTransito.Add(reg);
                }
            }

            return View(enTransito);
        }

        public ActionResult Detalle(string no_pedido, int? tienda)
        {
            ViewBag.no_pedido = no_pedido;

            List<PedidoDetail> detalles = new List<PedidoDetail>();
            List<ViewModelDetalle> modelDetalles = new List<ViewModelDetalle>();
            List<SeguimientoRappi> seguimientos = new List<SeguimientoRappi>();
            List<HistoricoEstatusRappi> estatusRappis = new List<HistoricoEstatusRappi>();
            PedidoHeader pedidoHeader = new PedidoHeader();

            using (var db = new iRouteEntities())
            {
                ViewBag.no_pedido = no_pedido;
                if (tienda != 0 && tienda != null)
                    ViewBag.tienda = tienda.ToString() + "-" + db.Tienda.Where(w => w.store_code == tienda).Select(s => s.description).FirstOrDefault().ToString();
                else
                    ViewBag.tienda = "";
                detalles = db.PedidoDetail.Where(w => w.no_pedido == no_pedido).ToList();
                pedidoHeader = db.PedidoHeader.Where(w => w.no_pedido == no_pedido).First();
                ViewBag.hanoff_code = pedidoHeader.handoff_code;
                ViewBag.Url = pedidoHeader.tracking_url;
                foreach (var item in detalles)
                {
                    ViewModelDetalle viewModel = new ViewModelDetalle()
                    {
                        sku = item.sku,
                        cantidad = item.cantidad,
                        Descripcion = db.Producto.Where(w => w.sku == item.sku).Select(s => s.description).FirstOrDefault(),
                        precio = (decimal?)Math.Round(Convert.ToDouble(item.precio), 2)
                    };

                    modelDetalles.Add(viewModel);
                }

                estatusRappis = db.HistoricoEstatusRappi.Where(w => w.no_pedido == no_pedido).ToList();

                foreach (var reg in estatusRappis)
                {
                    var estatusrappiId = Convert.ToInt32(reg.estatus_rappi);
                    SeguimientoRappi seguimiento = new SeguimientoRappi()
                    {
                        Fecha = reg.create_date,
                        EstatusRappi = db.EstatusPedidoRappi.Where(w => w.id == estatusrappiId).Select(s => s.status_rappi).FirstOrDefault().ToString(),
                    };
                    seguimientos.Add(seguimiento);
                }

                ViewBag.Seguimiento = seguimientos;
            }

            return View(modelDetalles);
        }

        public ActionResult DetalleCanceladosPost(string no_pedido, int? tienda)
        {
            ViewBag.no_pedido = no_pedido;

            List<PedidoDetail> detalles = new List<PedidoDetail>();
            List<ViewModelDetalle> modelDetalles = new List<ViewModelDetalle>();
            List<SeguimientoRappi> seguimientos = new List<SeguimientoRappi>();
            List<HistoricoEstatusRappi> estatusRappis = new List<HistoricoEstatusRappi>();
            PedidoHeader pedidoHeader = new PedidoHeader();

            using (var db = new iRouteEntities())
            {
                ViewBag.no_pedido = no_pedido;
                if (tienda != 0 && tienda != null)
                    ViewBag.tienda = tienda.ToString() + "-" + db.Tienda.Where(w => w.store_code == tienda).Select(s => s.description).FirstOrDefault().ToString();
                else
                    ViewBag.tienda = "";
                detalles = db.PedidoDetail.Where(w => w.no_pedido == no_pedido).ToList();
                pedidoHeader = db.PedidoHeader.Where(w => w.no_pedido == no_pedido).First();
                ViewBag.hanoff_code = pedidoHeader.handoff_code;
                ViewBag.Url = pedidoHeader.tracking_url;
                foreach (var item in detalles)
                {
                    ViewModelDetalle viewModel = new ViewModelDetalle()
                    {
                        sku = item.sku,
                        cantidad = item.cantidad,
                        Descripcion = db.Producto.Where(w => w.sku == item.sku).Select(s => s.description).FirstOrDefault(),
                        precio = (decimal?)Math.Round(Convert.ToDouble(item.precio), 2)
                    };

                    modelDetalles.Add(viewModel);
                }

                estatusRappis = db.HistoricoEstatusRappi.Where(w => w.no_pedido == no_pedido).ToList();

                foreach (var reg in estatusRappis)
                {
                    var estatusrappiId = Convert.ToInt32(reg.estatus_rappi);
                    SeguimientoRappi seguimiento = new SeguimientoRappi()
                    {
                        Fecha = reg.create_date,
                        EstatusRappi = db.EstatusPedidoRappi.Where(w => w.id == estatusrappiId).Select(s => s.status_rappi).FirstOrDefault().ToString(),
                    };
                    seguimientos.Add(seguimiento);
                }

                ViewBag.Seguimiento = seguimientos;
            }

            return View(modelDetalles);
        }

        public ActionResult DetalleCancelacion(string no_pedido)
        {
            ViewBag.no_pedido = no_pedido;

            List<PedidoDetail> detalles = new List<PedidoDetail>();
            List<ViewModelDetalle> modelDetalles = new List<ViewModelDetalle>();
            List<SeguimientoRappi> seguimientos = new List<SeguimientoRappi>();
            List<HistoricoEstatusRappi> estatusRappis = new List<HistoricoEstatusRappi>();
            PedidoHeader pedidoHeader = new PedidoHeader();

            using (var db = new iRouteEntities())
            {
                ViewBag.no_pedido = no_pedido;
                ViewBag.tienda = "";
                detalles = db.PedidoDetail.Where(w => w.no_pedido == no_pedido).ToList();
                pedidoHeader = db.PedidoHeader.Where(w => w.no_pedido == no_pedido).First();
                ViewBag.hanoff_code = pedidoHeader.handoff_code;
                ViewBag.Url = pedidoHeader.tracking_url;
                foreach (var item in detalles)
                {
                    ViewModelDetalle viewModel = new ViewModelDetalle()
                    {
                        sku = item.sku,
                        cantidad = item.cantidad,
                        Descripcion = db.Producto.Where(w => w.sku == item.sku).Select(s => s.description).FirstOrDefault(),
                        precio = (decimal?)Math.Round(Convert.ToDouble(item.precio), 2)
                    };

                    modelDetalles.Add(viewModel);
                }

                ViewBag.Log = db.LogCancelacion.Where(w => w.no_pedido == no_pedido).ToList();

                estatusRappis = db.HistoricoEstatusRappi.Where(w => w.no_pedido == no_pedido).ToList();

                foreach (var reg in estatusRappis)
                {
                    var estatusrappiId = Convert.ToInt32(reg.estatus_rappi);
                    SeguimientoRappi seguimiento = new SeguimientoRappi()
                    {
                        Fecha = reg.create_date,
                        EstatusRappi = db.EstatusPedidoRappi.Where(w => w.id == estatusrappiId).Select(s => s.status_rappi).FirstOrDefault().ToString(),
                    };
                    seguimientos.Add(seguimiento);
                }

                ViewBag.Seguimiento = seguimientos;
            }

            return View(modelDetalles);
        }

        public ActionResult DetalleTransito(string no_pedido, int? tienda)
        {

            List<PedidoDetail> detalles = new List<PedidoDetail>();
            List<ViewModelDetalle> modelDetalles = new List<ViewModelDetalle>();
            List<SeguimientoRappi> seguimientos = new List<SeguimientoRappi>();
            List<HistoricoEstatusRappi> estatusRappis = new List<HistoricoEstatusRappi>();
            PedidoHeader pedidoHeader = new PedidoHeader();

            using (var db = new iRouteEntities())
            {
                ViewBag.no_pedido = no_pedido;
                if (tienda != 0 || tienda != null)
                    ViewBag.tienda = tienda.ToString() + "-" + db.Tienda.Where(w => w.store_code == tienda).Select(s => s.description).FirstOrDefault().ToString();
                else
                    ViewBag.tienda = "";
                detalles = db.PedidoDetail.Where(w => w.no_pedido == no_pedido).ToList();
                pedidoHeader = db.PedidoHeader.Where(w => w.no_pedido == no_pedido).First();
                ViewBag.hanoff_code = pedidoHeader.handoff_code;
                ViewBag.Url = pedidoHeader.tracking_url;
                foreach (var item in detalles)
                {
                    ViewModelDetalle viewModel = new ViewModelDetalle()
                    {
                        sku = item.sku,
                        cantidad = item.cantidad,
                        Descripcion = db.Producto.Where(w => w.sku == item.sku).Select(s => s.description).FirstOrDefault(),
                        precio = (decimal?)Math.Round(Convert.ToDouble(item.precio), 2)
                    };

                    modelDetalles.Add(viewModel);
                }

                estatusRappis = db.HistoricoEstatusRappi.Where(w => w.no_pedido == no_pedido).ToList();

                foreach (var reg in estatusRappis)
                {
                    var estatusrappiId = Convert.ToInt32(reg.estatus_rappi);
                    SeguimientoRappi seguimiento = new SeguimientoRappi()
                    {
                        Fecha = reg.create_date,
                        EstatusRappi = db.EstatusPedidoRappi.Where(w => w.id == estatusrappiId).Select(s => s.status_rappi).FirstOrDefault().ToString(),
                    };
                    seguimientos.Add(seguimiento);
                }

                ViewBag.Seguimiento = seguimientos;
            }

            return View(modelDetalles);
        }

        public ActionResult DetalleEntregados(string no_pedido)
        {
            using (var db = new iRouteEntities())
            {
                ViewModelDetalleEntregados registro = new ViewModelDetalleEntregados();
                ExternalDestination header = new ExternalDestination();

                header = db.ExternalDestination.Where(w => w.no_pedido == no_pedido).FirstOrDefault();

                registro.cliente = header.nombre + header.apellido;
                registro.direccion = header.address1;
                registro.telefono = header.telefono;
                registro.email = header.email;
            }

            return View();
        }

        public ActionResult CambioIndicadores(DateTime FechaIndicadores)
        {
            DateTime fechaFin = FechaIndicadores;
            DateTime fechaIni = fechaFin.AddDays(-1);

            int preparacion = 0;
            int transito = 0;
            int entregados = 0;
            int cancelados = 0;
            int porAceptar = 0;
            int preAsignados = 0;
            int retrasoRecoleccion = 0;
            int retrasoEntrega = 0;
            int shipping = 0;

            try
            {
                using (var db = new iRouteEntities())
                {
                    preAsignados = db.PedidoHeader.Where(w => w.status_id == 1 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    porAceptar = db.PedidoHeader.Where(w => w.status_id == 2 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    preparacion = db.PedidoHeader.Where(w => w.status_id == 4 && (w.last_update >= fechaIni && w.last_update <= fechaFin) || w.status_id == 6 && w.last_update >= fechaIni && w.last_update <= fechaFin).Count();
                    transito = db.PedidoHeader.Where(w => w.status_id == 13 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    entregados = db.PedidoHeader.Where(w => w.status_id == 14 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    cancelados = db.PedidoHeader.Where(w => w.status_id == 9 && (w.last_update >= fechaIni && w.last_update <= fechaFin) || w.status_id == 10 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    List<SP_ReporteEnTiempo_Result> result = db.SP_ReporteEnTiempo(fechaIni, fechaFin).ToList();
                    retrasoRecoleccion = Convert.ToInt32(result[0].PedidosFueraTiempo);
                    shipping = db.PedidoHeader.Where(w => w.status_id == 8 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).Count();
                    //retrasoRecoleccion = Convert.ToInt32(result.Where(w=>w.PedidosEnTiempo != "NA").Select(s=>s.PedidosFueraTiempo).FirstOrDefault().ToString());
                }

                ViewBag.FechaHoy = DateTime.Now.Date;

                ViewBag.preAsignados = preAsignados;
                ViewBag.PorAceptar = porAceptar;
                ViewBag.Preparacion = preparacion;
                ViewBag.Transito = transito;
                ViewBag.Entregados = entregados;
                ViewBag.Cancelados = cancelados;
                ViewBag.retrasoRecoleccion = retrasoRecoleccion;
                ViewBag.retrasoEntrega = retrasoEntrega;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            ViewBag.Tiempo = 0;

            return View();
        }

        public ActionResult PedidosShipping(int? op)
        {
            DateTime fechaFin = DateTime.Today.AddDays(1);
            DateTime fechaIni = fechaFin.AddDays(-1);
            List<PedidoHeader> pedidos = new List<PedidoHeader>();
            if (op != null)
                ViewBag.op = op;
            else
                ViewBag.op = 0;

            using (var db = new iRouteEntities())
            {
                pedidos = db.PedidoHeader.Where(w => w.status_id == 8 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).ToList();
            }

            return View(pedidos);
        }

        public ActionResult PedidosShippingRefresh(DateTime FechaIni, DateTime FechaFin)
        {
            List<PedidoHeader> pedidos = new List<PedidoHeader>();

            using (var db = new iRouteEntities())
            {
                pedidos = db.PedidoHeader.Where(w => w.status_id == 8 && (w.last_update >= FechaIni && w.last_update <= FechaFin)).ToList();
            }

            return View(pedidos);
        }

        public ActionResult DetalleShipping(string no_pedido)
        {
            ViewBag.no_pedido = no_pedido;

            List<PedidoDetail> detalles = new List<PedidoDetail>();
            List<ViewModelDetalle> modelDetalles = new List<ViewModelDetalle>();
            PedidoHeader pedidoHeader = new PedidoHeader();
            LogEstatusTienda log = new LogEstatusTienda();
            List<LogEstatusInventario> inventario = new List<LogEstatusInventario>();
            List<ViewModelProductosReasignados> productosReasignados = new List<ViewModelProductosReasignados>();

            using (var db = new iRouteEntities())
            {
                detalles = db.PedidoDetail.Where(w => w.no_pedido == no_pedido).ToList();
                pedidoHeader = db.PedidoHeader.Where(w => w.no_pedido == no_pedido).First();
                ViewBag.Url = pedidoHeader.tracking_url;
                //ViewBag.Fecha = db.ExternalDestination.Where(w=>w.no_pedido)
                log = db.LogEstatusTienda.Where(w => w.no_pedido == no_pedido).ToList().LastOrDefault();
                inventario = db.LogEstatusInventario.Where(w => w.no_pedido == no_pedido).ToList();
                if (log != null)
                    ViewBag.Motivo = log.motivo;
                else
                {
                    ViewBag.Motivo = db.LogEventosRappi.Where(w => w.no_pedido == no_pedido).Select(s => s.service_response).FirstOrDefault().ToString();
                }

                ViewBag.Fecha = db.ExternalDestination.Where(w => w.no_pedido == no_pedido).Select(s => s.fecha_creacion).FirstOrDefault();

                if (db.LogEstatusTienda.Where(w => w.no_pedido == no_pedido).Select(s => s.motivo).FirstOrDefault() == "No hay inventario suficiente")
                {
                    foreach (var item in inventario)
                    {
                        if (item.inventario_teorico < item.ordenado)
                        {
                            ViewModelProductosReasignados prod = new ViewModelProductosReasignados();

                            prod.Tienda = item.store_no + " - " + db.Tienda.Where(w => w.store_code == item.store_no).Select(s => s.description).FirstOrDefault();
                            prod.CodigoProducto = item.sku;
                            prod.Descripcion = db.Producto.Where(w => w.sku == item.sku).Select(s => s.description).FirstOrDefault();
                            prod.cantidad = item.ordenado;
                            prod.InventarioTeorico = item.inventario_teorico;

                            productosReasignados.Add(prod);
                        }
                    }
                    ViewBag.inventario = productosReasignados;
                }
                else
                {
                    ViewBag.inventario = null;
                }



                foreach (var item in detalles)
                {
                    ViewModelDetalle viewModel = new ViewModelDetalle()
                    {
                        sku = item.sku,
                        cantidad = item.cantidad,
                        Descripcion = db.Producto.Where(w => w.sku == item.sku).Select(s => s.description).FirstOrDefault(),
                        precio = (decimal?)Math.Round(Convert.ToDouble(item.precio), 2),
                        inventario = db.LogEstatusInventario.Where(w => w.no_pedido == no_pedido && w.sku == item.sku).Select(s => s.inventario_teorico).FirstOrDefault()
                    };

                    modelDetalles.Add(viewModel);
                }
            }

            return View(modelDetalles);
        }

        public ActionResult Preparacion(int? op)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
                return LogOut();

            if (op != null)
                ViewBag.op = op;
            else
                ViewBag.op = 0;
            DateTime fechaFin = DateTime.Today.AddDays(1);
            DateTime fechaIni = fechaFin.AddDays(-1);
            List<PedidoHeader> pedidos = new List<PedidoHeader>();
            List<ViewModelOrdenesDistancia> viewmodel = new List<ViewModelOrdenesDistancia>();
            try
            {
                using (var db = new iRouteEntities())
                {

                    pedidos = db.PedidoHeader.Where(w => w.status_id == 4 && (w.last_update >= fechaIni && w.last_update <= fechaFin) || w.status_id == 6 && w.last_update >= fechaIni && w.last_update <= fechaFin).ToList();

                    foreach (var pedido in pedidos)
                    {
                        ExternalDestination external = new ExternalDestination();
                        ViewModelOrdenesDistancia model = new ViewModelOrdenesDistancia();
                        external = db.ExternalDestination.Where(w => w.no_pedido == pedido.no_pedido).FirstOrDefault();

                        model.Orden = pedido.no_pedido;
                        DateTime vlFechaComprada = (DateTime)external.fecha_creacion;
                        model.FechaComprada = vlFechaComprada;
                        model.Tienda_ID = pedido.id_tienda_origen;
                        model.TiendaAsignada = db.Tienda.Where(w => w.store_code == pedido.id_tienda_origen).Select(s => s.description).FirstOrDefault(); ;
                        model.FechaAceptado = pedido.acepted_date;
                        model.Distancia = Math.Round(decimal.Parse(pedido.distancia, CultureInfo.InvariantCulture), 2);
                        TimeSpan spam = DateTime.Now.Subtract(Convert.ToDateTime(model.FechaAceptado));
                        model.TiempoEspera = Convert.ToInt32(spam.TotalMinutes);

                        model.Piezas = pedido.cantidad_articulos;
                        //model.TiempoEspera

                        RappiIncidencias incidencias = new RappiIncidencias();

                        incidencias = db.RappiIncidencias.Where(w => w.no_pedido == model.Orden).FirstOrDefault();

                        if (incidencias == null)
                            viewmodel.Add(model);
                    }


                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return View(viewmodel);
        }

        public ActionResult PreparacionRefresh(DateTime FechaIni, DateTime FechaFin)
        {
            List<PedidoHeader> pedidos = new List<PedidoHeader>();
            try
            {
                using (var db = new iRouteEntities())
                {
                    pedidos = db.PedidoHeader.Where(w => w.status_id == 4 && (w.last_update >= FechaIni && w.last_update <= FechaFin) || w.status_id == 6 && w.last_update >= FechaIni && w.last_update <= FechaFin).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return View(pedidos);
        }

        public ActionResult PreAsignados()
        {
            if (HttpContext.Session["Usuario_ID"] == null)
                return LogOut();

            DateTime fechaFin = DateTime.Today.AddDays(1);
            DateTime fechaIni = fechaFin.AddDays(-1);
            List<PedidoHeader> pedidos = new List<PedidoHeader>();

            try
            {
                using (var db = new iRouteEntities())
                {
                    pedidos = db.PedidoHeader.Where(w => w.status_id == 1 && w.last_update >= fechaIni && w.last_update <= fechaFin).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return View(pedidos);
        }

        public ActionResult PreAsignadosRefresh(DateTime FechaIni, DateTime FechaFin)
        {
            List<PedidoHeader> pedidos = new List<PedidoHeader>();

            try
            {
                using (var db = new iRouteEntities())
                {
                    pedidos = db.PedidoHeader.Where(w => w.status_id == 1 && (w.last_update >= FechaIni && w.last_update <= FechaFin)).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return View(pedidos);
        }

        public ActionResult ReporteIncidencias()
        {
            //12:00:000
            DateTime fechaFin = DateTime.Today.AddDays(1);
            DateTime fechaIni = fechaFin.AddDays(-1);

            List<SP_ReporteIncidencias_Result> Incidencias_Result = new List<SP_ReporteIncidencias_Result>();

            using (var db = new iRouteEntities())
            {
                Incidencias_Result = db.SP_ReporteIncidencias(fechaIni, fechaFin).ToList();
            }

            return View(Incidencias_Result);
        }

        public ActionResult ReporteIncidenciasRefresh(DateTime FechaIni, DateTime FechaFin)
        {
            List<SP_ReporteIncidencias_Result> Incidencias_Result = new List<SP_ReporteIncidencias_Result>();

            using (var db = new iRouteEntities())
            {
                Incidencias_Result = db.SP_ReporteIncidencias(FechaIni, FechaFin).ToList();
            }

            return View(Incidencias_Result);
        }

        public ActionResult ReporteDiarioEntregas()
        {
            DateTime fechaFin = DateTime.Today.AddDays(1);
            DateTime fechaIni = fechaFin.AddDays(-1);

            List<SP_ReporteDiarioEntregas_Result> result = new List<SP_ReporteDiarioEntregas_Result>();

            using (var db = new iRouteEntities())
            {
                result = db.SP_ReporteDiarioEntregas(fechaIni, fechaFin).ToList();
            }

            ViewBag.Entregados = result[0].Entregados;

            ViewBag.PorEntregar = result[1].PorEntregar;

            return View();
        }

        public ActionResult PedidosPorAceptar(int? op)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
                return LogOut();

            if (op != null)
                ViewBag.op = op;
            else
                ViewBag.op = 0;
            DateTime fechaFin = DateTime.Today.AddDays(1);
            DateTime fechaIni = fechaFin.AddDays(-1);
            List<PedidoHeader> pedidos = new List<PedidoHeader>();
            List<ViewModelOrdenesDistancia> headers = new List<ViewModelOrdenesDistancia>();

            using (var db = new iRouteEntities())
            {
                pedidos = db.PedidoHeader.Where(w => w.status_id == 2 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).ToList();

                foreach (var reg in pedidos)
                {
                    ViewModelOrdenesDistancia viewmodel = new ViewModelOrdenesDistancia();
                    ExternalDestination external = new ExternalDestination();
                    external = db.ExternalDestination.Where(w => w.no_pedido == reg.no_pedido).FirstOrDefault();
                    viewmodel.Orden = reg.no_pedido;
                    viewmodel.Tienda_ID = reg.id_tienda_origen;
                    if (reg.id_tienda_origen != 0 || reg.id_tienda_origen != null)
                        viewmodel.TiendaAsignada = db.Tienda.Where(w => w.store_code == reg.id_tienda_origen).Select(s => s.description).FirstOrDefault();
                    else
                        viewmodel.TiendaAsignada = "No tiene Tienda asignada";
                    viewmodel.Piezas = reg.cantidad_articulos;
                    DateTime vlFechaComprada = (DateTime)external.fecha_creacion;
                    viewmodel.FechaComprada = vlFechaComprada;

                    TimeSpan spam = DateTime.Now.Subtract(Convert.ToDateTime(reg.last_update));
                    viewmodel.TiempoEspera = Convert.ToInt32(spam.TotalMinutes);

                    viewmodel.Distancia = Math.Round(decimal.Parse(reg.distancia, CultureInfo.InvariantCulture), 2);

                    headers.Add(viewmodel);
                }
            }

            ViewBag.FechaHasta = DateTime.Now;

            return View(headers);
        }

        public ActionResult PedidosEntregados(int? op, DateTime prmFechaIni, DateTime prmFechaFin)
        {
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
                //ViewBag.Estados = db.Tienda.DistinctBy(d => d.state).Select(s => s.state).ToList();
                List<string> vlEstados = new List<string>();
                vlEstados.Add("Todos");
                vlEstados.AddRange(db.Estado.Select(s => s.state_description).ToList());
                ViewBag.Estados = vlEstados;


                pedidos = db.PedidoHeader.Where(w => w.status_id == 14 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).ToList();

                foreach (var reg in pedidos)
                {
                    ViewModelOrdenesDistancia header = new ViewModelOrdenesDistancia();
                    ExternalDestination external = new ExternalDestination();
                    external = db.ExternalDestination.Where(w => w.no_pedido == reg.no_pedido).FirstOrDefault();
                    header.Orden = reg.no_pedido;
                    header.Tienda_ID = reg.id_tienda_origen;
                    if (reg.id_tienda_origen != 0 || reg.id_tienda_origen != null)
                    {
                        Tienda tienda = new Tienda();
                        tienda = db.Tienda.Where(w => w.store_code == reg.id_tienda_origen).FirstOrDefault();
                        header.TiendaAsignada = reg.id_tienda_origen.ToString() + "-" + tienda.description;
                        header.Estado = tienda.state;
                    }
                    else
                        header.TiendaAsignada = "No tiene Tienda asignada";
                    header.Piezas = reg.cantidad_articulos;
                    DateTime vlFechaComprada = (DateTime)external.fecha_creacion;
                    header.FechaComprada = vlFechaComprada;
                    header.FechaAceptado = reg.acepted_date;
                    header.FechaEntrega = reg.last_update;
                    header.FechaRecolectada = db.HistoricoEstatusRappi.Where(w => w.no_pedido == reg.no_pedido && w.estatus_rappi == "9").Select(s => s.create_date).FirstOrDefault();

                    DateTime vlRecolecata = new DateTime();
                    if (header.FechaRecolectada != null)
                    {
                        vlRecolecata = (DateTime)header.FechaRecolectada;
                    }
                    else
                    {
                        //vlRecolecata = null;
                    }

                    var dbDatalake = new EOMNotifyEntities();

                    DateTime vlPreparacion = Convert.ToDateTime(dbDatalake.EOMNotification_Detail.Where(w => w.order_number == header.Orden && w.item_status_description == "Fulfilled").Select(s => s.fecha_creacion).FirstOrDefault());
                    DateTime vlEntregada = (DateTime)header.FechaEntrega;
                    TimeSpan spam = vlEntregada.Subtract(vlRecolecata);
                    TimeSpan spamRecoleccion = vlPreparacion.Subtract(Convert.ToDateTime(header.FechaAceptado));
                    TimeSpan timeSpan = Convert.ToDateTime(header.FechaRecolectada).Subtract(Convert.ToDateTime(header.FechaAceptado));
                    TimeSpan spantime = Convert.ToDateTime(header.FechaEntrega).Subtract(Convert.ToDateTime(header.FechaComprada));
                    header.Tiempo = Convert.ToInt32(spam.TotalMinutes);
                    header.TiempoEspera = Convert.ToInt32(timeSpan.TotalMinutes);
                    header.TiempoTotal = Convert.ToInt32(spantime.TotalMinutes);
                    header.TiempoRecoleccion = Convert.ToInt32(spamRecoleccion.TotalMinutes);
                    header.Distancia = Math.Round(decimal.Parse(reg.distancia, CultureInfo.InvariantCulture), 2);
                    using (var merch = new me_xpr_01Entities())
                    {
                        string vlstorecode = Convert.ToInt32(reg.id_tienda_origen).ToString("D4");

                        ATARI_LOCATION_REGION_ZONE_V region_zona = new ATARI_LOCATION_REGION_ZONE_V();
                        region_zona = merch.ATARI_LOCATION_REGION_ZONE_V.Where(w => w.location_code == vlstorecode).FirstOrDefault();
                        if (region_zona != null)
                        {
                            header.Region = region_zona.Region;
                            header.Zona = region_zona.Zona;
                        }
                        else
                        {
                            header.Region = "Desconocido";
                            header.Zona = "Desconocido";
                        }
                    }
                    header.Estado = db.Estado.Where(w => w.state_code == db.Tienda.Where(t => t.store_code == reg.id_tienda_origen).Select(s => s.state).FirstOrDefault()).Select(s => s.state_description).FirstOrDefault();

                    headers.Add(header);
                }
            }

            ViewBag.FechaIni = "" + prmFechaIni.Year.ToString() + "-" + prmFechaIni.Month.ToString("D2") + "-" + prmFechaIni.Day.ToString("D2");
            ViewBag.FechaFin = "" + prmFechaFin.Year.ToString() + "-" + prmFechaFin.Month.ToString("D2") + "-" + prmFechaFin.Day.ToString("D2");

            return View(headers);
        }

        public ActionResult PedidosEntregadosRefresh(DateTime prmFechaIni, DateTime prmFechaFin, string prmEstado)
        {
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


            List<PedidoHeader> pedidos = new List<PedidoHeader>();
            List<ViewModelOrdenesDistancia> headers = new List<ViewModelOrdenesDistancia>();

            using (var db = new iRouteEntities())
            {

                pedidos = db.PedidoHeader.Where(w => w.status_id == 14 && (w.last_update >= fechaIni && w.last_update <= fechaFin)).ToList();

                foreach (var reg in pedidos)
                {
                    ViewModelOrdenesDistancia header = new ViewModelOrdenesDistancia();
                    ExternalDestination external = new ExternalDestination();
                    external = db.ExternalDestination.Where(w => w.no_pedido == reg.no_pedido).FirstOrDefault();
                    header.Orden = reg.no_pedido;
                    header.Tienda_ID = reg.id_tienda_origen;
                    if (reg.id_tienda_origen != 0 || reg.id_tienda_origen != null)
                    {
                        Tienda tienda = new Tienda();
                        tienda = db.Tienda.Where(w => w.store_code == reg.id_tienda_origen).FirstOrDefault();
                        header.TiendaAsignada = reg.id_tienda_origen.ToString() + "-" + tienda.description;
                        header.Estado = db.Estado.Where(w => w.state_code == tienda.state).Select(s => s.state_description).FirstOrDefault();
                    }
                    else
                        header.TiendaAsignada = "No tiene Tienda asignada";
                    header.Piezas = reg.cantidad_articulos;
                    DateTime vlFechaComprada = (DateTime)external.fecha_creacion;
                    header.FechaComprada = vlFechaComprada;
                    header.FechaAceptado = reg.acepted_date;
                    header.FechaEntrega = reg.last_update;
                    header.FechaRecolectada = db.HistoricoEstatusRappi.Where(w => w.no_pedido == reg.no_pedido && w.estatus_rappi == "9").Select(s => s.create_date).FirstOrDefault();

                    DateTime vlRecolecata = new DateTime();
                    if (header.FechaRecolectada != null)
                    {
                        vlRecolecata = (DateTime)header.FechaRecolectada;
                    }
                    else
                    {
                        //vlRecolecata = null;
                    }

                    var dbDatalake = new EOMNotifyEntities();

                    DateTime vlPreparacion = Convert.ToDateTime(dbDatalake.EOMNotification_Detail.Where(w => w.order_number == header.Orden && w.item_status_description == "Fulfilled").Select(s => s.fecha_creacion).FirstOrDefault());
                    DateTime vlEntregada = (DateTime)header.FechaEntrega;
                    TimeSpan spam = vlEntregada.Subtract(vlRecolecata);
                    TimeSpan spamRecoleccion = vlPreparacion.Subtract(Convert.ToDateTime(header.FechaAceptado));
                    TimeSpan timeSpan = Convert.ToDateTime(header.FechaRecolectada).Subtract(Convert.ToDateTime(header.FechaAceptado));
                    TimeSpan spantime = Convert.ToDateTime(header.FechaEntrega).Subtract(Convert.ToDateTime(header.FechaComprada));
                    header.Tiempo = Convert.ToInt32(spam.TotalMinutes);
                    header.TiempoEspera = Convert.ToInt32(timeSpan.TotalMinutes);
                    header.TiempoTotal = Convert.ToInt32(spantime.TotalMinutes);
                    header.TiempoRecoleccion = Convert.ToInt32(spamRecoleccion.TotalMinutes);
                    header.Distancia = Math.Round(decimal.Parse(reg.distancia, CultureInfo.InvariantCulture), 2);

                    // Obtener Región y Zona
                    using (var merch = new me_xpr_01Entities())
                    {
                        string vlstorecode = Convert.ToInt32(reg.id_tienda_origen).ToString("D4");

                        ATARI_LOCATION_REGION_ZONE_V region_zona = merch.ATARI_LOCATION_REGION_ZONE_V
                            .Where(w => w.location_code == vlstorecode)
                            .FirstOrDefault();

                        if (region_zona != null)
                        {
                            header.Region = region_zona.Region;
                            header.Zona = region_zona.Zona;
                        }
                        else
                        {
                            header.Region = "Desconocido";
                            header.Zona = "Desconocido";
                        }
                    }

                    if (prmEstado == "Todos")
                        headers.Add(header);
                    else
                    {
                        if (header.Estado == prmEstado)
                            headers.Add(header);
                    }

                }
            }

            ViewBag.FechaIni = "" + prmFechaIni.Year.ToString() + "-" + prmFechaIni.Month.ToString("D2") + "-" + prmFechaIni.Day.ToString("D2");
            ViewBag.FechaFin = "" + prmFechaFin.Year.ToString() + "-" + prmFechaFin.Month.ToString("D2") + "-" + prmFechaFin.Day.ToString("D2");

            return View(headers);
        }

        public ActionResult ReasignadasOmni(int? op, DateTime prmFechaIni, DateTime prmFechaFin)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
                return LogOut();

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

            List<LogEstatusTienda> log = new List<LogEstatusTienda>();
            List<LogEventosRappi> rappilog = new List<LogEventosRappi>();
            List<ViewModelReasignadasOmni> viewmodel = new List<ViewModelReasignadasOmni>();
            List<MotivosReasignacion> motivos = new List<MotivosReasignacion>();
            List<SP_GetCountMotivosShipping_Result> listamotivos = new List<SP_GetCountMotivosShipping_Result>();
            var eom = new EOMNotifyEntities();

            using (var db = new iRouteEntities())
            {
                //log = db.LogEstatusTienda.Where(w => (w.fecha >= fechaIni && w.fecha <= fechaFin)).DistinctBy(d => d.no_pedido).OrderByDescending(o => o.no_pedido).ToList();

                var pedidos_buscar = db.PedidoHeader.Where(w => (w.last_update >= fechaIni && w.last_update <= fechaFin) && w.status_id == 8).Select(s => s.no_pedido).ToList();

                log = db.LogEstatusTienda.Where(w => pedidos_buscar.Contains(w.no_pedido)).DistinctBy(d => d.no_pedido).OrderByDescending(o => o.no_pedido).ToList();

                //var logsec = db.LogEstatusTienda.Where(w => (w.fecha >= fechaIni && w.fecha <= fechaFin)).OrderBy(o => o.no_pedido).ToList();

                //listamotivos = db.SP_GetCountMotivosShipping(fechaIni, fechaFin).ToList();                                

                foreach (var l in log)
                {
                    if (l.no_pedido != "_" && l.no_pedido != null)
                    {
                        ViewModelReasignadasOmni reg = new ViewModelReasignadasOmni();
                        PedidoHeader pedido = new PedidoHeader();
                        pedido = db.PedidoHeader.Where(w => w.no_pedido == l.no_pedido).FirstOrDefault();
                        ExternalDestination external = db.ExternalDestination.Where(w => w.no_pedido == l.no_pedido).FirstOrDefault();

                        reg.Orden = l.no_pedido;
                        reg.ReasignadaID = l.store_no;
                        if (l.store_no != null && l.store_no != 0)
                            reg.ReasignadaNombre = reg.ReasignadaID + " - " + db.Tienda.Where(w => w.store_code == l.store_no).Select(s => s.description).FirstOrDefault().ToString() + " - " + l.detalle;
                        else
                            reg.ReasignadaNombre = l.detalle;

                        //hacer un count de las ordenes por motivos                    
                        reg.Motivo = l.motivo;

                        if (external != null)
                        {
                            DateTime vlFechaComprada = (DateTime)external.fecha_creacion;
                            reg.FechaComprado = vlFechaComprada;
                        }


                        //reg.TiendaShippingId = eom.EOMNotification_Header.Where(w => w.orden_number == pedido.no_pedido).Select(s => s.affiliate_externalid).FirstOrDefault();
                        int vltiendaShipping = Convert.ToInt32(eom.EOMNotification_Detail.Where(w => w.order_number == reg.Orden && w.item_status_description == "Fulfilled").Select(s => s.supplier_name).FirstOrDefault());
                        if (vltiendaShipping != 0)
                            reg.TiendaShippingId = vltiendaShipping.ToString() + " - " + db.Tienda.Where(w => w.store_code == vltiendaShipping).Select(s => s.description).FirstOrDefault().ToString();
                        else
                            reg.TiendaShippingId = "";

                        if (pedido != null)
                        {
                            reg.Piezas = pedido.cantidad_articulos;
                            if (reg.Motivo.Contains("Los datos enviados son inválidos"))
                                reg.Motivo = "Los datos enviados son inválidos";
                            if (reg.Motivo.Contains("El punto de recogida es inválido"))
                                reg.Motivo = "El punto de recogida es inválido";
                            if (reg.Motivo.Contains("No hay cobertura en esta dirección"))
                                reg.Motivo = "Pedido fuera de cobertura";
                            if (reg.Motivo.Contains("Lo sentimos, no hay repartidores disponibles en la zona por el momento"))
                                reg.Motivo = "No hay repartidores disponibles";
                            if (reg.Motivo.Contains("(km) excede el máximo permitido"))
                                reg.Motivo = "Pedido fuera de cobertura";

                            if (pedido.status_id == 8)
                                viewmodel.Add(reg);
                        }
                        else
                        {
                            //viewmodel.Add(reg);
                        }
                    }
                }

                //rappilog = db.LogEventosRappi.Where(w => w.execution_date >= fechaIni && w.execution_date <= fechaFin).ToList();
                var logi = log.Select(s => s.no_pedido).ToList();
                rappilog = db.LogEventosRappi.Where(w => pedidos_buscar.Contains(w.no_pedido) && !logi.Contains(w.no_pedido)).DistinctBy(d => d.no_pedido).OrderByDescending(o => o.no_pedido).ToList();


                foreach (var rapp in rappilog)
                {
                    if (rapp.no_pedido != null && rapp.no_pedido != "_")
                    {
                        ViewModelReasignadasOmni reg = new ViewModelReasignadasOmni();
                        PedidoHeader pedido = new PedidoHeader();
                        pedido = db.PedidoHeader.Where(w => w.no_pedido == rapp.no_pedido).FirstOrDefault();
                        ExternalDestination external = db.ExternalDestination.Where(w => w.no_pedido == rapp.no_pedido).FirstOrDefault();
                        if (pedido != null)
                        {
                            reg.Orden = rapp.no_pedido;
                            reg.ReasignadaNombre = "Error en el servicio de Rappi";
                            reg.Motivo = rapp.service_response;
                            if (external != null)
                            {
                                DateTime vlFechaComprada = (DateTime)external.fecha_creacion;
                                reg.FechaComprado = vlFechaComprada;
                            }

                            //reg.TiendaShippingId = eom.EOMNotification_Header.Where(w => w.orden_number == pedido.no_pedido).Select(s => s.affiliate_externalid).FirstOrDefault();
                            int vltiendaShipping = Convert.ToInt32(eom.EOMNotification_Detail.Where(w => w.order_number == reg.Orden && w.item_status_description == "Fulfilled").Select(s => s.supplier_name).FirstOrDefault());
                            if (vltiendaShipping != 0)
                                reg.TiendaShippingId = vltiendaShipping.ToString() + " - " + db.Tienda.Where(w => w.store_code == vltiendaShipping).Select(s => s.description).FirstOrDefault().ToString();
                            else
                                reg.TiendaShippingId = "";


                            reg.Piezas = pedido.cantidad_articulos;
                            if (reg.Motivo.Contains("Los datos enviados son inválidos"))
                                reg.Motivo = "Los datos enviados son inválidos";
                            if (reg.Motivo.Contains("El punto de recogida es inválido"))
                                reg.Motivo = "El punto de recogida es inválido";
                            if (reg.Motivo.Contains("No hay cobertura en esta dirección"))
                                reg.Motivo = "Pedido fuera de cobertura";
                            if (reg.Motivo.Contains("Lo sentimos, no hay repartidores disponibles en la zona por el momento"))
                                reg.Motivo = "No hay repartidores disponibles";
                            if (reg.Motivo.Contains("(km) excede el máximo permitido"))
                                reg.Motivo = "Pedido fuera de cobertura";


                            if (pedido.status_id == 8)
                                viewmodel.Add(reg);
                        }
                    }
                }

                List<ViewModelReasignadasOmni> viewmodelOrdenado = viewmodel.OrderBy(b => b.Orden).ToList();

                string vlno_pedidoCiclo = "";
                for (int i = 0; i < viewmodelOrdenado.Count(); i++)
                {
                    if (i != 0)
                    {
                        if (vlno_pedidoCiclo == viewmodelOrdenado[i].Orden)
                        {
                            viewmodelOrdenado.Remove(viewmodelOrdenado[i]);

                        }
                        else
                        {
                            vlno_pedidoCiclo = viewmodelOrdenado[i].Orden;
                        }
                    }
                    else
                    {
                        vlno_pedidoCiclo = viewmodelOrdenado[i].Orden;
                    }
                }
                var motivoCount = new Dictionary<string, int>();

                foreach (var i in viewmodelOrdenado)
                {
                    if (motivoCount.ContainsKey(i.Motivo))
                    {
                        motivoCount[i.Motivo]++;
                    }
                    else
                    {
                        motivoCount[i.Motivo] = 1;
                    }
                }

                foreach (var kvp in motivoCount)
                {
                    SP_GetCountMotivosShipping_Result reg = new SP_GetCountMotivosShipping_Result
                    {
                        motivo = kvp.Key,
                        cant = kvp.Value
                    };

                    listamotivos.Add(reg);
                }

                int vltotal = 0;
                foreach (var item in listamotivos)
                {
                    vltotal = vltotal + Convert.ToInt32(item.cant);
                }

                SP_GetCountMotivosShipping_Result total = new SP_GetCountMotivosShipping_Result();

                total.motivo = "Total";
                total.cant = vltotal;
                listamotivos = listamotivos.OrderByDescending(b => b.cant).ToList();
                listamotivos.Add(total);

            }

            List<string> dropMotivos = new List<string>();
            List<string> CantMotivos = new List<string>();

            dropMotivos.Add("Todos");

            foreach (var item in listamotivos)
            {
                if (item.motivo != "Total")
                {
                    dropMotivos.Add(item.motivo);
                    CantMotivos.Add(item.cant.ToString());
                }

            }


            List<string> vlMotivosGrafica = new List<string>();

            foreach (var item in dropMotivos)
            {
                if (item != "Todos")
                    vlMotivosGrafica.Add(item);
            }

            ViewBag.dropMotivos = dropMotivos;
            ViewBag.MotivosGrafica = System.Text.Json.JsonSerializer.Serialize(vlMotivosGrafica.ToArray());
            ViewBag.CantMotivos = System.Text.Json.JsonSerializer.Serialize(CantMotivos.ToArray());
            ViewBag.motivos = listamotivos;
            ViewBag.FechaIni = "" + prmFechaIni.Year.ToString() + "-" + prmFechaIni.Month.ToString("D2") + "-" + prmFechaIni.Day.ToString("D2");
            ViewBag.FechaFin = "" + prmFechaFin.Year.ToString() + "-" + prmFechaFin.Month.ToString("D2") + "-" + prmFechaFin.Day.ToString("D2");

            return View(viewmodel);
            //return Redirect("ReasignadasOmni");
        }

        public ActionResult ReasignadasOmniRefresh(DateTime prmFechaIni, DateTime prmFechaFin, string prmMotivo)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
                return LogOut();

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

            List<LogEstatusTienda> log = new List<LogEstatusTienda>();
            List<LogEventosRappi> rappilog = new List<LogEventosRappi>();
            List<ViewModelReasignadasOmni> viewmodel = new List<ViewModelReasignadasOmni>();
            List<MotivosReasignacion> motivos = new List<MotivosReasignacion>();
            List<SP_GetCountMotivosShipping_Result> listamotivos = new List<SP_GetCountMotivosShipping_Result>();
            var eom = new EOMNotifyEntities();

            using (var db = new iRouteEntities())
            {
                var pedidos_buscar = db.PedidoHeader.Where(w => (w.last_update >= fechaIni && w.last_update <= fechaFin) && w.status_id == 8).Select(s => s.no_pedido).ToList();
                log = db.LogEstatusTienda.Where(w => pedidos_buscar.Contains(w.no_pedido)).DistinctBy(d => d.no_pedido).OrderByDescending(o => o.no_pedido).ToList();

                //log = db.LogEstatusTienda.Where(w => (w.fecha >= fechaIni && w.fecha <= fechaFin)).DistinctBy(d => d.no_pedido).OrderBy(o => o.no_pedido).ToList();

                //var logsec = db.LogEstatusTienda.Where(w => (w.fecha >= fechaIni && w.fecha <= fechaFin)).OrderBy(o => o.no_pedido).ToList();

                ////listamotivos = db.SP_GetCountMotivosShipping(fechaIni, fechaFin).ToList();                                

                foreach (var l in log)
                {
                    if (l.no_pedido != "_" && l.no_pedido != null)
                    {
                        ViewModelReasignadasOmni reg = new ViewModelReasignadasOmni();
                        PedidoHeader pedido = new PedidoHeader();
                        pedido = db.PedidoHeader.Where(w => w.no_pedido == l.no_pedido).FirstOrDefault();
                        ExternalDestination external = db.ExternalDestination.Where(w => w.no_pedido == l.no_pedido).FirstOrDefault();

                        reg.Orden = l.no_pedido;
                        reg.ReasignadaID = l.store_no;
                        if (l.store_no != null && l.store_no != 0)
                            reg.ReasignadaNombre = reg.ReasignadaID + " - " + db.Tienda.Where(w => w.store_code == l.store_no).Select(s => s.description).FirstOrDefault().ToString() + " - " + l.detalle;
                        else
                            reg.ReasignadaNombre = l.detalle;

                        //hacer un count de las ordenes por motivos                    
                        reg.Motivo = l.motivo;

                        if (external != null)
                        {
                            DateTime vlFechaComprada = (DateTime)external.fecha_creacion;
                            reg.FechaComprado = vlFechaComprada;
                        }


                        //reg.TiendaShippingId = eom.EOMNotification_Header.Where(w => w.orden_number == pedido.no_pedido).Select(s => s.affiliate_externalid).FirstOrDefault();
                        int vltiendaShipping = Convert.ToInt32(eom.EOMNotification_Detail.Where(w => w.order_number == reg.Orden && w.item_status_description == "Fulfilled").Select(s => s.supplier_name).FirstOrDefault());
                        if (vltiendaShipping != 0)
                            reg.TiendaShippingId = vltiendaShipping.ToString() + " - " + db.Tienda.Where(w => w.store_code == vltiendaShipping).Select(s => s.description).FirstOrDefault().ToString();
                        else
                            reg.TiendaShippingId = "";
                        if (reg.Motivo.Contains("Los datos enviados son inválidos"))
                            reg.Motivo = "Los datos enviados son inválidos";
                        if (reg.Motivo.Contains("El punto de recogida es inválido"))
                            reg.Motivo = "El punto de recogida es inválido";
                        if (reg.Motivo.Contains("No hay cobertura en esta dirección"))
                            reg.Motivo = "Pedido fuera de cobertura";
                        if (reg.Motivo.Contains("Lo sentimos, no hay repartidores disponibles en la zona por el momento"))
                            reg.Motivo = "No hay repartidores disponibles";
                        if (reg.Motivo.Contains("(km) excede el máximo permitido"))
                            reg.Motivo = "Pedido fuera de cobertura";

                        if (pedido != null)
                        {
                            reg.Piezas = pedido.cantidad_articulos;

                            if (prmMotivo == "Todos" && pedido.status_id == 8)
                                viewmodel.Add(reg);
                            else
                            {
                                if (pedido.status_id == 8 && reg.Motivo == prmMotivo)
                                    viewmodel.Add(reg);
                            }
                        }
                        else
                        {
                            //viewmodel.Add(reg);
                        }
                    }
                }

                //rappilog = db.LogEventosRappi.Where(w => w.execution_date >= fechaIni && w.execution_date <= fechaFin).ToList();

                var logi = log.Select(s => s.no_pedido).ToList();
                rappilog = db.LogEventosRappi.Where(w => pedidos_buscar.Contains(w.no_pedido) && !logi.Contains(w.no_pedido)).DistinctBy(d => d.no_pedido).OrderByDescending(o => o.no_pedido).ToList();

                foreach (var rapp in rappilog)
                {
                    if (rapp.no_pedido != null && rapp.no_pedido != "_")
                    {
                        ViewModelReasignadasOmni reg = new ViewModelReasignadasOmni();
                        PedidoHeader pedido = new PedidoHeader();
                        pedido = db.PedidoHeader.Where(w => w.no_pedido == rapp.no_pedido).FirstOrDefault();
                        ExternalDestination external = db.ExternalDestination.Where(w => w.no_pedido == rapp.no_pedido).FirstOrDefault();
                        if (pedido != null)
                        {
                            reg.Orden = rapp.no_pedido;
                            reg.ReasignadaNombre = "Error en el servicio de Rappi";
                            reg.Motivo = rapp.service_response;
                            if (reg.Motivo.Contains("Los datos enviados son inválidos"))
                                reg.Motivo = "Los datos enviados son inválidos";
                            if (reg.Motivo.Contains("El punto de recogida es inválido"))
                                reg.Motivo = "El punto de recogida es inválido";
                            if (reg.Motivo.Contains("No hay cobertura en esta dirección"))
                                reg.Motivo = "Pedido fuera de cobertura";
                            if (reg.Motivo.Contains("Lo sentimos, no hay repartidores disponibles en la zona por el momento"))
                                reg.Motivo = "No hay repartidores disponibles";
                            if (reg.Motivo.Contains("(km) excede el máximo permitido"))
                                reg.Motivo = "Pedido fuera de cobertura";
                            if (external != null)
                            {
                                DateTime vlFechaComprada = (DateTime)external.fecha_creacion;
                                reg.FechaComprado = vlFechaComprada;
                            }

                            //reg.TiendaShippingId = eom.EOMNotification_Header.Where(w => w.orden_number == pedido.no_pedido).Select(s => s.affiliate_externalid).FirstOrDefault();
                            int vltiendaShipping = Convert.ToInt32(eom.EOMNotification_Detail.Where(w => w.order_number == reg.Orden && w.item_status_description == "Fulfilled").Select(s => s.supplier_name).FirstOrDefault());
                            if (vltiendaShipping != 0)
                                reg.TiendaShippingId = vltiendaShipping.ToString() + " - " + db.Tienda.Where(w => w.store_code == vltiendaShipping).Select(s => s.description).FirstOrDefault().ToString();
                            else
                                reg.TiendaShippingId = "";


                            reg.Piezas = pedido.cantidad_articulos;

                            if (prmMotivo == "Todos" && pedido.status_id == 8)
                                viewmodel.Add(reg);
                            else
                            {
                                if (pedido.status_id == 8 && reg.Motivo == prmMotivo)
                                    viewmodel.Add(reg);
                            }
                        }
                    }
                }

                List<ViewModelReasignadasOmni> viewmodelOrdenado = viewmodel.OrderBy(b => b.Orden).ToList();

                string vlno_pedidoCiclo = "";
                for (int i = 0; i < viewmodelOrdenado.Count(); i++)
                {
                    if (i != 0)
                    {
                        if (vlno_pedidoCiclo == viewmodelOrdenado[i].Orden)
                        {
                            viewmodelOrdenado.Remove(viewmodelOrdenado[i]);

                        }
                        else
                        {
                            vlno_pedidoCiclo = viewmodelOrdenado[i].Orden;
                        }
                    }
                    else
                    {
                        vlno_pedidoCiclo = viewmodelOrdenado[i].Orden;
                    }
                }
                var motivoCount = new Dictionary<string, int>();

                foreach (var i in viewmodelOrdenado)
                {
                    if (motivoCount.ContainsKey(i.Motivo))
                    {
                        motivoCount[i.Motivo]++;
                    }
                    else
                    {
                        motivoCount[i.Motivo] = 1;
                    }
                }

                foreach (var kvp in motivoCount)
                {
                    SP_GetCountMotivosShipping_Result reg = new SP_GetCountMotivosShipping_Result
                    {
                        motivo = kvp.Key,
                        cant = kvp.Value
                    };

                    listamotivos.Add(reg);
                }

                int vltotal = 0;
                foreach (var item in listamotivos)
                {
                    vltotal = vltotal + Convert.ToInt32(item.cant);
                }

                SP_GetCountMotivosShipping_Result total = new SP_GetCountMotivosShipping_Result();

                total.motivo = "Total";
                total.cant = vltotal;

                listamotivos.Add(total);

            }

            List<string> dropMotivos = new List<string>();

            dropMotivos.Add("Todos");

            foreach (var item in listamotivos)
            {
                if (item.motivo != "Total")
                    dropMotivos.Add(item.motivo);
            }

            ViewBag.dropMotivos = dropMotivos;
            ViewBag.motivos = listamotivos;
            ViewBag.FechaIni = "" + prmFechaIni.Year.ToString() + "-" + prmFechaIni.Month.ToString("D2") + "-" + prmFechaIni.Day.ToString("D2");
            ViewBag.FechaFin = "" + prmFechaFin.Year.ToString() + "-" + prmFechaFin.Month.ToString("D2") + "-" + prmFechaFin.Day.ToString("D2");

            return View(viewmodel);
        }

        public ActionResult ReasignadasPorFaltaInventario(DateTime? prmFechaIni, DateTime? prmFechaFin)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
                return LogOut();

            DateTime fechaIni = new DateTime();
            DateTime fechaFin = new DateTime();
            if (prmFechaIni != null && prmFechaFin != null)
            {
                fechaFin = Convert.ToDateTime(prmFechaFin).Date.AddDays(1);
                fechaIni = Convert.ToDateTime(prmFechaIni).Date;
            }
            else
            {
                if (vgFechaIni.Date.ToString("d") != "01/01/0001" && vgFechaIni != null)
                {
                    fechaFin = vgFechaFin;
                    fechaIni = vgFechaIni;
                }
                else
                {
                    fechaFin = DateTime.Today.AddDays(1);
                    fechaIni = fechaFin.AddDays(-1);
                }

            }

            // List<SP_GetTopTiendasSinInventario_Result> result = new List<SP_GetTopTiendasSinInventario_Result>();
            // List<SP_ReporteDesgloseReasignadasSinInventario_Result> model = new List<SP_ReporteDesgloseReasignadasSinInventario_Result>();

            try
            {
                using (var db = new iRouteEntities())
                {
                    var result = db.SP_GetTopTiendasSinInventario(fechaIni, fechaFin).ToList();

                    var model = db.SP_ReporteDesgloseReasignadasSinInventario(fechaIni, fechaFin).ToList();

                    ViewBag.TopTiendas = result;

                    ViewBag.FechaIni = "" + fechaIni.Year.ToString() + "-" + fechaIni.Month.ToString("D2") + "-" + fechaIni.Day.ToString("D2");
                    ViewBag.FechaFin = "" + fechaFin.Year.ToString() + "-" + fechaFin.Month.ToString("D2") + "-" + fechaFin.Day.ToString("D2");

                    return View(model);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            //ViewBag.FechaIni = "" + fechaIni.Year.ToString() + "-" + fechaIni.Month.ToString("D2") + "-" + fechaIni.Day.ToString("D2");
            //ViewBag.FechaFin = "" + fechaFin.Year.ToString() + "-" + fechaFin.Month.ToString("D2") + "-" + fechaFin.Day.ToString("D2");
            //return View(model);
        }

        public ActionResult ReasignadasPorFaltaInventarioRefresh(DateTime prmFechaIni, DateTime prmFechaFin)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
                return LogOut();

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

            //List<SP_GetTopTiendasSinInventario_Result> result = new List<SP_GetTopTiendasSinInventario_Result>();
            //List<SP_ReporteDesgloseReasignadasSinInventario_Result> model = new List<SP_ReporteDesgloseReasignadasSinInventario_Result>();

            try
            {
                using (var db = new iRouteEntities())
                {
                    var result = db.SP_GetTopTiendasSinInventario(fechaIni, fechaFin).ToList();

                    var model = db.SP_ReporteDesgloseReasignadasSinInventario(fechaIni, fechaFin).ToList();

                    ViewBag.TopTiendas = result;
                    ViewBag.FechaIni = "" + prmFechaIni.Year.ToString() + "-" + prmFechaIni.Month.ToString("D2") + "-" + prmFechaIni.Day.ToString("D2");
                    ViewBag.FechaFin = "" + prmFechaFin.Year.ToString() + "-" + prmFechaFin.Month.ToString("D2") + "-" + prmFechaFin.Day.ToString("D2");

                    return View(model);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }


        }

        public ActionResult DetalleTienda(string no_pedido)
        {
            ViewModelPedidoDetallado detalle = new ViewModelPedidoDetallado();
            List<PedidoDetail> pedidoDetails = new List<PedidoDetail>();
            List<HistoricoEstatusRappi> estatusRappis = new List<HistoricoEstatusRappi>();
            detalle.detalle = new List<ViewModelDetalle>();
            var dbdatalake = new EOMNotifyEntities();
            List<SeguimientoRappi> seguimientos = new List<SeguimientoRappi>();

            Tienda tienda = new Tienda();
            using (var db = new iRouteEntities())
            {
                PedidoHeader pedido = new PedidoHeader();

                pedido = db.PedidoHeader.Where(W => W.no_pedido == no_pedido).FirstOrDefault();
                ViewBag.Url = pedido.tracking_url;
                detalle.no_pedido = no_pedido;

                detalle.externalDestination = db.ExternalDestination.Where(w => w.no_pedido == pedido.no_pedido).FirstOrDefault();
                List<GetStoreDistanceList_Result> gettiendas = new List<GetStoreDistanceList_Result>();
                gettiendas = db.GetStoreDistanceList(detalle.externalDestination.latitud, detalle.externalDestination.longitud, "").ToList();
                if (pedido.id_tienda_origen == 0 || pedido.id_tienda_origen == null)
                {
                    var vlTiendaShipping = Convert.ToInt32(dbdatalake.EOMNotification_Detail.Where(w => w.order_number == no_pedido && w.item_status_description == "Fulfilled").Select(s => s.supplier_name).FirstOrDefault());
                    detalle.tienda = db.Tienda.Where(w => w.store_code == vlTiendaShipping).FirstOrDefault();
                }
                else
                {
                    detalle.tienda = db.Tienda.Where(w => w.store_code == pedido.id_tienda_origen).FirstOrDefault();
                    foreach (var d in gettiendas)
                    {
                        if (d.store_code == detalle.tienda.store_code)
                            detalle.Distancia = Math.Round((double)d.distance, 2);
                    }
                }

                if (pedido.id_tienda_origen == null)
                    pedido.id_tienda_origen = 0;
                ViewBag.Tienda_ID = pedido.id_tienda_origen;

                pedidoDetails = db.PedidoDetail.Where(w => w.no_pedido == pedido.no_pedido).ToList();
                foreach (var item in pedidoDetails)
                {
                    ViewModelDetalle product = new ViewModelDetalle();

                    product.sku = item.sku;
                    product.Descripcion = db.Producto.Where(w => w.sku == item.sku).Select(s => s.description).FirstOrDefault();
                    product.cantidad = item.cantidad;

                    detalle.detalle.Add(product);
                }

                estatusRappis = db.HistoricoEstatusRappi.Where(w => w.no_pedido == no_pedido).ToList();

                foreach (var reg in estatusRappis)
                {
                    var estatusrappiId = Convert.ToInt32(reg.estatus_rappi);
                    SeguimientoRappi seguimiento = new SeguimientoRappi()
                    {
                        Fecha = reg.create_date,
                        EstatusRappi = db.EstatusPedidoRappi.Where(w => w.id == estatusrappiId).Select(s => s.status_rappi).FirstOrDefault().ToString(),
                    };
                    seguimientos.Add(seguimiento);
                }

                ViewBag.Seguimiento = seguimientos;
            }

            return View(detalle);
        }

        public ActionResult PedidosRetrasoRecoleccion(int? op, DateTime prmFechaIni, DateTime prmFechaFin)
        {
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
            List<ViewModelOrdenesDistancia> listado = new List<ViewModelOrdenesDistancia>();
            List<RappiIncidencias> retrasos = new List<RappiIncidencias>();
            using (var db = new iRouteEntities())
            {

                pedidos = db.PedidoHeader.Where(w => w.status_id == 4 && (w.last_update >= fechaIni && w.last_update <= fechaFin) || w.status_id == 6 && w.last_update >= fechaIni && w.last_update <= fechaFin).ToList();

                retrasos = db.RappiIncidencias.Where(w => w.fecha_acept >= fechaIni && w.fecha_acept <= fechaFin).ToList();

                foreach (var pedido in pedidos)
                {
                    ExternalDestination external = new ExternalDestination();
                    ViewModelOrdenesDistancia model = new ViewModelOrdenesDistancia();
                    external = db.ExternalDestination.Where(w => w.no_pedido == pedido.no_pedido).FirstOrDefault();

                    model.Orden = pedido.no_pedido;
                    DateTime vlFechaComprada = (DateTime)external.fecha_creacion;
                    model.FechaComprada = vlFechaComprada;
                    model.Tienda_ID = pedido.id_tienda_origen;
                    model.TiendaAsignada = db.Tienda.Where(w => w.store_code == pedido.id_tienda_origen).Select(s => s.description).FirstOrDefault(); ;
                    model.FechaAceptado = pedido.acepted_date;
                    model.Distancia = Math.Round(decimal.Parse(pedido.distancia, CultureInfo.InvariantCulture), 2);

                    TimeSpan spam = DateTime.Now.Subtract(Convert.ToDateTime(model.FechaAceptado));
                    model.TiempoEspera = Convert.ToInt32(spam.TotalMinutes);

                    model.Piezas = pedido.cantidad_articulos;
                    //model.TiempoEspera

                    RappiIncidencias incidencias = new RappiIncidencias();

                    incidencias = db.RappiIncidencias.Where(w => w.no_pedido == model.Orden).FirstOrDefault();

                    if (incidencias != null)
                    {
                        //model.Tiempo = 
                        TimeSpan timeSpan = DateTime.Now.Subtract(Convert.ToDateTime(incidencias.inicioIncidencia));
                        model.Tiempo = Convert.ToInt32(timeSpan.TotalMinutes);

                        listado.Add(model);
                    }

                }
            }

            return View(listado);
        }

        public ActionResult PedidosRetrasoEntrega(int? op)
        {
            return View();
        }

        public ActionResult CanceladosPostPickup(int? op, DateTime prmFechaIni, DateTime prmFechaFin)
        {
            if (op != null)
                ViewBag.op = op;
            else
                ViewBag.op = 0;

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
            List<PedidoHeader> pedidosPost = new List<PedidoHeader>();
            List<ViewModelOrdenesDistancia> headers = new List<ViewModelOrdenesDistancia>();

            using (var db = new iRouteEntities())
            {
                pedidosPost = db.PedidoHeader.Where(w => w.status_id == 9 && (w.last_update >= fechaIni && w.last_update <= fechaFin) || w.status_id == 10 && w.last_update >= fechaIni && w.last_update <= fechaFin).ToList();

                foreach (var reg in pedidosPost)
                {
                    HistoricoEstatusRappi historico = new HistoricoEstatusRappi();

                    historico = db.HistoricoEstatusRappi.Where(w => w.no_pedido == reg.no_pedido && w.estatus_rappi == "9").FirstOrDefault();

                    if (historico != null)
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
                        header.FechaRecolectada = db.HistoricoEstatusRappi.Where(w => w.no_pedido == header.Orden && w.estatus_rappi == "9").Select(s => s.create_date).FirstOrDefault();
                        DateTime vltiempo = new DateTime();
                        vltiempo = Convert.ToDateTime(db.HistoricoEstatusRappi.Where(w => w.no_pedido == header.Orden && (w.estatus_rappi == "14" || w.estatus_rappi == "17")).Select(s => s.create_date).FirstOrDefault());
                        TimeSpan spam = Convert.ToDateTime(header.FechaEntrega).Subtract(vltiempo);
                        header.Tiempo = Convert.ToInt32(spam.TotalMinutes);
                        header.FechaEntrega = vltiempo;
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

            ViewBag.FechaIni = "" + prmFechaIni.Year.ToString() + "-" + prmFechaIni.Month.ToString("D2") + "-" + prmFechaIni.Day.ToString("D2");
            ViewBag.FechaFin = "" + prmFechaFin.Year.ToString() + "-" + prmFechaFin.Month.ToString("D2") + "-" + prmFechaFin.Day.ToString("D2");

            return View(headers);
        }

        public ActionResult CanceladosPostPickupRefresh(DateTime FechaIni, DateTime FechaFin)
        {

            List<PedidoHeader> pedidos = new List<PedidoHeader>();
            List<ViewModelOrdenesDistancia> headers = new List<ViewModelOrdenesDistancia>();

            using (var db = new iRouteEntities())
            {
                pedidos = db.PedidoHeader.Where(w => w.status_id == 9 && (w.last_update >= FechaIni && w.last_update <= FechaFin) || w.status_id == 10 && w.last_update >= FechaIni && w.last_update <= FechaFin).ToList();

                foreach (var reg in pedidos)
                {
                    HistoricoEstatusRappi historico = new HistoricoEstatusRappi();

                    historico = db.HistoricoEstatusRappi.Where(w => w.no_pedido == reg.no_pedido && w.estatus_rappi == "9").FirstOrDefault();

                    if (historico != null)
                    {
                        ViewModelOrdenesDistancia header = new ViewModelOrdenesDistancia();
                        ExternalDestination external = new ExternalDestination();
                        external = db.ExternalDestination.Where(w => w.no_pedido == reg.no_pedido).FirstOrDefault();
                        header.Orden = reg.no_pedido;
                        header.Tienda_ID = reg.id_tienda_origen;
                        if (reg.id_tienda_origen != 0 || reg.id_tienda_origen != null)
                            header.TiendaAsignada = header.Tienda_ID + db.Tienda.Where(w => w.store_code == reg.id_tienda_origen).Select(s => s.description).FirstOrDefault();
                        else
                            header.TiendaAsignada = "No tiene Tienda asignada";
                        header.Piezas = reg.cantidad_articulos;
                        DateTime vlFechaComprada = (DateTime)external.fecha_creacion;
                        header.FechaComprada = vlFechaComprada;
                        header.FechaAceptado = reg.acepted_date;
                        header.Distancia = Math.Round(decimal.Parse(reg.distancia, CultureInfo.InvariantCulture), 2);
                        header.Motivo = db.LogCancelacion.Where(w => w.no_pedido == header.Orden).Select(s => s.motivo).ToList().LastOrDefault();
                        ViewBag.Status_ID = reg.status_id;

                        headers.Add(header);
                    }
                }
            }

            ViewBag.FechaHasta = DateTime.Now;
            return View();
        }

        public ActionResult CanceladosPrePickup(int? op, DateTime prmFechaIni, DateTime prmFechaFin)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
                return LogOut();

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

            ViewBag.FechaIni = "" + prmFechaIni.Year.ToString() + "-" + prmFechaIni.Month.ToString("D2") + "-" + prmFechaIni.Day.ToString("D2");
            ViewBag.FechaFin = "" + prmFechaFin.Year.ToString() + "-" + prmFechaFin.Month.ToString("D2") + "-" + prmFechaFin.Day.ToString("D2");

            return View(headers);
        }

        public ActionResult CanceladosPrePickupRefresh(DateTime FechaIni, DateTime FechaFin)
        {
            DateTime vlFechaIni = FechaIni.Date;
            DateTime vlFechaFin = FechaFin.Date.AddDays(1);
            List<PedidoHeader> pedidos = new List<PedidoHeader>();
            List<ViewModelOrdenesDistancia> headers = new List<ViewModelOrdenesDistancia>();

            using (var db = new iRouteEntities())
            {
                pedidos = db.PedidoHeader.Where(w => w.status_id == 9 && (w.last_update >= vlFechaIni && w.last_update <= vlFechaFin) || w.status_id == 10 && w.last_update >= vlFechaIni && w.last_update <= vlFechaFin).ToList();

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
                        header.FechaRecolectada = db.HistoricoEstatusRappi.Where(w => w.no_pedido == header.Orden && w.estatus_rappi == "9").Select(s => s.create_date).FirstOrDefault();
                        DateTime vltiempo = new DateTime();
                        vltiempo = Convert.ToDateTime(db.HistoricoEstatusRappi.Where(w => w.no_pedido == header.Orden && (w.estatus_rappi == "14" || w.estatus_rappi == "17")).Select(s => s.create_date).FirstOrDefault());
                        TimeSpan spam = Convert.ToDateTime(header.FechaEntrega).Subtract(vltiempo);
                        header.Tiempo = Convert.ToInt32(spam.TotalMinutes);
                        header.FechaEntrega = reg.last_update;
                        header.Distancia = Math.Round(decimal.Parse(reg.distancia, CultureInfo.InvariantCulture), 2);
                        header.Motivo = db.LogCancelacion.Where(w => w.no_pedido == header.Orden).Select(s => s.motivo).ToList().LastOrDefault();
                        ViewBag.Status_ID = reg.status_id;

                        headers.Add(header);
                    }
                }
            }

            ViewBag.FechaIni = "" + vlFechaIni.Year.ToString() + "-" + vlFechaIni.Month.ToString("D2") + "-" + vlFechaIni.Day.ToString("D2");
            ViewBag.FechaFin = "" + vlFechaFin.Year.ToString() + "-" + vlFechaFin.Month.ToString("D2") + "-" + vlFechaFin.Day.ToString("D2");

            return View(headers);
        }
        public ActionResult CancelarRefresh(int? tipo_cancelacion, DateTime FechaIni, DateTime FechaFin)
        {
            DateTime vlFechaIni = FechaIni.Date;
            DateTime vlFechaFin = FechaFin.Date.AddDays(1);
            List<PedidoHeader> pedidos = new List<PedidoHeader>();
            List<ViewModelOrdenesDistancia> headers = new List<ViewModelOrdenesDistancia>();

            using (var db = new iRouteEntities())
            {
                pedidos = db.PedidoHeader.Where(w => w.status_id == 9 && (w.last_update >= vlFechaIni && w.last_update <= vlFechaFin) || w.status_id == 10 && w.last_update >= vlFechaIni && w.last_update <= vlFechaFin).ToList();

                foreach (var reg in pedidos)
                {
                    HistoricoEstatusRappi historico = new HistoricoEstatusRappi();
                    historico = db.HistoricoEstatusRappi.Where(w => w.no_pedido == reg.no_pedido && w.estatus_rappi == "9").FirstOrDefault();

                    if (tipo_cancelacion == 1) //cancelados prepickup
                    {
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
                            header.FechaRecolectada = db.HistoricoEstatusRappi.Where(w => w.no_pedido == header.Orden && w.estatus_rappi == "9").Select(s => s.create_date).FirstOrDefault();
                            DateTime vltiempo = new DateTime();
                            vltiempo = Convert.ToDateTime(db.HistoricoEstatusRappi.Where(w => w.no_pedido == header.Orden && (w.estatus_rappi == "14" || w.estatus_rappi == "17")).Select(s => s.create_date).FirstOrDefault());
                            TimeSpan spam = Convert.ToDateTime(header.FechaEntrega).Subtract(vltiempo);
                            header.Tiempo = Convert.ToInt32(spam.TotalMinutes);
                            header.FechaEntrega = vltiempo;
                            header.Distancia = Math.Round(decimal.Parse(reg.distancia, CultureInfo.InvariantCulture), 2);

                            ViewBag.Status_ID = reg.status_id;

                            headers.Add(header);
                        }

                    }
                    else
                    {
                        if (historico != null)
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
                            header.FechaRecolectada = db.HistoricoEstatusRappi.Where(w => w.no_pedido == header.Orden && w.estatus_rappi == "9").Select(s => s.create_date).FirstOrDefault();
                            DateTime vltiempo = new DateTime();
                            vltiempo = Convert.ToDateTime(db.HistoricoEstatusRappi.Where(w => w.no_pedido == header.Orden && (w.estatus_rappi == "14" || w.estatus_rappi == "17")).Select(s => s.create_date).FirstOrDefault());
                            TimeSpan spam = Convert.ToDateTime(header.FechaEntrega).Subtract(vltiempo);
                            header.Tiempo = Convert.ToInt32(spam.TotalMinutes);
                            header.FechaEntrega = vltiempo;
                            header.Distancia = Math.Round(decimal.Parse(reg.distancia, CultureInfo.InvariantCulture), 2);

                            ViewBag.Status_ID = reg.status_id;

                            headers.Add(header);
                        }
                    }

                }
            }

            ViewBag.FechaIni = "" + vlFechaIni.Year.ToString() + "-" + vlFechaIni.Month.ToString("D2") + "-" + vlFechaIni.Day.ToString("D2");
            ViewBag.FechaFin = "" + vlFechaFin.Year.ToString() + "-" + vlFechaFin.Month.ToString("D2") + "-" + vlFechaFin.Day.ToString("D2");

            return View(headers);
        }

        public ActionResult CanceladosExpress()
        {
            if (HttpContext.Session["Usuario_ID"] == null)
            {
                Session.Clear();   // Elimina todos los valores de la sesión
                Session.Abandon(); // Finaliza la sesión actual
                Response.Redirect(Url.Action("LogIn", "Home"));
            }

            DateTime fechaIni = new DateTime();
            DateTime fechaFin = new DateTime();

            if (vgFechaIni2.Date.ToString("d") != "01/01/0001" && vgFechaIni2 != null)
            {
                fechaIni = DateTime.Today.AddDays(-7);
                fechaFin = DateTime.Today.AddHours(23).AddMinutes(59);
            }
            else
            {
                fechaIni = DateTime.Today;
                fechaFin = DateTime.Today.AddHours(23).AddMinutes(59);
            }

            List<ViewModelOrdenesCanceladas> headers = new List<ViewModelOrdenesCanceladas>();
            using (var db = new iRouteEntities())
            {
                //pedidosPost = db.PedidoHeader.Where(w => w.status_id == 9 && (w.last_update >= fechaIni && w.last_update <= fechaFin) || w.status_id == 10 && w.last_update >= fechaIni && w.last_update <= fechaFin).ToList();

                var estatusId = new string[] { "9", "12", "7", "10" };
                headers = (from t1 in db.PedidoHeader.Where(w => estatusId.Contains(w.status_id.ToString()) && (w.create_date >= fechaIni && w.create_date <= fechaFin))
                           from t2 in db.HistoricoEstatusRappi.Where(w => t1.no_pedido == w.no_pedido && w.estatus_rappi == "9").DefaultIfEmpty()
                           from t3 in db.LogCancelacion.Where(o => t1.no_pedido == o.no_pedido && o.motivo != "Cancelacion total por tienda").OrderByDescending(o => o.fecha).Take(1).DefaultIfEmpty()
                           from t4 in db.EstatusPedido.Where(o => o.id == t1.status_id)
                           select new ViewModelOrdenesCanceladas
                           {
                               Orden = t1.no_pedido,
                               FechaCreacion = t1.create_date,
                               Tipo = (
                                   t2.estatus_rappi == null ? "PRE-PICKUP" :
                                   t2.estatus_rappi != null ? "POST-PICKUP" : ""
                                  ),
                               FechaCancelacion = t3.fecha,
                               Motivo = t3.motivo,
                               Estatus = t4.descripcion,
                               EstatusId = t1.status_id,
                               FechaAceptado = t1.acepted_date,
                               FechaRecolectada = t2.create_date
                           }).ToList();

                // Agregar motivo a ordenes sin motivo de cancelación.
                foreach (var item in headers)
                {
                    if (String.IsNullOrEmpty(item.Motivo) == true)
                    {
                        var log = db.LogCancelacion.Where(o => item.Orden == o.no_pedido).OrderByDescending(o => o.fecha).FirstOrDefault();
                        if (log != null)
                        {
                            item.FechaCancelacion = log.fecha;
                            item.Motivo = log.motivo;
                        }
                    }
                }

            }

            ViewBag.FechaIni = "" + fechaIni.Year.ToString() + "-" + fechaIni.Month.ToString("D2") + "-" + fechaIni.Day.ToString("D2");
            ViewBag.FechaFin = "" + fechaFin.Year.ToString() + "-" + fechaFin.Month.ToString("D2") + "-" + fechaFin.Day.ToString("D2");

            return View(headers);
        }

        public ActionResult CanceladosExpressRefresh(DateTime prmFechaIni, DateTime prmFechaFin, string sel_tipo)
        {
            if (HttpContext.Session["Usuario_ID"] == null)
            {
                Session.Clear();   // Elimina todos los valores de la sesión
                Session.Abandon(); // Finaliza la sesión actual

                Response.Redirect(Url.Action("LogIn", "Home"));
            }

            DateTime fechaIni = new DateTime();
            DateTime fechaFin = new DateTime();

            if (prmFechaIni != null && prmFechaFin != null)
            {
                fechaFin = Convert.ToDateTime(prmFechaFin).Date.AddHours(23).AddMinutes(59);
                fechaIni = Convert.ToDateTime(prmFechaIni).Date;
            }
            else
            {
                fechaFin = DateTime.Today.Date.AddHours(23).AddMinutes(59); ;
                fechaIni = fechaFin;
            }


            // Relacionar tipo 
            sel_tipo = String.IsNullOrEmpty(sel_tipo) ? "all" : sel_tipo;
            var sel_tipo_array = sel_tipo.Split(',');
            var temp = new List<string>();
            var estatus = string.Empty;

            foreach (var a in sel_tipo_array)
            {
                if (a.Contains("all"))
                {
                    temp.Add("PRE-PICKUP");
                    temp.Add("POST-PICKUP");
                }
                else
                {
                    temp.Add(a);
                }
            }

            List<ViewModelOrdenesCanceladas> headers = new List<ViewModelOrdenesCanceladas>();
            List<ViewModelOrdenesCanceladas> headers_sf = new List<ViewModelOrdenesCanceladas>();
            using (var db = new iRouteEntities())
            {
                //pedidosPost = db.PedidoHeader.Where(w => w.status_id == 9 && (w.last_update >= fechaIni && w.last_update <= fechaFin) || w.status_id == 10 && w.last_update >= fechaIni && w.last_update <= fechaFin).ToList();

                var estatusId = new string[] { "9", "12", "7", "10" };
                headers_sf = (from t1 in db.PedidoHeader.Where(w => estatusId.Contains(w.status_id.ToString()) && (w.create_date >= fechaIni && w.create_date <= fechaFin))
                              from t2 in db.HistoricoEstatusRappi.Where(w => t1.no_pedido == w.no_pedido && w.estatus_rappi == "9").DefaultIfEmpty()
                              from t3 in db.LogCancelacion.Where(o => t1.no_pedido == o.no_pedido && o.motivo != "Cancelacion total por tienda").OrderByDescending(o => o.fecha).Take(1).DefaultIfEmpty()
                              from t4 in db.EstatusPedido.Where(o => o.id == t1.status_id)
                              select new ViewModelOrdenesCanceladas
                              {
                                  Orden = t1.no_pedido,
                                  FechaCreacion = t1.create_date,
                                  Tipo = (
                                       t2.estatus_rappi == null ? "PRE-PICKUP" :
                                       t2.estatus_rappi != null ? "POST-PICKUP" : ""
                                  ),
                                  FechaCancelacion = t3.fecha,
                                  Motivo = t3.motivo,
                                  Estatus = t4.descripcion,
                                  EstatusId = t1.status_id,
                                  FechaAceptado = t1.acepted_date,
                                  FechaRecolectada = t2.create_date
                              }).ToList();

                // Filtrar por tipo de cancelacion: pre o post pickup.
                headers = headers_sf.Where(w => temp.Contains(w.Tipo)).ToList();

                // Agregar motivo a ordenes sin motivo de cancelación.
                foreach (var item in headers)
                {
                    if (String.IsNullOrEmpty(item.Motivo) == true)
                    {
                        var log = db.LogCancelacion.Where(o => item.Orden == o.no_pedido).OrderByDescending(o => o.fecha).FirstOrDefault();
                        if (log != null)
                        {
                            item.FechaCancelacion = log.fecha;
                            item.Motivo = log.motivo;
                        }
                    }
                }

                //foreach (var reg in result)
                //{
                //    HistoricoEstatusRappi historico = new HistoricoEstatusRappi();

                //    historico = db.HistoricoEstatusRappi.Where(w => w.no_pedido == reg.no_pedido && w.estatus_rappi == "9").FirstOrDefault();

                //    if (historico != null)
                //    {
                //        ViewModelOrdenesDistancia header = new ViewModelOrdenesDistancia();
                //        ExternalDestination external = new ExternalDestination();
                //        external = db.ExternalDestination.Where(w => w.no_pedido == reg.no_pedido).FirstOrDefault();
                //        header.Orden = reg.no_pedido;
                //        header.Tienda_ID = reg.id_tienda_origen;
                //        if (reg.id_tienda_origen != 0 || reg.id_tienda_origen != null)
                //            header.TiendaAsignada = header.Tienda_ID + " - " + db.Tienda.Where(w => w.store_code == reg.id_tienda_origen).Select(s => s.description).FirstOrDefault();
                //        else
                //            header.TiendaAsignada = "No tiene Tienda asignada";
                //        header.Piezas = reg.cantidad_articulos;
                //        DateTime vlFechaComprada = (DateTime)external.fecha_creacion;
                //        header.FechaComprada = vlFechaComprada;
                //        header.FechaAceptado = reg.acepted_date;
                //        header.FechaRecolectada = db.HistoricoEstatusRappi.Where(w => w.no_pedido == header.Orden && w.estatus_rappi == "9").Select(s => s.create_date).FirstOrDefault();
                //        DateTime vltiempo = new DateTime();
                //        vltiempo = Convert.ToDateTime(db.HistoricoEstatusRappi.Where(w => w.no_pedido == header.Orden && (w.estatus_rappi == "14" || w.estatus_rappi == "17")).Select(s => s.create_date).FirstOrDefault());
                //        TimeSpan spam = Convert.ToDateTime(header.FechaEntrega).Subtract(vltiempo);
                //        header.Tiempo = Convert.ToInt32(spam.TotalMinutes);
                //        header.FechaEntrega = vltiempo;
                //        header.Distancia = Math.Round(decimal.Parse(reg.distancia, CultureInfo.InvariantCulture), 2);
                //        header.Motivo = db.LogCancelacion.Where(w => w.no_pedido == header.Orden).Select(s => s.motivo).ToList().LastOrDefault();
                //        if (reg.id_tienda_origen != 0 && reg.id_tienda_origen != null)
                //        {
                //            using (var merch = new me_xpr_01Entities())
                //            {
                //                string vlstorecode = Convert.ToInt32(reg.id_tienda_origen).ToString("D4");

                //                ATARI_LOCATION_REGION_ZONE_V region_zona = new ATARI_LOCATION_REGION_ZONE_V();
                //                region_zona = merch.ATARI_LOCATION_REGION_ZONE_V.Where(w => w.location_code == vlstorecode).FirstOrDefault();
                //                header.Region = region_zona.Region;
                //                header.Zona = region_zona.Zona;
                //            }
                //        }
                //        ViewBag.Status_ID = reg.status_id;
                //        headers.Add(header);
                //    }
                //}
            }

            ViewBag.FechaIni = "" + fechaIni.Year.ToString() + "-" + fechaIni.Month.ToString("D2") + "-" + fechaIni.Day.ToString("D2");
            ViewBag.FechaFin = "" + fechaFin.Year.ToString() + "-" + fechaFin.Month.ToString("D2") + "-" + fechaFin.Day.ToString("D2");

            return View(headers);
        }

        public ActionResult ReporteUTF()
        {
            DateTime fechaIni = new DateTime();
            DateTime fechaFin = new DateTime();

            if (vgFechaIni2.Date.ToString("d") != "01/01/0001" && vgFechaIni2 != null)
            {
                fechaFin = DateTime.Today;
                fechaIni = DateTime.Today;
            }
            else
            {
                fechaFin = DateTime.Today;
                fechaIni = DateTime.Today;
            }


            List<SP_ReporteUTF_Result> result = new List<SP_ReporteUTF_Result>();
            try
            {
                using (var db = new iRouteEntities())
                {
                    result = db.SP_ReporteUTF(fechaIni, fechaFin).ToList();
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            ViewBag.FechaIni = "" + fechaIni.Year.ToString() + "-" + fechaIni.Month.ToString("D2") + "-" + fechaIni.Day.ToString("D2");
            ViewBag.FechaFin = "" + fechaFin.Year.ToString() + "-" + fechaFin.Month.ToString("D2") + "-" + fechaFin.Day.ToString("D2");


            return View(result);
        }

        public ActionResult ReporteUTFRefresh(DateTime prmFechaIni, DateTime prmFechaFin)
        {
            DateTime fechaIni = new DateTime();
            DateTime fechaFin = new DateTime();
            if (prmFechaIni != null && prmFechaFin != null)
            {
                fechaFin = Convert.ToDateTime(prmFechaFin).Date;
                fechaIni = Convert.ToDateTime(prmFechaIni).Date;
            }
            else
            {
                fechaFin = DateTime.Today;
                fechaIni = fechaFin;
            }
            List<SP_ReporteUTF_Result> result = new List<SP_ReporteUTF_Result>();

            try
            {
                using (var db = new iRouteEntities())
                {
                    result = db.SP_ReporteUTF(fechaIni, fechaFin).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return View(result);
        }

        public ActionResult OrdenesUTF(DateTime prmFechaIni, DateTime prmFechaFin)
        {
            DateTime fechaIni = new DateTime();
            DateTime fechaFin = new DateTime();
            if (prmFechaIni != null && prmFechaFin != null)
            {
                fechaFin = Convert.ToDateTime(prmFechaFin).Date;
                fechaIni = Convert.ToDateTime(prmFechaIni).Date;
            }
            else
            {
                if (vgFechaIni2.Date.ToString("d") != "01/01/0001" && vgFechaIni2 != null)
                {
                    fechaFin = DateTime.Today;
                    fechaIni = DateTime.Today;
                }
                else
                {
                    fechaFin = DateTime.Today;
                    fechaIni = fechaFin;
                }

            }

            List<SP_ReporteUTF_Ordenes_Result> list = new List<SP_ReporteUTF_Ordenes_Result>();
            List<VMReporteUTF> model = new List<VMReporteUTF>();

            using (var db = new EOMNotifyEntities())
            {
                list = db.SP_ReporteUTF_Ordenes(fechaIni, fechaFin).ToList();
            }

            using (var db = new iRouteEntities())
            {
                foreach (var item in list)
                {
                    VMReporteUTF reg = new VMReporteUTF();

                    int vlStoreCode = Convert.ToInt32(item.affiliate_externalid);

                    reg.fecha_compra = (DateTime)item.FechaCompra;
                    reg.orden = item.orden_number;
                    reg.metodo_compra = item.MetodoCompra;
                    reg.tienda_vende = db.Tienda.Where(w => w.store_code == vlStoreCode).Select(s => s.description).FirstOrDefault();
                    reg.order_type = item.order_type;
                    reg.total = Math.Round((decimal)item.order_total, 2);

                    model.Add(reg);
                }
            }


            return View(model);
        }

        public ActionResult ProductosUTF(DateTime prmFechaIni, DateTime prmFechaFin)
        {
            DateTime fechaIni = new DateTime();
            DateTime fechaFin = new DateTime();
            if (prmFechaIni != null && prmFechaFin != null)
            {
                fechaFin = Convert.ToDateTime(prmFechaFin).Date;
                fechaIni = Convert.ToDateTime(prmFechaIni).Date;
            }
            else
            {
                if (vgFechaIni2.Date.ToString("d") != "01/01/0001" && vgFechaIni2 != null)
                {
                    fechaFin = vgFechaFin2;
                    fechaIni = vgFechaIni2;
                }
                else
                {
                    fechaFin = DateTime.Today.AddDays(1);
                    fechaIni = fechaFin.AddDays(-1);
                }

            }

            try
            {
                // Obtener los resultados de la consulta desde el stored procedure
                List<SP_ReporteUTF_Productos_Result> list = new List<SP_ReporteUTF_Productos_Result>();

                // Ejecuatamos el stored procedure para obtener los productos
                using (var db = new EOMNotifyEntities())
                {
                    list = db.SP_ReporteUTF_Productos(fechaIni, fechaFin).ToList();
                }

                // Crear una lista para mapear los resultados a VMReporteUTF
                List<VMReporteUTF> model = new List<VMReporteUTF>();

                // Usamos iRouteEntities para obtener descripciones y precios
                using (var db = new iRouteEntities())
                {
                    foreach (var item in list)
                    {
                        VMReporteUTF reg = new VMReporteUTF();

                        // Recuperamos la información del producto y tienda
                        int vlStoreCode = Convert.ToInt32(item.TiendaVende);
                        reg.sku = item.sku;

                        // Obtener descripción del producto
                        reg.desctription = db.Producto
                            .Where(w => w.sku == item.sku)
                            .Select(s => s.description)
                            .FirstOrDefault();

                        reg.item_precio = (decimal)item.item_price;
                        reg.fecha_compra = (DateTime)item.FechaCompra;
                        reg.cantidad = (int)item.quantity;
                        reg.orden = item.orden_number;
                        reg.metodo_compra = item.MetodoCompra;

                        // Obtener descripción de la tienda
                        reg.tienda_vende = db.Tienda
                            .Where(w => w.store_code == vlStoreCode)
                            .Select(s => s.description)
                            .FirstOrDefault();

                        // Calcular el total como cantidad * precio
                        reg.total = reg.cantidad * reg.item_precio;

                        model.Add(reg);
                    }
                }

                // Retornamos la vista con el modelo que contiene los productos
                return View(model);
            }
            catch (Exception ex)
            {
                // Manejo de errores
                throw new Exception("Error al procesar la consulta: " + ex.Message);
            }

            //try
            //{
            //    List<SP_ReporteUTF_Productos_Result> result = new List<SP_ReporteUTF_Productos_Result>();
            //    try
            //    {
            //        using (var db = new EOMNotifyEntities())
            //        {
            //            result = db.SP_ReporteUTF_Productos(fechaIni, fechaFin).ToList();
            //        }

            //    }
            //    catch (Exception ex)
            //    {
            //        throw new Exception(ex.Message);
            //    }

            //    List<SP_ReporteUTF_Productos_Result> list = new List<SP_ReporteUTF_Productos_Result>();
            //    List<VMReporteUTF> model = new List<VMReporteUTF>();

            //    using (var db = new EOMNotifyEntities())
            //    {
            //        list = db.SP_ReporteUTF_Productos(fechaIni, fechaFin).ToList();
            //    }

            //    using (var db = new iRouteEntities())
            //    {
            //        VMReporteUTF reg = new VMReporteUTF();
            //        foreach (var item in list)
            //        {
            //            int vlStoreCode = Convert.ToInt32(item.TiendaVende);
            //            reg.sku = item.sku;
            //            reg.desctription = db.Producto.Where(w => w.sku == item.sku).Select(s => s.description).FirstOrDefault();
            //            reg.item_precio = (decimal)item.item_price;
            //            reg.fecha_compra = (DateTime)item.FechaCompra;
            //            reg.cantidad = (Int32)item.quantity;
            //            reg.orden = item.orden_number;
            //            reg.metodo_compra = item.MetodoCompra;
            //            reg.tienda_vende = db.Tienda.Where(w => w.store_code == vlStoreCode).Select(s => s.description).FirstOrDefault();
            //            reg.total = Math.Round((decimal)item.order_total, 2);

            //            model.Add(reg);
            //        }
            //    }
            //    return View(model);
            //}
            //catch (Exception ex)
            //{
            //    throw new Exception(ex.Message);
            //}

        }

        public int GuardarXML_OUT_PickUp(string xml, string filename)
        {
            //string pathLocal = @"C://GNCMexico/EOM OUT PickUp/";
            int minutosSession = 10;

            DateTime date = new DateTime();
            DateTime date1 = date.AddMinutes(minutosSession);
            //SftpClient client = new SftpClient(Settings.Default.host, 22, Settings.Default.usuario, Settings.Default.pass);
            //client.Connect();

            return 1;
        }

        public void ExportarReasignadosExcel(DateTime prmFechaIni, DateTime prmFechaFin)
        {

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

            try
            {
                System.Data.DataTable dt = new System.Data.DataTable();
                dt.Columns.Add("Orden", typeof(string));
                dt.Columns.Add("Piezas", typeof(int));
                dt.Columns.Add("FechaComprado", typeof(DateTime));
                dt.Columns.Add("ReasignadaID", typeof(int));
                dt.Columns.Add("ReasignadaNombre", typeof(string));
                dt.Columns.Add("TiendaShippingId", typeof(string));
                dt.Columns.Add("Motivo", typeof(string));

                List<LogEstatusTienda> log = new List<LogEstatusTienda>();
                List<LogEventosRappi> rappilog = new List<LogEventosRappi>();
                List<ViewModelReasignadasOmni> viewmodel = new List<ViewModelReasignadasOmni>();
                var eom = new EOMNotifyEntities();

                using (var db = new iRouteEntities())
                {
                    log = db.LogEstatusTienda.Where(w => (w.fecha >= fechaIni && w.fecha <= fechaFin)).ToList();

                    foreach (var l in log)
                    {
                        ViewModelReasignadasOmni reg = new ViewModelReasignadasOmni();
                        PedidoHeader pedido = new PedidoHeader();
                        pedido = db.PedidoHeader.Where(w => w.no_pedido == l.no_pedido).FirstOrDefault();
                        ExternalDestination external = db.ExternalDestination.Where(w => w.no_pedido == l.no_pedido).FirstOrDefault();


                        reg.Orden = l.no_pedido;
                        reg.ReasignadaID = l.store_no;
                        if (l.store_no != null && l.store_no != 0)
                            reg.ReasignadaNombre = reg.ReasignadaID + " - " + db.Tienda.Where(w => w.store_code == l.store_no).Select(s => s.description).FirstOrDefault().ToString() + " - " + l.detalle;
                        else
                            reg.ReasignadaNombre = l.detalle;
                        reg.Motivo = l.motivo;
                        if (external != null)
                        {
                            DateTime vlFechaComprada = (DateTime)external.fecha_creacion;
                            reg.FechaComprado = vlFechaComprada;
                        }
                        reg.Piezas = pedido.cantidad_articulos;

                        //reg.TiendaShippingId = eom.EOMNotification_Header.Where(w => w.orden_number == pedido.no_pedido).Select(s => s.affiliate_externalid).FirstOrDefault();
                        int vltiendaShipping = Convert.ToInt32(eom.EOMNotification_Detail.Where(w => w.order_number == reg.Orden && w.item_status_description == "Fulfilled").Select(s => s.supplier_name).FirstOrDefault());
                        if (vltiendaShipping != 0)
                            reg.TiendaShippingId = vltiendaShipping.ToString() + " - " + db.Tienda.Where(w => w.store_code == vltiendaShipping).Select(s => s.description).FirstOrDefault().ToString();
                        else
                            reg.TiendaShippingId = "";

                        if (pedido.status_id == 8)
                            viewmodel.Add(reg);
                    }

                    rappilog = db.LogEventosRappi.Where(w => w.execution_date >= fechaIni && w.execution_date <= fechaFin).ToList();

                    foreach (var rapp in rappilog)
                    {
                        if (rapp.no_pedido != null)
                        {
                            ViewModelReasignadasOmni reg = new ViewModelReasignadasOmni();
                            PedidoHeader pedido = new PedidoHeader();
                            pedido = db.PedidoHeader.Where(w => w.no_pedido == rapp.no_pedido).FirstOrDefault();
                            ExternalDestination external = db.ExternalDestination.Where(w => w.no_pedido == rapp.no_pedido).FirstOrDefault();

                            reg.Orden = rapp.no_pedido;
                            reg.ReasignadaNombre = "Error en el servicio de Rappi";
                            reg.Motivo = rapp.service_response;
                            if (external != null)
                            {
                                DateTime vlFechaComprada = (DateTime)external.fecha_creacion;
                                reg.FechaComprado = vlFechaComprada;
                            }

                            reg.Piezas = pedido.cantidad_articulos;

                            //reg.TiendaShippingId = eom.EOMNotification_Header.Where(w => w.orden_number == pedido.no_pedido).Select(s => s.affiliate_externalid).FirstOrDefault();
                            int vltiendaShipping = Convert.ToInt32(eom.EOMNotification_Detail.Where(w => w.order_number == reg.Orden && w.item_status_description == "Fulfilled").Select(s => s.supplier_name).FirstOrDefault());
                            if (vltiendaShipping != 0)
                                reg.TiendaShippingId = vltiendaShipping.ToString() + " - " + db.Tienda.Where(w => w.store_code == vltiendaShipping).Select(s => s.description).FirstOrDefault().ToString();
                            else
                                reg.TiendaShippingId = "";

                            if (pedido.status_id == 8)
                                viewmodel.Add(reg);
                        }
                    }

                    string vlno_pedidoCiclo = "";
                    for (int i = 0; i < viewmodel.Count(); i++)
                    {
                        if (i != 0)
                        {
                            if (vlno_pedidoCiclo == viewmodel[i].Orden)
                            {
                                viewmodel[i].Orden = "";
                                viewmodel[i].Piezas = null;
                            }
                            else
                            {
                                vlno_pedidoCiclo = viewmodel[i].Orden;
                            }
                        }
                        else
                        {
                            vlno_pedidoCiclo = viewmodel[i].Orden;
                        }
                    }
                }

                foreach (var item in viewmodel)
                {
                    DataRow dr = dt.NewRow();
                    dr["Orden"] = item.Orden;
                    if (item.Piezas != null)
                        dr["Piezas"] = item.Piezas;
                    dr["FechaComprado"] = item.FechaComprado;
                    if (item.ReasignadaID != null)
                        dr["ReasignadaID"] = item.ReasignadaID;
                    else
                        dr["ReasignadaID"] = 0;
                    dr["ReasignadaNombre"] = item.ReasignadaNombre;
                    dr["TiendaShippingId"] = item.TiendaShippingId;
                    dr["Motivo"] = item.Motivo;

                    dt.Rows.Add(dr);
                }

                string filename = "PedidosReasignadosOmni.xlsx";

                var wb = new XLWorkbook();

                wb.AddWorksheet("ReasignadosOmni");
                wb.Worksheet("ReasignadosOmni").Cell(1, 1).InsertTable(dt);
                wb.SaveAs(@"C:\Descargas\" + filename);

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public ActionResult DetallePedidosShipping(string no_pedido)
        {
            ViewModelPedidoDetallado detalle = new ViewModelPedidoDetallado();
            List<PedidoDetail> pedidoDetails = new List<PedidoDetail>();
            List<HistoricoEstatusRappi> estatusRappis = new List<HistoricoEstatusRappi>();
            detalle.detalle = new List<ViewModelDetalle>();
            var dbdatalake = new EOMNotifyEntities();
            List<SeguimientoRappi> seguimientos = new List<SeguimientoRappi>();

            Tienda tienda = new Tienda();
            using (var db = new iRouteEntities())
            {
                PedidoHeader pedido = new PedidoHeader();

                pedido = db.PedidoHeader.Where(W => W.no_pedido == no_pedido).FirstOrDefault();
                ViewBag.Url = pedido.tracking_url;
                detalle.no_pedido = no_pedido;

                detalle.externalDestination = db.ExternalDestination.Where(w => w.no_pedido == pedido.no_pedido).FirstOrDefault();
                List<GetStoreDistanceList_Result> gettiendas = new List<GetStoreDistanceList_Result>();
                gettiendas = db.GetStoreDistanceList(detalle.externalDestination.latitud, detalle.externalDestination.longitud, "").ToList();
                if (pedido.id_tienda_origen == 0 || pedido.id_tienda_origen == null)
                {
                    var vlTiendaShipping = Convert.ToInt32(dbdatalake.EOMNotification_Detail.Where(w => w.order_number == no_pedido && w.item_status_description == "Fulfilled").Select(s => s.supplier_name).FirstOrDefault());
                    if (vlTiendaShipping != 0)
                    {
                        detalle.tienda = db.Tienda.Where(w => w.store_code == vlTiendaShipping).FirstOrDefault();
                        ViewBag.TieneTienda = 1;
                    }
                    else
                    {
                        Tienda vltienda = new Tienda();
                        vltienda.store_code = 0;
                        vltienda.description = "";
                        vltienda.latitude = 0;
                        vltienda.longitude = 0;
                        detalle.tienda = vltienda;
                        ViewBag.TieneTienda = 0;
                    }

                }
                else
                {
                    detalle.tienda = db.Tienda.Where(w => w.store_code == pedido.id_tienda_origen).FirstOrDefault();
                    foreach (var d in gettiendas)
                    {
                        if (d.store_code == detalle.tienda.store_code)
                            detalle.Distancia = Math.Round((double)d.distance, 2);
                    }
                }

                if (pedido.id_tienda_origen == null)
                    pedido.id_tienda_origen = 0;
                ViewBag.Tienda_ID = pedido.id_tienda_origen;

                pedidoDetails = db.PedidoDetail.Where(w => w.no_pedido == pedido.no_pedido).ToList();
                foreach (var item in pedidoDetails)
                {
                    ViewModelDetalle product = new ViewModelDetalle();

                    product.sku = item.sku;
                    product.Descripcion = db.Producto.Where(w => w.sku == item.sku).Select(s => s.description).FirstOrDefault();
                    product.cantidad = item.cantidad;

                    detalle.detalle.Add(product);
                }

                estatusRappis = db.HistoricoEstatusRappi.Where(w => w.no_pedido == no_pedido).ToList();

                foreach (var reg in estatusRappis)
                {
                    var estatusrappiId = Convert.ToInt32(reg.estatus_rappi);
                    SeguimientoRappi seguimiento = new SeguimientoRappi()
                    {
                        Fecha = reg.create_date,
                        EstatusRappi = db.EstatusPedidoRappi.Where(w => w.id == estatusrappiId).Select(s => s.status_rappi).FirstOrDefault().ToString(),
                    };
                    seguimientos.Add(seguimiento);
                }

                List<LogEstatusTienda> log = new List<LogEstatusTienda>();

                log = db.LogEstatusTienda.Where(w => w.no_pedido == no_pedido).ToList();

                ViewBag.Seguimiento = seguimientos;
                ViewBag.LogEstatusTienda = log;
            }

            return View(detalle);
        }

        public ActionResult DetalleOrdenesRecuperadas(DateTime prmFechaIni, DateTime prmFechaFin)
        {
            DateTime fechaIni = new DateTime();
            DateTime fechaFin = new DateTime();

            if (prmFechaIni != null && prmFechaFin != null)
            {
                fechaFin = Convert.ToDateTime(prmFechaFin).Date;
                fechaIni = Convert.ToDateTime(prmFechaIni).Date;
            }
            else
            {
                if (vgFechaIni2.Date.ToString("d") != "01/01/0001" && vgFechaIni2 != null)
                {
                    fechaFin = DateTime.Today;
                    fechaIni = DateTime.Today;
                }
                else
                {
                    fechaFin = DateTime.Today;
                    fechaIni = fechaFin;
                }

            }

            // Pasar las fechas al ViewBag
            ViewBag.FechaIni = fechaIni.ToString("dd/MM/yyyy");
            ViewBag.FechaFin = fechaFin.ToString("dd/MM/yyyy");

            List<SP_ReporteUTF_OrdenesRecuperadas_Result> list = new List<SP_ReporteUTF_OrdenesRecuperadas_Result>();
            List<VMReporteUTF> model = new List<VMReporteUTF>();

            using (var db = new EOMNotifyEntities())
            {
                list = db.SP_ReporteUTF_OrdenesRecuperadas(fechaIni, fechaFin).ToList();
            }

            using (var db = new iRouteEntities())
            {
                foreach (var item in list)
                {
                    VMReporteUTF reg = new VMReporteUTF();

                    int vlStoreCode = Convert.ToInt32(item.affiliate_externalid);

                    reg.fecha_compra = (DateTime)item.FechaCompra;
                    reg.orden = item.orden_number;
                    reg.metodo_compra = item.MetodoCompra;
                    reg.tienda_vende = db.Tienda.Where(w => w.store_code == vlStoreCode).Select(s => s.description).FirstOrDefault();
                    reg.order_type = item.order_type;
                    reg.total = Math.Round((decimal)item.order_total, 2);

                    model.Add(reg);
                }
            }


            return View(model);
        }

        public ActionResult DetalleOrdenesCanceladas(DateTime prmFechaIni, DateTime prmFechaFin)
        {
            DateTime fechaIni = new DateTime();
            DateTime fechaFin = new DateTime();

            if (prmFechaIni != null && prmFechaFin != null)
            {
                fechaFin = Convert.ToDateTime(prmFechaFin).Date;
                fechaIni = Convert.ToDateTime(prmFechaIni).Date;
            }
            else
            {
                if (vgFechaIni2.Date.ToString("d") != "01/01/0001" && vgFechaIni2 != null)
                {
                    fechaFin = DateTime.Today;
                    fechaIni = DateTime.Today;
                }
                else
                {
                    fechaFin = DateTime.Today;
                    fechaIni = fechaFin;
                }

            }

            // Pasar las fechas al ViewBag
            ViewBag.FechaIni = fechaIni.ToString("dd/MM/yyyy");
            ViewBag.FechaFin = fechaFin.ToString("dd/MM/yyyy");

            List<SP_ReporteUTF_OrdenesCanceladas_Result> list = new List<SP_ReporteUTF_OrdenesCanceladas_Result>();
            List<VMReporteUTF> model = new List<VMReporteUTF>();

            using (var db = new EOMNotifyEntities())
            {
                list = db.SP_ReporteUTF_OrdenesCanceladas(fechaIni, fechaFin).ToList();
            }

            using (var db = new iRouteEntities())
            {
                foreach (var item in list)
                {
                    VMReporteUTF reg = new VMReporteUTF();

                    int vlStoreCode = Convert.ToInt32(item.affiliate_externalid);

                    reg.fecha_compra = (DateTime)item.FechaCompra;
                    reg.orden = item.orden_number;
                    reg.metodo_compra = item.MetodoCompra;
                    reg.tienda_vende = db.Tienda.Where(w => w.store_code == vlStoreCode).Select(s => s.description).FirstOrDefault();
                    reg.order_type = item.order_type;
                    reg.total = Math.Round((decimal)item.order_total, 2);

                    model.Add(reg);
                }
            }


            return View(model);
        }

        public ActionResult DetalleRecuperadasOrden(string No_pedido)
        {
            var detalle = new VMOrdRec { Productos = new List<VMdetprod>() };

            using (var dbiroute = new iRouteEntities())
            using (var iPick = new iPickEntities())
            using (var db = new EOMNotifyEntities())
            {
                // Obtener el pedido más reciente
                var pedido = db.EOMNotification_Header
                    .Where(w => w.orden_number == No_pedido)
                    .OrderByDescending(w => w.order_date)
                    .FirstOrDefault();

                if (pedido != null)
                {
                    detalle.No_pedido = No_pedido;
                    detalle.OrderStatus = pedido.OrderStatus;
                    detalle.Order_date = pedido.order_date;
                    detalle.Order_type = pedido.order_type;
                    detalle.Email = pedido.customer_email;
                    detalle.Nombres = pedido.customer_firstname;
                    detalle.Apellidos = pedido.customer_lastname;
                    detalle.Total = Convert.ToDecimal(pedido.order_total);

                    var productos = db.EOMNotification_Detail
                        .Where(w => w.order_number == No_pedido)
                        //.OrderByDescending(p => p.fecha_creacion)
                        .GroupBy(p => p.sku)
                        .Select(g => g.OrderByDescending(p => p.fecha_creacion).FirstOrDefault())
                        .ToList();

                    // Obtener todos los SKUs de los productos únicos
                    var skus = productos.Select(p => p.sku).ToList();


                    using (var dbProductos = new iRouteEntities())
                    {
                        var descripciones = dbProductos.Producto
                            .Where(p => skus.Contains(p.sku))
                            .ToDictionary(p => p.sku, p => p.description);

                        foreach (var producto in productos)
                        {
                            var prodVM = new VMdetprod
                            {
                                SKU = producto.sku,
                                Descripcion = descripciones.TryGetValue(producto.sku, out var desc) ? desc : "Sin descripción",
                                Estatus = producto.item_status_description,
                                Cantidad = producto.quantity,
                                Precio = Convert.ToDecimal(producto.item_price),
                                TotalProducto = Convert.ToDecimal(producto.item_total)
                            };

                            detalle.Productos.Add(prodVM);
                        }
                    }

                    return View(detalle);
                }
                // SI NO EXISTE EN EOM NOTIFY BUSCAR EN IROUTE
                var pedidoiRoute = dbiroute.PedidoHeader
                                    .Where(w => w.no_pedido == No_pedido)
                                    .OrderByDescending(w => w.create_date)
                                    .FirstOrDefault();

                if (pedidoiRoute != null)
                {
                    detalle.No_pedido = pedidoiRoute.no_pedido;

                    // Estatus
                    var estatusiRoute = dbiroute.EstatusPedido
                        .Where(w => w.id == pedidoiRoute.status_id)
                        .FirstOrDefault();
                    detalle.OrderStatus = estatusiRoute.descripcion;

                    detalle.Order_date = pedidoiRoute.create_date;
                    detalle.Order_type = "express";
                    detalle.Total = pedidoiRoute.total_pedido ?? 0;

                    // Datos de cliente
                    var cliente = dbiroute.ExternalDestination
                        .Where(w => w.no_pedido == No_pedido)
                        .OrderByDescending(w => w.fecha_creacion)
                        .FirstOrDefault();
                    if (cliente != null)
                    {
                        detalle.Email = cliente.email;
                        detalle.Nombres = cliente.nombre;
                        detalle.Apellidos = cliente.apellido;
                    }
                    else
                    {
                        detalle.Email = "No disponible";
                        detalle.Nombres = "No";
                        detalle.Apellidos = "disponible";
                    }

                    // Productos
                    var productos = dbiroute.PedidoDetail
                        .Where(w => w.no_pedido == No_pedido)
                        .ToList();
                    var skus = productos.Select(p => p.sku).ToList();
                    var descripciones = dbiroute.Producto
                        .Where(p => skus.Contains(p.sku))
                        .ToDictionary(p => p.sku, p => p.description);

                    foreach (var p in productos)
                    {
                        var cantidad = p.cantidad ?? 0;
                        var precio = Convert.ToDecimal(p.precio ?? 0);

                        detalle.Productos.Add(new VMdetprod
                        {
                            SKU = p.sku,
                            Descripcion = descripciones.TryGetValue(p.sku, out var desc)
                                ? desc
                                : "Sin descripción",
                            Estatus = estatusiRoute.descripcion,
                            Cantidad = cantidad,
                            Precio = precio,
                            TotalProducto = precio * cantidad
                        });
                    }

                    return View(detalle);
                }
                // SI NO EXISTE EN EOM NOTIFY NI IROUTE BUSCAR EN IPICK
                var pedidoiPick = iPick.SupplyOrder
                    .Where(w =>
                        w.ExternalOrderId == No_pedido ||
                        w.ExternalOrderId.EndsWith("|" + No_pedido)
                    )
                    .OrderByDescending(w => w.CreatedDate)
                    .FirstOrDefault();

                if (pedidoiPick != null)
                {
                    detalle.No_pedido = No_pedido;

                    // Estatus
                    var estatusiPick = iPick.EstatusGNC
                        .Where(w => w.Id == pedidoiPick.StatusId)
                        .FirstOrDefault();
                    detalle.OrderStatus = estatusiPick.estatus_gnc;

                    detalle.Order_date = pedidoiPick.CreatedDate;
                    detalle.Order_type = "shipping";

                    // Total
                    var totaliPick = iPick.SuppliedSheet
                       .Where(w => w.RequestId == pedidoiPick.RequestId)
                       .OrderByDescending(w => w.OrderDate)
                       .FirstOrDefault();
                    detalle.Total = totaliPick.Total ?? 0;

                    // Datos de cliente
                    var cliente = iPick.ExternalDestination
                        .Where(w => w.SupplyOrder.Id == pedidoiPick.Id)
                        .OrderByDescending(w => w.CreatedDate)
                        .FirstOrDefault();

                    if (cliente != null)
                    {
                        detalle.Email = cliente.ExternalId;
                        detalle.Nombres = cliente.Name;
                        detalle.Apellidos = cliente.Phone;
                    }
                    else
                    {
                        detalle.Email = "No disponible";
                        detalle.Nombres = "No disponible";
                        detalle.Apellidos = "No disponible";
                    }

                    // Productos
                    var productos = iPick.SupplyOrderDetail
                        .Where(w => w.SupplyOrder.Id == pedidoiPick.Id)
                        .ToList();
                    var skus = productos.Select(p => p.SKU).ToList();
                    var descripciones = dbiroute.Producto
                        .Where(p => skus.Contains(p.sku))
                        .ToDictionary(p => p.sku, p => p.description);

                    foreach (var p in productos)
                    {
                        decimal precio = Convert.ToDecimal(p.Price ?? 0);
                        int cantidad = p.ToSendQtty;

                        detalle.Productos.Add(new VMdetprod
                        {
                            SKU = p.SKU,
                            Descripcion = descripciones.TryGetValue(p.SKU, out var desc)
                                ? desc
                                : "Sin descripción",
                            Estatus = estatusiPick.estatus_gnc,
                            Cantidad = cantidad,
                            Precio = precio,
                            TotalProducto = precio * cantidad
                        });
                    }

                    return View(detalle);
                }
                detalle.No_pedido = "Pedido no encontrado";
                return View(detalle);
            }
        }

        public ActionResult DetalleAlternoOrden(string No_pedido)
        {
            var detalle = new VMOrdRec { Productos = new List<VMdetprod>() };

            using (var db = new iRouteEntities())
            {
                var pedido = db.PedidoHeader_Alterno
                    .Where(w => w.no_pedido == No_pedido)
                    .OrderByDescending(w => w.create_date)
                    .FirstOrDefault();

                if (pedido == null)
                {
                    detalle.No_pedido = "Pedido no encontrado";
                    return View(detalle);
                }

                detalle.No_pedido = pedido.no_pedido;
                detalle.OrderStatus = "En espera de conversión a express";
                detalle.Order_date = pedido.create_date;
                detalle.Order_type = "Shipping";
                detalle.Total = pedido.total_pedido ?? 0;

                var pedidoEDA = db.ExternalDestination_Alterno
                                    .Where(w => w.no_pedido == No_pedido)
                                    .OrderByDescending(w => w.fecha_creacion)
                                    .FirstOrDefault();

                if (pedidoEDA != null)
                {
                    detalle.Email = pedidoEDA.email;
                    detalle.Nombres = pedidoEDA.nombre;
                    detalle.Apellidos = pedidoEDA.apellido;
                }
                else
                {
                    detalle.Email = "No disponible";
                    detalle.Nombres = "No";
                    detalle.Apellidos = "disponible";
                }

                // Productos
                var productos = db.PedidoDetail_Alterno
                    .Where(w => w.no_pedido == No_pedido)
                    .ToList();

                var skus = productos.Select(p => p.sku).ToList();

                var descripciones = db.Producto
                    .Where(p => skus.Contains(p.sku))
                    .ToDictionary(p => p.sku, p => p.description);

                foreach (var p in productos)
                {
                    detalle.Productos.Add(new VMdetprod
                    {
                        SKU = p.sku,
                        Descripcion = descripciones.TryGetValue(p.sku, out var desc) ? desc : "Sin descripción",
                        Cantidad = p.cantidad ?? 0,
                        Estatus = "En espera de conversión",
                        Precio = Convert.ToDecimal(p.precio ?? 0),
                        TotalProducto = Convert.ToDecimal(p.impuesto ?? 0)
                    });
                }

                return View(detalle);
            }
        }

        public ActionResult DetalleCanceladasOrden(string No_pedido)
        {
            // Crea el ViewModel para almacenar el número de pedido
            VMOrdRec detalle = new VMOrdRec();

            using (var db = new EOMNotifyEntities())
            {
                EOMNotification_Header pedido = new EOMNotification_Header();
                EOMNotification_Detail productos = new EOMNotification_Detail();

                pedido = db.EOMNotification_Header.Where(W => W.orden_number == No_pedido).FirstOrDefault();
                productos = db.EOMNotification_Detail.Where(W => W.order_number == No_pedido).FirstOrDefault();

                if (pedido != null)
                {
                    detalle.No_pedido = No_pedido;
                    detalle.OrderStatus = pedido.OrderStatus;
                    detalle.Order_date = pedido.order_date;
                }
                else
                {
                    detalle.No_pedido = "Pedido no encontrado"; // Si no se encuentra, muestra un mensaje alternativo
                }

            }

            return View(detalle);
        }

        public ActionResult GraficaPastel()
        {
            return View();
        }

        public ActionResult SLADashboard()
        {
            if (vgFechaIni.Date.ToString("d") != "01/01/0001" && vgFechaIni.Date != vgFechaFin.Date.AddDays(-1))
            {
                string parametros = "http://approeprs/ReportServer?%2FATARI%2FConsultas%2FReporte_Cumplimiento_Servicio_Entrega_Express";//       ";
                string vlFechaIni = vgFechaIni.Date.ToString("d");
                string vlFechaFin = vgFechaFin.Date.ToString("d");
                var vlsplit = vlFechaIni.Split('/');
                parametros += "&FechaIni=" + vlsplit[0] + "%2F" + vlsplit[1] + "%2F" + vlsplit[2] + "%2012%3A00%3A00%20a.m.";
                vlsplit = vlFechaFin.Split('/');
                parametros += "&FechaFin=" + vlsplit[0] + "%2F" + vlsplit[1] + "%2F" + vlsplit[2] + "%2011%3A59%3A00%20p.m.&rs%3AParameterLanguage=es-MX";
                ViewBag.url = parametros;
            }
            else
            {
                ViewBag.url = "http://approeprs/ReportServer/Pages/ReportViewer.aspx?/ATARI/Consultas/Reporte_Cumplimiento_Servicio_Entrega_Express";
            }

            return View();
        }

        public async Task<JsonResult> EnvioEmail(string no_pedido)
        {
            EmailModel model = new EmailModel();
            EmailService service = new EmailService();
            try
            {
                model.no_pedido = no_pedido;
                using (var db = new iRouteEntities())
                {
                    PedidoHeader header = new PedidoHeader();
                    ExternalDestination externalDestination = new ExternalDestination();
                    header = db.PedidoHeader.Where(w => w.no_pedido == no_pedido).FirstOrDefault();
                    externalDestination = db.ExternalDestination.Where(w => w.no_pedido == no_pedido).FirstOrDefault();
                    model.cliente = db.ExternalDestination.Where(w => w.no_pedido == no_pedido).Select(s => s.nombre).FirstOrDefault();
                    model.origen = db.Tienda.Where(w => w.store_code == header.id_tienda_origen).Select(s => s.description).FirstOrDefault();
                    model.destino = externalDestination.address1 + ", " + externalDestination.address2 + ", " + externalDestination.ciudad + ", " + externalDestination.estado;
                    model.startdate = DateTime.Now;
                    model.enddate = DateTime.Now.AddMinutes(15);
                    model.motivo = "Correo de test torre de control";
                }

                var email = await service.SendEmail(model);
                return Json("OK", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult DashboardTransito(DateTime? fechaIni, DateTime? fechaFin)
        {

            fechaFin = fechaFin ?? DateTime.Today.AddDays(1);
            fechaIni = fechaIni ?? fechaFin.Value.AddDays(-1);

            ViewBag.FechaActual = DateTime.Now.Date;
            ViewBag.Usuario_ID = HttpContext.Session["Usuario_ID"];

            List<Tienda> tiendas = new List<Tienda>();
            List<CarrierSLA> carriers = new List<CarrierSLA>();

            try
            {
                using (var db = new iRouteEntities())
                {
                    tiendas = db.Tienda.ToList();
                }

                using (var dbc = new iPickEntities())
                {
                    carriers = dbc.CarrierSLA.ToList();
                }

                ViewBag.FechaHoy = fechaFin?.ToString("yyyy-MM-dd");
                ViewBag.Tiendas = tiendas;
                ViewBag.Carriers = carriers;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return View();
        }

        [HttpPost]
        public async Task<JsonResult> GetDashboardTransitoData(DateTime? fechaIni, DateTime? fechaFin, List<int> tiendas, List<string> carriers)
        {
            try
            {
                fechaFin = fechaFin ?? DateTime.Today.AddDays(1);
                fechaIni = fechaIni ?? fechaFin.Value.AddDays(-1);

                var db = new iPickEntities();
                var db2 = new iRouteEntities();

                // Construcción de queries base (sin cambios)
                var baseQuery = @"
                    WITH UltimoTSC AS (
                        SELECT *
                        FROM (
                            SELECT *, ROW_NUMBER() OVER (PARTITION BY RequestId ORDER BY CreatedDate DESC) AS rn
                            FROM TrackShipmentCarrier
                        ) t
                        WHERE rn = 1
                    ),
                    UltimoTSDHL AS (
                        SELECT *
                        FROM (
                            SELECT *, ROW_NUMBER() OVER (PARTITION BY RequestId ORDER BY CretedDate DESC) AS rn
                            FROM TrackShipmentDHL
                        ) d
                        WHERE rn = 1
                    ),
                    ContadorOrdenes AS (
                        SELECT 
                            so.ExternalOrderId,
                            COUNT(*) AS total_registros
                        FROM SupplyOrder so
                        GROUP BY so.ExternalOrderId
                    ),
                    GuiasAgrupadas AS (
                        SELECT 
                            st.RequestId,
                            STRING_AGG(st.ShipmentIdentificationNumber, ', ') AS GuiasConcatenadas
                        FROM ShipmentTracking st
                        GROUP BY st.RequestId
                    ),
                    FechaGuia AS (
                        SELECT 
                            RequestId,
                            MIN(CreatedDate) AS ShipmentTracking_FechaGuia
                        FROM ShipmentTracking
                        GROUP BY RequestId
                    ),
                    MinCarrierRate AS (
                        SELECT *
                        FROM (
                            SELECT 
                                cr.*,
                                ROW_NUMBER() OVER (PARTITION BY cr.RequestId ORDER BY cr.Id ASC) AS rn
                            FROM CarrierRates cr
                        ) AS sub
                        WHERE rn = 1
                    ),
                    UnionResultados AS (
                    SELECT 
                        SUBSTRING(SO.ExternalOrderId, CHARINDEX('|', SO.ExternalOrderId) + 1, 100) AS NumeroOrden,
	                    so.RequestId AS SupplyOrder_RequestId,
	                    csla.carrier_name as CarrierSLA_carrier_name,
	                    sosc.ShortName as SupplyOrderStatusCatalog_Status,
	                        (
                            SELECT TOP 1 g.estatus_gnc
                            FROM RelServicioEstatusGNC rsg
                            JOIN EstatusGNC g ON g.Id = rsg.id_estatus_gnc
                            WHERE rsg.id_servicio = 1 AND (
                                rsg.id_estatus_servicio = rec2.EventCodeIPick
                                OR (rec2.EventCodeIPick IS NULL AND rsg.id_estatus_servicio = rec.EventCodeIPick)
                                OR (
                                    rec2.EventCodeIPick IS NULL AND rec.EventCodeIPick IS NULL 
                                    AND ga.GuiasConcatenadas IS NOT NULL 
                                    AND rsg.id_estatus_servicio = 'Guia generada'
                                )
                                OR (
                                    rec2.EventCodeIPick IS NULL AND rec.EventCodeIPick IS NULL 
                                    AND ga.GuiasConcatenadas IS NULL
                                    AND TRY_CAST(rsg.id_estatus_servicio AS INT) = so.StatusId
                                )
                            )
                            ORDER BY 
                                CASE 
                                    WHEN rsg.id_estatus_servicio = rec2.EventCodeIPick THEN 1
                                    WHEN rsg.id_estatus_servicio = rec.EventCodeIPick THEN 2
                                    WHEN rsg.id_estatus_servicio = 'Guia generada' THEN 3
                                    ELSE 4
                                END
                        ) AS StatusGNC_estatus_gnc,
                        CASE
                            WHEN CVC.nombreCanal IS NULL
                            THEN 'Método no identificado'
                            ELSE CVC.nombreCanal
                        END AS MetodoCompra,
	                    req.SourceId as Request_TiendaVende,
	                    req.OrderSourceId as Request_TiendaSurte,
                        ss.OrderDate as SupplyOrder_FechaCreacion,
	                    so.EndDateSupplied AS SupplyOrder_FechaSurtido,
	                    fg.ShipmentTracking_FechaGuia AS ShipmentTracking_FechaGuia,
	                    cr.ChargeType AS CarrierRates_TipoServicio,
	                    ga.GuiasConcatenadas as ShipmentTracking_ShipmentIdentificationNumber,
	                     -- 🔹 TrackShipment_FechaEvento = primer evento
                        COALESCE(
                            (
                                SELECT TOP 1 CreatedDate
                                FROM TrackShipmentCarrier
                                WHERE RequestId = so.RequestId
                                ORDER BY CreatedDate ASC
                            ),
                            (
                                SELECT TOP 1 CAST(EventItem_Date AS DATETIME) + CAST(EventItem_Time AS DATETIME)
                                FROM TrackShipmentDHL
                                WHERE RequestId = so.RequestId
                                ORDER BY CretedDate ASC
                            )
                        ) AS TrackShipment_FechaEvento,

                        -- 🔹 TrackShipment_CreatedDate = último evento
                        COALESCE(
                            (
                                SELECT TOP 1 CreatedDate
                                FROM TrackShipmentCarrier
                                WHERE RequestId = so.RequestId
                                ORDER BY CreatedDate DESC
                            ),
                            (
                                SELECT TOP 1 CAST(EventItem_Date AS DATETIME) + CAST(EventItem_Time AS DATETIME)
                                FROM TrackShipmentDHL
                                WHERE RequestId = so.RequestId
                                ORDER BY CretedDate DESC
                            )
                        ) AS TrackShipment_CreatedDate,
	                    COALESCE(rec.EventCodeIPick, rec2.EventCodeIPick) AS RelEventCode_EventCodeIPick
                    FROM SupplyOrder SO
                        LEFT JOIN Request req ON req.Id = so.RequestId
                        LEFT JOIN RequestStatusCatalog reqec ON reqec.Id = req.StatusId
                        LEFT JOIN EstatusGNC egnc ON egnc.Id = so.StatusId
                        LEFT JOIN RelServicioEstatusGNC rsegnc ON rsegnc.id = egnc.Id and id_servicio = 1
                        LEFT JOIN SupplyOrderStatusCatalog sosc ON so.StatusId = sosc.Id
                        LEFT JOIN SuppliedSheet ss ON ss.RequestId = so.RequestId
                        LEFT JOIN GuiasAgrupadas ga ON ga.RequestId = so.RequestId
                        -- Eliminado LEFT JOIN directo a ShipmentTracking para evitar duplicados
                        LEFT JOIN CarrierSLA csla ON csla.carrier_id = (
                            SELECT TOP 1 CarrierId 
                            FROM ShipmentTracking st2 
                            WHERE st2.RequestId = so.RequestId 
                            ORDER BY st2.CreatedDate DESC
                        ) AND csla.service_id = 1
                        LEFT JOIN UltimoTSC tsc ON tsc.RequestId = so.RequestId
                        LEFT JOIN UltimoTSDHL tsdhl ON tsdhl.RequestId = so.RequestId
                        LEFT JOIN RelEventCode rec ON rec.EventCode = tsc.EventCode
                        LEFT JOIN RelEventCode rec2 ON rec2.EventCode = tsdhl.EventCode
                        LEFT JOIN ContadorOrdenes contador_ordenes ON contador_ordenes.ExternalOrderId = so.ExternalOrderId
	                    LEFT JOIN FechaGuia fg ON fg.RequestId = so.RequestId
	                    LEFT JOIN MinCarrierRate cr ON cr.RequestId = so.RequestId
	                    LEFT JOIN [BDPROSCSQL01\MSSQLINTERNA].[iRoute].[dbo].[CanalVentaCatalogo] CVC ON CVC.id = ss.SalesChannel
                    WHERE 
                        so.OrderTypeId = 1 
                        AND (
                            (contador_ordenes.total_registros > 1 AND so.RequestQtty = so.SuppliedQtty)
                            OR contador_ordenes.total_registros = 1
                        )
                        AND CAST(ss.OrderDate AS DATE) BETWEEN @FechaIni AND @FechaFin
	                    )

                    SELECT *
                    FROM UnionResultados
                    WHERE TrackShipment_FechaEvento IS NOT NULL
                    AND StatusGNC_estatus_gnc IN ('Recolectada', 'Entregada')
                ";


                var baseQueryRappi = @"
                    WITH UltimoTrackRappi AS (
                        SELECT 
                            her.*,
                            ROW_NUMBER() OVER (PARTITION BY her.no_pedido ORDER BY her.create_date DESC) AS rn
                        FROM HistoricoEstatusRappi her
                    ),
                    PrimerTrackRappi AS (
                        SELECT 
                            her.*,
                            ROW_NUMBER() OVER (PARTITION BY her.no_pedido ORDER BY her.create_date ASC) AS rn
                        FROM HistoricoEstatusRappi her
                    ),
                    UltimoSurtidoRappi AS (
                        SELECT *,
                            ROW_NUMBER() OVER (PARTITION BY no_pedido ORDER BY create_date DESC) AS rn
                        FROM HistoricoEstatusRappi
                        WHERE estatus_rappi = 9
                    )
                    SELECT 
                        ph.no_pedido AS NumeroOrden,
                        ph.rappi_order_id AS RappiOrder_Id,
                        lm.description AS Carrier,
                        ep.descripcion AS EstatusOrden,
                        CASE
                            WHEN CVC.nombreCanal IS NULL
                            THEN 'Método no identificado'
                            ELSE CVC.nombreCanal
                        END AS MetodoCompra,
                        CAST(ph.externalAff_id AS VARCHAR) AS Tienda_Vende,
                        ph.id_tienda_origen AS Tienda_Surte,
                        ph.handshake_code AS No_Guia,
                        'Pedido Express' AS Tipo_Servicio,
                        ph.create_date AS FechaCreacion,
                        pt.create_date AS FechaCreacionGuia,
                        ot.create_date AS FechaSurtidoRappi,
                        ut.create_date AS FechaEntrega,
                        epr.status_rappi AS EstatusRappi
                    FROM PedidoHeader ph
                    LEFT JOIN (SELECT * FROM UltimoTrackRappi WHERE rn = 1) ut ON ph.no_pedido = ut.no_pedido
                    LEFT JOIN (SELECT * FROM UltimoSurtidoRappi WHERE rn = 1) ot ON ph.no_pedido = ot.no_pedido
                    LEFT JOIN (SELECT * FROM PrimerTrackRappi WHERE rn = 1) pt ON ph.no_pedido = pt.no_pedido
                    LEFT JOIN EstatusPedidoRappi epr ON ut.estatus_rappi = epr.id
                    LEFT JOIN EstatusPedido ep ON ep.id = ph.status_id
                    LEFT JOIN LastMiller lm ON lm.id = 1
                    LEFT JOIN [dbo].[CanalVentaCatalogo] CVC ON CVC.id = ph.sales_channel
                    WHERE ph.status_id IN (13,14)
                    and ph.last_update BETWEEN @FechaIni AND @FechaFin
                     ";

                // Funciones para construir condiciones
                Func<string, string> construirCondiciones = (extraCondition) =>
                {
                    var condiciones = "";
                    if (tiendas?.Any() == true)
                        condiciones += $" AND Request_TiendaVende IN ({string.Join(",", tiendas)})";

                    if (carriers?.Any() == true)
                        condiciones += $" AND CarrierSLA_carrier_name IN ({string.Join(",", carriers.Select(c => $"'{c.Replace("'", "''")}'"))})";

                    if (!string.IsNullOrEmpty(extraCondition))
                        condiciones += $" AND {extraCondition}";

                    return condiciones;
                };

                Func<string, string> construirCondicionesRappi = (extraConditionRappi) =>
                {
                    var condiciones = "";
                    if (tiendas?.Any() == true)
                        condiciones += $" AND ph.id_tienda_origen IN ({string.Join(",", tiendas)})";

                    if (carriers?.Any() == true)
                        condiciones += $" AND lm.description IN ({string.Join(",", carriers.Select(c => $"'{c.Replace("'", "''")}'"))})";

                    if (!string.IsNullOrEmpty(extraConditionRappi))
                        condiciones += $" AND {extraConditionRappi}";

                    return condiciones;
                };

                var queryPrincipal = baseQuery + construirCondiciones(null) + " ORDER BY SupplyOrder_FechaCreacion DESC";
                var queryPrincipalRappi = baseQueryRappi + construirCondicionesRappi(null) + " ORDER BY ph.last_update desc";

                // ⚡ Consultas en paralelo
                var ipickTask = db.Database.SqlQuery<DashboardTransitoViewModel>(
                    queryPrincipal,
                    new SqlParameter("@FechaIni", fechaIni),
                    new SqlParameter("@FechaFin", fechaFin)
                ).ToListAsync();

                var rappiTask = db2.Database.SqlQuery<DashboardTransitoRappiViewModel>(
                    queryPrincipalRappi,
                    new SqlParameter("@FechaIni", fechaIni),
                    new SqlParameter("@FechaFin", fechaFin)
                ).ToListAsync();

                await Task.WhenAll(ipickTask, rappiTask);

                var result = ipickTask.Result;
                var resultRappi = rappiTask.Result;

                // Unificación de resultados
                var unifiedList = result.Select(x => new DashboardTransitoUnionViewModel
                {
                    NumeroOrden = x.NumeroOrden,
                    Carrier = x.CarrierSLA_carrier_name,
                    FechaCreacion = x.SupplyOrder_FechaCreacion,
                    MetodoCompra = x.MetodoCompra,
                    /*Se cambian */
                    TiendaSurte = x.Request_TiendaVende?.ToString(),
                    /* las varibales */
                    TiendaVende = x.Request_TiendaSurte?.ToString(),
                    EstatusCarrier = x.TrackShipment_EventCode,
                    EventCodeIPick = x.RelEventCode_EventCodeIPick,
                    Guia = x.ShipmentTracking_ShipmentIdentificationNumber,
                    FechaRecoleccion = x.TrackShipment_FechaEvento,
                    FechaFinal = x.TrackShipment_CreatedDate,
                    TipoServicio = x.CarrierRates_TipoServicio,
                    FechaCreacionGuia = x.ShipmentTracking_FechaGuia
                }).ToList();

                unifiedList.AddRange(resultRappi.Select(x => new DashboardTransitoUnionViewModel
                {
                    NumeroOrden = x.NumeroOrden,
                    Carrier = x.Carrier,
                    FechaCreacion = x.FechaCreacion,
                    MetodoCompra = x.MetodoCompra,
                    TiendaVende = x.Tienda_Vende,
                    TiendaSurte = x.Tienda_Surte.ToString(),
                    EstatusCarrier = x.EstatusOrden,
                    EventCodeIPick = x.EstatusOrden,
                    Guia = x.No_Guia,
                    FechaRecoleccion = x.FechaSurtidoRappi,
                    FechaFinal = x.FechaEntrega,
                    TipoServicio = x.Tipo_Servicio,
                    FechaCreacionGuia = x.FechaCreacionGuia
                }));

                int totalCompletadasCarrier = result.Count(x => x.RelEventCode_EventCodeIPick == "Entregado a cliente") +
                                               resultRappi.Count(x => x.EstatusOrden == "Terminado");

                return Json(new
                {
                    total = unifiedList.Count,
                    totalCompletadas = totalCompletadasCarrier,
                    data = unifiedList
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Inventario()
        {
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> BuscarProductoAsync(string sku)
        {
            try
            {
                // Declaramos los resultados que vamos a retornar
                List<InventarioProducto> inventario = null;
                dynamic productoInfo = null;

                // Ejecutamos ambas tareas en paralelo
                var tareaInventario = Task.Run(() =>
                {
                    using (var db = new me_xpr_01Entities())
                    {
                        string query = @"

                        SELECT 
                            l.location_code,
                            l.location_name,
                            s.long_desc,
                            s.style_code,
                            SUM(CASE WHEN st.inventory_status_desc = 'Disponible' THEN ib.total_on_hand_units ELSE 0 END) AS DISPONIBLE,
                            SUM(CASE WHEN st.inventory_status_desc = 'Indisp: orden de cust reservados' THEN ib.total_on_hand_units ELSE 0 END) AS RESERVADO,
                            SUM(CASE WHEN st.inventory_status_desc = 'Indisp: discrepancia' THEN ib.total_on_hand_units ELSE 0 END) AS DISCREPANCIA,
                            SUM(CASE WHEN st.inventory_status_desc = 'Indisp: en tránsito' THEN ib.total_on_hand_units ELSE 0 END) AS EN_TRANSITO
                        FROM 
                            ib_inventory_total ib
                        INNER JOIN 
                            location l ON l.location_id = ib.location_id
                        INNER JOIN 
                            sku k ON k.sku_id = ib.sku_id
                        INNER JOIN 
                            style s ON s.style_id = k.style_id
                        INNER JOIN 
                            inventory_status st ON st.inventory_status_id = ib.inventory_status_id
                        INNER JOIN
	                        (
				            select p.product_id as SKU
				            from [BDPROSCSQL01\MSSQLINTERNA].[gnc_product_system].[dbo].[product] P
				            left join [BDPROSCSQL01\MSSQLINTERNA].[gnc_product_system].[dbo].[sale_channel_rel] SR on sr.product_id = p.product_id and sr.sale_channel_id = 3 --and sr.sale_channel_flag = 1 -- sale_channel_id: 2 = Mayoreo, 4 = MarketPlace 
				            left join style s on s.style_code = p.product_id
				            left join sku k on k.style_id = s.style_id
				            left join (
						            select *
						            from [BDPROSCSQL01\MSSQLINTERNA].[gnc_product_system].[dbo].substatus_rel ssr
						            inner join [BDPROSCSQL01\MSSQLINTERNA].[gnc_product_system].[dbo].item_sub_status iss 
						            on iss.item_sub_status_id = ssr.sub_status_id
						            ) as Subst on Subst.product_id  = p.product_id
				            where p.item_status_id = 1			
				            --and isnull(p.is_medicine_id,2) = 2
				            --and Subst.descripcion <> 'Reciente catalogación'
				            and Subst.item_sub_status_id not in (4) --4 Obseq , 7 Rec Cat	Ver.8
				            and isnull(p.cofepris_fraction_id,9) <> 1
				            and sr.sale_channel_flag = 1 
				            ) E on e.SKU = s.style_code
                        WHERE 
                            s.style_code = @p0
                        GROUP BY 
                            l.location_code, l.location_name, s.long_desc, s.style_code
                        ORDER BY 
                            l.location_code ASC, s.style_code ASC
                        ";

                        return db.Database.SqlQuery<InventarioProducto>(query, sku).ToList();
                    }
                });

                var tareaInventarioShipping = Task.Run(() =>
                {
                    using (var db = new me_xpr_01Entities())
                    {
                        string queryShipping = @"

                        SELECT 
                            l.location_code,
                            l.location_name,
                            s.long_desc,
                            s.style_code,
                            SUM(CASE WHEN st.inventory_status_desc = 'Disponible' THEN ib.total_on_hand_units ELSE 0 END) AS DISPONIBLE,
                            SUM(CASE WHEN st.inventory_status_desc = 'Indisp: orden de cust reservados' THEN ib.total_on_hand_units ELSE 0 END) AS RESERVADO,
                            SUM(CASE WHEN st.inventory_status_desc = 'Indisp: discrepancia' THEN ib.total_on_hand_units ELSE 0 END) AS DISCREPANCIA,
                            SUM(CASE WHEN st.inventory_status_desc = 'Indisp: en tránsito' THEN ib.total_on_hand_units ELSE 0 END) AS EN_TRANSITO
                        FROM 
                            ib_inventory_total ib
                        INNER JOIN 
                            location l ON l.location_id = ib.location_id
                        INNER JOIN 
                            sku k ON k.sku_id = ib.sku_id
                        INNER JOIN 
                            style s ON s.style_id = k.style_id
                        INNER JOIN 
                            inventory_status st ON st.inventory_status_id = ib.inventory_status_id
                        INNER JOIN
	                        (
				            select p.product_id as SKU
				            from [BDPROSCSQL01\MSSQLINTERNA].[gnc_product_system].[dbo].[product] P
				            left join [BDPROSCSQL01\MSSQLINTERNA].[gnc_product_system].[dbo].[sale_channel_rel] SR on sr.product_id = p.product_id and sr.sale_channel_id = 3 --and sr.sale_channel_flag = 1 -- sale_channel_id: 2 = Mayoreo, 4 = MarketPlace 
				            left join style s on s.style_code = p.product_id
				            left join sku k on k.style_id = s.style_id
				            left join (
						            select *
						            from [BDPROSCSQL01\MSSQLINTERNA].[gnc_product_system].[dbo].substatus_rel ssr
						            inner join [BDPROSCSQL01\MSSQLINTERNA].[gnc_product_system].[dbo].item_sub_status iss 
						            on iss.item_sub_status_id = ssr.sub_status_id
						            ) as Subst on Subst.product_id  = p.product_id
				            where p.item_status_id = 1			
				            --and isnull(p.is_medicine_id,2) = 2
				            --and Subst.descripcion <> 'Reciente catalogación'
				            and Subst.item_sub_status_id not in (4) --4 Obseq , 7 Rec Cat	Ver.8
				            and isnull(p.cofepris_fraction_id,9) <> 1
				            and sr.sale_channel_flag = 1 
				            ) E on e.SKU = s.style_code
                        WHERE 
                            s.style_code = @p0
	                    AND l.allow_customer_shipment_flag = 1
                        GROUP BY 
                            l.location_code, l.location_name, s.long_desc, s.style_code
                        ORDER BY 
                            l.location_code ASC, s.style_code ASC
                        ";

                        return db.Database.SqlQuery<InventarioProducto>(queryShipping, sku).ToList();
                    }
                });

                var tareaProducto = Task.Run(() =>
                {
                    using (var db = new iRouteEntities())
                    {
                        var producto = db.Producto.FirstOrDefault(p => p.sku == sku);
                        if (producto == null)
                        {
                            return null;
                        }

                        return new
                        {
                            codigo = producto.sku,
                            nombre = producto.description,
                            estatus = producto.status,
                            imagen = producto.image_url,
                            ancho = producto.width,
                            alto = producto.height,
                            profundidad = producto.depth,
                            peso = producto.weight,
                            clasificacion = producto.clasification_product,
                            categoria = producto.category_id,
                            subcategoria = producto.subcategory_id,
                            servicio = producto.service_no,
                            vida = producto.recommended_intake
                        };
                    }
                });

                var tareaProductoEcommerce = Task.Run(() =>
                {
                    using (var db = new gnc_product_systemEntities())
                    {
                        // Convertir sku a int
                        if (!int.TryParse(sku, out int skuInt))
                        {
                            return null; // El sku no es un número válido
                        }

                        // Buscar producto en ecommerce_product
                        var ecommerceProduct = db.ecommerce_product
                            .FirstOrDefault(p => p.product_id == skuInt);

                        if (ecommerceProduct == null)
                        {
                            return null;
                        }

                        var result = db.getEcommerceProduct(ecommerceProduct.ecommerce_product_id).FirstOrDefault();
                        if (result == null) return null;

                        // 🔹 Mapear los campos extra con SKU - Nombre
                        result.complementary_1_product_id_text = ObtenerProductoInfo(db, result.complementary_1_product_id);
                        result.complementary_2_product_id_text = ObtenerProductoInfo(db, result.complementary_2_product_id);
                        result.complementary_3_product_id_text = ObtenerProductoInfo(db, result.complementary_3_product_id);
                        result.complementary_4_product_id_text = ObtenerProductoInfo(db, result.complementary_4_product_id);
                        result.complementary_5_product_id_text = ObtenerProductoInfo(db, result.complementary_5_product_id);

                        result.substitute_1_product_id_text = ObtenerProductoInfo(db, result.substitute_1_product_id);
                        result.substitute_2_product_id_text = ObtenerProductoInfo(db, result.substitute_2_product_id);
                        result.substitute_3_product_id_text = ObtenerProductoInfo(db, result.substitute_3_product_id);
                        result.substitute_4_product_id_text = ObtenerProductoInfo(db, result.substitute_4_product_id);
                        result.substitute_5_product_id_text = ObtenerProductoInfo(db, result.substitute_5_product_id);

                        result.related_1_product_id_text = ObtenerProductoInfo(db, result.related_1_product_id);
                        result.related_2_product_id_text = ObtenerProductoInfo(db, result.related_2_product_id);
                        result.related_3_product_id_text = ObtenerProductoInfo(db, result.related_3_product_id);
                        result.related_4_product_id_text = ObtenerProductoInfo(db, result.related_4_product_id);
                        result.related_5_product_id_text = ObtenerProductoInfo(db, result.related_5_product_id);

                        return result;
                    }
                });

                // Esperamos tareas
                await Task.WhenAll(tareaInventario, tareaInventarioShipping, tareaProducto, tareaProductoEcommerce);

                inventario = tareaInventario.Result;
                var inventarioShipping = tareaInventarioShipping.Result;
                productoInfo = tareaProducto.Result;
                var productoEcommerce = tareaProductoEcommerce.Result;

                if (productoInfo == null)
                {
                    return Json(new { success = false, mensaje = "Producto no encontrado" }, JsonRequestBehavior.AllowGet);
                }

                return Json(new
                {
                    success = true,
                    producto = productoInfo,
                    inventario = inventario,
                    shipping = inventarioShipping,
                    prodEcom = productoEcommerce
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        private string ObtenerProductoInfo(gnc_product_systemEntities db, int? productId)
        {
            if (productId == null) return null;

            var p = db.ecommerce_product.FirstOrDefault(x => x.product_id == productId.Value);
            if (p == null) return null;

            return $"{p.product_id} - {p.meta_title}";
        }
        public ActionResult ReporteMasivo()
        {
            return View();
        }
        public ActionResult RepInfoArt()
        {
            return View();
        }
        public ActionResult InventarioGrupal()
        {
            List<ATARI_LOCATION_REGION_ZONE_V> tiendas = new List<ATARI_LOCATION_REGION_ZONE_V>();
            List<Producto> categorias = new List<Producto>();
            List<ATARI_LOCATION_REGION_ZONE_V> zonas = new List<ATARI_LOCATION_REGION_ZONE_V>();
            List<ATARI_LOCATION_REGION_ZONE_V> regiones = new List<ATARI_LOCATION_REGION_ZONE_V>();
            List<TipoInventario> tipos = new List<TipoInventario>();

            try
            {
                using (var db = new iRouteEntities())
                {
                    categorias = db.Producto
                              .GroupBy(z => z.category_id)
                            .Select(g => g.FirstOrDefault())
                            .OrderBy(z => z.category_id)
                            .ToList();
                }

                using (var db2 = new me_xpr_01Entities())
                {
                    tiendas = db2.ATARI_LOCATION_REGION_ZONE_V
                        .GroupBy(z => z.location_code)
                        .Select(g => g.FirstOrDefault())
                        .OrderBy(z => z.location_code)
                        .ToList();

                    zonas = db2.ATARI_LOCATION_REGION_ZONE_V
                        .GroupBy(z => z.Zona)
                        .Select(g => g.FirstOrDefault())
                        .OrderBy(z => z.Zona)
                        .ToList();

                    regiones = db2.ATARI_LOCATION_REGION_ZONE_V
                          .GroupBy(r => r.Region)
                          .Select(g => g.FirstOrDefault())
                          .OrderBy(r => r.Region)
                          .ToList();
                }

                // Poblar la lista de Tipos manualmente
                tipos = new List<TipoInventario>
                {
                    new TipoInventario { Tipo = "Omnicanal" },
                    new TipoInventario { Tipo = "Shipping" },
                    new TipoInventario { Tipo = "Ecommerce" },
                    new TipoInventario { Tipo = "Cedis" }
                };

                ViewBag.Tiendas = tiendas;
                ViewBag.Categorias = categorias;
                ViewBag.Zonas = zonas;
                ViewBag.Regiones = regiones;
                ViewBag.Tipos = tipos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return View();
        }

        [HttpPost]
        public async Task<JsonResult> BuscarInventarioAsync(InventarioFiltro filtros)
        {
            try
            {
                List<InventarioProducto> inventario = null;
                Dictionary<string, string> styleCodeCategoriaMap;

                // Obtener mapa de sku -> categoria
                using (var db = new iRouteEntities())
                {
                    styleCodeCategoriaMap = db.Producto.AsNoTracking()
                        .GroupBy(p => p.sku)
                        .Select(g => g.FirstOrDefault())
                        .ToDictionary(p => p.sku, p => p.category_id);
                }

                using (var db = new me_xpr_01Entities())
                {
                    db.Database.CommandTimeout = 600; // 10 minutos

                    string baseQuery = @"
                        FROM ib_inventory_total ib
                        INNER JOIN location l ON l.location_id = ib.location_id
                        INNER JOIN sku k ON k.sku_id = ib.sku_id
                        INNER JOIN style s ON s.style_id = k.style_id
                        INNER JOIN inventory_status st ON st.inventory_status_id = ib.inventory_status_id
                        INNER JOIN ATARI_LOCATION_REGION_ZONE_V al ON al.location_code = l.location_code
                        INNER JOIN (
                            SELECT CONVERT(NVARCHAR(50), p.product_id) AS SKU
                            FROM [BDPROSCSQL01\MSSQLINTERNA].[gnc_product_system].[dbo].[product] p
                            LEFT JOIN [BDPROSCSQL01\MSSQLINTERNA].[gnc_product_system].[dbo].[sale_channel_rel] sr
                                ON sr.product_id = p.product_id AND sr.sale_channel_id = 3
                            LEFT JOIN (
                                SELECT ssr.product_id, iss.item_sub_status_id
                                FROM [BDPROSCSQL01\MSSQLINTERNA].[gnc_product_system].[dbo].substatus_rel ssr
                                INNER JOIN [BDPROSCSQL01\MSSQLINTERNA].[gnc_product_system].[dbo].item_sub_status iss 
                                    ON iss.item_sub_status_id = ssr.sub_status_id
                            ) AS Subst ON Subst.product_id = p.product_id
                            WHERE p.item_status_id = 1
                                AND Subst.item_sub_status_id NOT IN (4) -- 4 Obseq , 7 Rec Cat
                                AND ISNULL(p.cofepris_fraction_id,9) <> 1
                                AND sr.sale_channel_flag = 1
                        ) E ON E.SKU = s.style_code
                        WHERE 1=1
                            AND l.location_type IN (4,2)
                            AND l.active_flag = 1
                            AND l.location_code NOT IN (9101,9102,9103,9104,9105,9106,9109,9110,9111,9112,9113,9114)
                        ";

                    // Aplicar filtros dinámicos
                    if (!filtros.TodasLasTiendas && filtros.Tiendas?.Any() == true)
                        baseQuery += $" AND l.location_code IN ({string.Join(",", filtros.Tiendas)})";

                    if (filtros.Tipos?.Any() == true)
                    {
                        if (filtros.Tipos.Contains("Shipping")) baseQuery += " AND l.allow_customer_shipment_flag = 1";
                        if (filtros.Tipos.Contains("Omnicanal")) baseQuery += " AND 1=1";
                        if (filtros.Tipos.Contains("Ecommerce")) baseQuery += " AND l.location_code = 1198";
                        if (filtros.Tipos.Contains("Cedis")) baseQuery += " AND l.location_code = 2";
                    }

                    if (filtros.Zonas?.Any() == true)
                        baseQuery += $" AND al.Zona IN ({string.Join(",", filtros.Zonas.Select(c => $"'{c.Replace("'", "''")}'"))})";

                    if (filtros.Regiones?.Any() == true)
                        baseQuery += $" AND al.Region IN ({string.Join(",", filtros.Regiones.Select(c => $"'{c.Replace("'", "''")}'"))})";

                    int offset = (filtros.Page - 1) * filtros.PageSize;
                    int pageSizeConExtra = filtros.PageSize + 1; // pedimos una fila extra

                    string queryFinal = $@"
                        SELECT 
                            l.location_code,
                            l.location_name,
                            s.long_desc,
                            s.style_code,
                            al.Region AS Region,
                            al.Zona AS Zona,
                            SUM(CASE WHEN st.inventory_status_desc = 'Disponible' THEN ib.total_on_hand_units ELSE 0 END) AS DISPONIBLE,
                            SUM(CASE WHEN st.inventory_status_desc = 'Indisp: orden de cust reservados' THEN ib.total_on_hand_units ELSE 0 END) AS RESERVADO,
                            SUM(CASE WHEN st.inventory_status_desc = 'Indisp: discrepancia' THEN ib.total_on_hand_units ELSE 0 END) AS DISCREPANCIA,
                            SUM(CASE WHEN st.inventory_status_desc = 'Indisp: en tránsito' THEN ib.total_on_hand_units ELSE 0 END) AS EN_TRANSITO
                        {baseQuery}
                        GROUP BY 
                            l.location_code, 
                            l.location_name, 
                            s.long_desc, 
                            s.style_code, 
                            al.Region, 
                            al.Zona
                        ORDER BY 
                            l.location_code ASC, 
                            s.style_code ASC
                        OFFSET {offset} ROWS FETCH NEXT {pageSizeConExtra} ROWS ONLY";

                    // Ejecutar consulta principal de manera asíncrona
                    var resultado = await db.Database.SqlQuery<InventarioProducto>(queryFinal).ToListAsync();

                    // Checar si hay siguiente página
                    bool haySiguiente = resultado.Count > filtros.PageSize;

                    // Nos quedamos solo con la página actual
                    inventario = resultado.Take(filtros.PageSize).ToList();

                    // Filtrar categorías en memoria usando HashSet
                    if (filtros.Categorias?.Any() == true)
                    {
                        var categoriasSet = new HashSet<string>(filtros.Categorias);
                        inventario = inventario
                            .Where(p => styleCodeCategoriaMap.TryGetValue(p.style_code, out string cat) && categoriasSet.Contains(cat))
                            .ToList();
                    }

                    return JsonLarge(new
                    {
                        success = true,
                        inventario = inventario,
                        page = filtros.Page,
                        pageSize = filtros.PageSize,
                        hayAnterior = filtros.Page > 1,
                        haySiguiente = haySiguiente
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult InventarioDisponible()
        {
            List<ATARI_LOCATION_REGION_ZONE_V> tiendas = new List<ATARI_LOCATION_REGION_ZONE_V>();
            List<ATARI_LOCATION_REGION_ZONE_V> zonas = new List<ATARI_LOCATION_REGION_ZONE_V>();
            List<ATARI_LOCATION_REGION_ZONE_V> regiones = new List<ATARI_LOCATION_REGION_ZONE_V>();

            try
            {
                using (var db2 = new me_xpr_01Entities())
                {
                    var locationCodesShipping = db2.Database.SqlQuery<string>(
                        "SELECT location_code FROM location WHERE allow_customer_shipment_flag = 1"
                    ).ToList();

                    tiendas = db2.ATARI_LOCATION_REGION_ZONE_V
                        .Where(z => locationCodesShipping.Contains(z.location_code))
                        .GroupBy(z => z.location_code)
                        .Select(g => g.FirstOrDefault())
                        .OrderBy(z => z.location_code)
                        .ToList();

                    zonas = db2.ATARI_LOCATION_REGION_ZONE_V
                        .Where(z => locationCodesShipping.Contains(z.location_code))
                        .GroupBy(z => z.Zona)
                        .Select(g => g.FirstOrDefault())
                        .OrderBy(z => z.Zona)
                        .ToList();

                    regiones = db2.ATARI_LOCATION_REGION_ZONE_V
                        .Where(z => locationCodesShipping.Contains(z.location_code))
                        .GroupBy(r => r.Region)
                        .Select(g => g.FirstOrDefault())
                        .OrderBy(r => r.Region)
                        .ToList();
                }

                ViewBag.Tiendas = tiendas;
                ViewBag.Zonas = zonas;
                ViewBag.Regiones = regiones;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return View();
        }

        [HttpGet]
        public async Task<JsonResult> BuscarInventarioDispAsync(List<int> tiendas, List<string> zonas, List<string> regiones)
        {
            try
            {
                List<InventarioProducto> inventario = null;

                var tareaInventario = Task.Run(() =>
                {
                    using (var db = new me_xpr_01Entities())
                    {
                        string query = @"

                        SELECT 
                            l.location_code,
                            l.location_name,
                            s.long_desc,
                            s.style_code,
	                        al.Region as Region,
	                        al.Zona as Zona,
                            SUM(CASE WHEN st.inventory_status_desc = 'Disponible' THEN ib.total_on_hand_units ELSE 0 END) AS DISPONIBLE,
                            SUM(CASE WHEN st.inventory_status_desc = 'Indisp: orden de cust reservados' THEN ib.total_on_hand_units ELSE 0 END) AS RESERVADO,
                            SUM(CASE WHEN st.inventory_status_desc = 'Indisp: discrepancia' THEN ib.total_on_hand_units ELSE 0 END) AS DISCREPANCIA,
                            SUM(CASE WHEN st.inventory_status_desc = 'Indisp: en tránsito' THEN ib.total_on_hand_units ELSE 0 END) AS EN_TRANSITO
                        FROM 
                            ib_inventory_total ib
                        INNER JOIN 
                            location l ON l.location_id = ib.location_id
                        INNER JOIN 
                            sku k ON k.sku_id = ib.sku_id
                        INNER JOIN 
                            style s ON s.style_id = k.style_id
                        INNER JOIN 
                            inventory_status st ON st.inventory_status_id = ib.inventory_status_id
                        INNER JOIN 
                            ATARI_LOCATION_REGION_ZONE_V al ON al.location_code = l.location_code
                        INNER JOIN
	                        (
				            select p.product_id as SKU
				            from [BDPROSCSQL01\MSSQLINTERNA].[gnc_product_system].[dbo].[product] P
				            left join [BDPROSCSQL01\MSSQLINTERNA].[gnc_product_system].[dbo].[sale_channel_rel] SR on sr.product_id = p.product_id and sr.sale_channel_id = 3 --and sr.sale_channel_flag = 1 -- sale_channel_id: 2 = Mayoreo, 4 = MarketPlace 
				            left join style s on s.style_code = p.product_id
				            left join sku k on k.style_id = s.style_id
				            left join (
						            select *
						            from [BDPROSCSQL01\MSSQLINTERNA].[gnc_product_system].[dbo].substatus_rel ssr
						            inner join [BDPROSCSQL01\MSSQLINTERNA].[gnc_product_system].[dbo].item_sub_status iss 
						            on iss.item_sub_status_id = ssr.sub_status_id
						            ) as Subst on Subst.product_id  = p.product_id
				            where p.item_status_id = 1			
				            --and isnull(p.is_medicine_id,2) = 2
				            --and Subst.descripcion <> 'Reciente catalogación'
				            and Subst.item_sub_status_id not in (4) --4 Obseq , 7 Rec Cat	Ver.8
				            and isnull(p.cofepris_fraction_id,9) <> 1
				            and sr.sale_channel_flag = 1 
				            ) E on e.SKU = s.style_code
                        WHERE 
                            allow_customer_shipment_flag = 1
                            and l.location_type in (4,2)
	                        and l.active_flag = 1
	                        and l.location_code not in (9101,9102,9103,9104,9105,9106,9109,9110,9111,9112,9113,9114)
                        ";

                        // Funciones para construir condiciones
                        Func<string, string> construirCondiciones = (extraCondition) =>
                        {
                            var condiciones = "";
                            if (tiendas?.Any() == true)
                            {
                                condiciones += $" AND l.location_code IN ({string.Join(",", tiendas)})";
                            }
                            if (zonas?.Any() == true)
                            {
                                condiciones += $" AND al.Zona IN ({string.Join(",", zonas.Select(c => $"'{c.Replace("'", "''")}'"))})";
                            }
                            if (regiones?.Any() == true)
                            {
                                condiciones += $" AND al.Region IN ({string.Join(",", regiones.Select(c => $"'{c.Replace("'", "''")}'"))})";
                            }

                            if (!string.IsNullOrEmpty(extraCondition))
                                condiciones += $" AND {extraCondition}";

                            return condiciones;
                        };

                        string query2 = @"
                        GROUP BY 
                            l.location_code, l.location_name, s.long_desc, s.style_code, al.Region, al.Zona
                        ORDER BY 
                            l.location_code ASC, s.style_code ASC;
                        ";

                        var queryPrincipal = query + construirCondiciones(null) + query2;

                        return db.Database.SqlQuery<InventarioProducto>(queryPrincipal).ToList();
                    }
                });

                await Task.WhenAll(tareaInventario);

                inventario = tareaInventario.Result;

                var totalProductos = inventario.Count;
                var totalDisponible = inventario.Sum(x => x.disponible);
                var totalReservado = inventario.Sum(x => x.reservado);
                var totalDiscrepancia = inventario.Sum(x => x.discrepancia);
                var totalEnTransito = inventario.Sum(x => x.en_transito);
                var artDisp = inventario.Count(x => x.disponible > 0);
                var artRes = inventario.Count(x => x.reservado > 0);
                var artTran = inventario.Count(x => x.en_transito > 0);
                var artAgo = inventario.Count(x => x.disponible <= 0);
                var artRiesgo = inventario.Count(x => x.disponible > 0 && x.disponible < 5);

                return JsonLarge(new
                {
                    success = true,
                    inventario = inventario,
                    resumen = new
                    {
                        totalProductos,
                        totalDisponible,
                        totalReservado,
                        totalDiscrepancia,
                        totalEnTransito,
                        artDisp,
                        artRes,
                        artTran,
                        artAgo,
                        artRiesgo
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        protected JsonResult JsonLarge(object data)
        {
            return new JsonResult
            {
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                MaxJsonLength = int.MaxValue
            };
        }
        public ActionResult NoReply()
        {
            return View();
        }
        [HttpGet]
        public async Task<JsonResult> OrdenesNoAsignadas()
        {
            try
            {
                using (var db = new iPickEntities())
                {
                    string queryOrdenIpick = @"
                    WITH UltimoTSC AS (
                        SELECT *
                        FROM (
                            SELECT *, ROW_NUMBER() OVER (PARTITION BY RequestId ORDER BY CreatedDate DESC) AS rn
                            FROM TrackShipmentCarrier
                        ) t
                        WHERE rn = 1
                    ),
                    UltimoTSDHL AS (
                        SELECT *
                        FROM (
                            SELECT *, ROW_NUMBER() OVER (PARTITION BY RequestId ORDER BY CretedDate DESC) AS rn
                            FROM TrackShipmentDHL
                        ) d
                        WHERE rn = 1
                    ),
                    ContadorOrdenes AS (
                        SELECT 
                            so.ExternalOrderId,
                            COUNT(*) AS total_registros
                        FROM SupplyOrder so
                        GROUP BY so.ExternalOrderId
                    ),
                    GuiasAgrupadas AS (
                        SELECT 
                            st.RequestId,
                            STRING_AGG(st.ShipmentIdentificationNumber, ', ') AS GuiasConcatenadas
                        FROM ShipmentTracking st
                        GROUP BY st.RequestId
                    )
                    SELECT 
                        so.Id as Id_SupplyOrder,
                        so.ExternalOrderId as ExternalOrderId,
                        SUBSTRING(SO.ExternalOrderId, CHARINDEX('|', SO.ExternalOrderId) + 1, 100) AS NumeroOrden,
                        ss.OrderDate as FechaCreacion,
                        so.StartDateSupply as FechaInicio,
                        so.EndDateSupplied as FechaFinal,
                        sosc.ShortName as EstatusSupplyOrder,
                        req.OrderSourceId as TiendaVende,
                        req.SourceId as TiendaSurte,
                        reqec.ShortName as EstatusSurtido,
                        (
                            SELECT TOP 1 g.estatus_gnc
                            FROM RelServicioEstatusGNC rsg
                            JOIN EstatusGNC g ON g.Id = rsg.id_estatus_gnc
                            WHERE rsg.id_servicio = 1 AND (
                                rsg.id_estatus_servicio = rec2.EventCodeIPick
                                OR (rec2.EventCodeIPick IS NULL AND rsg.id_estatus_servicio = rec.EventCodeIPick)
                                OR (
                                    rec2.EventCodeIPick IS NULL AND rec.EventCodeIPick IS NULL 
                                    AND ga.GuiasConcatenadas IS NOT NULL 
                                    AND rsg.id_estatus_servicio = 'Guia generada'
                                )
                                OR (
                                    rec2.EventCodeIPick IS NULL AND rec.EventCodeIPick IS NULL 
                                    AND ga.GuiasConcatenadas IS NULL
                                    AND TRY_CAST(rsg.id_estatus_servicio AS INT) = so.StatusId
                                )
                            )
                            ORDER BY 
                                CASE 
                                    WHEN rsg.id_estatus_servicio = rec2.EventCodeIPick THEN 1
                                    WHEN rsg.id_estatus_servicio = rec.EventCodeIPick THEN 2
                                    WHEN rsg.id_estatus_servicio = 'Guia generada' THEN 3
                                    ELSE 4
                                END
                        ) AS EstatusGNC,
                        REPLACE(req.Description, 'PEDIDO ', '') AS Correo,
                        CASE
                            WHEN CVC.nombreCanal IS NULL
                            THEN 'Método no identificado'
                            ELSE CVC.nombreCanal
                        END AS MetodoCompra,
                        ss.PayMethod AS MetodoPago,
	                    ed.ExternalId as Correo,
	                    ed.Name as Cliente,
	                    ed.Phone as Telefono,
	                    ed.State as Estado,
	                    ed.City as Ciudad,
	                    ed.Street as Street,
	                    ed.Suburb as Suburb,
	                    ed.Number as Number,
	                    ed.PostalCode as CodigoPostal,
	                    ed.AddressReference as Referencia,
                        ga.GuiasConcatenadas as Guia,
                        csla.carrier_name as Carrier,
                        rec.EventCodeIPick as EventCodeIPick,
                        rec2.EventCodeIPick as EventCodeIPickDHL
                    FROM SupplyOrder SO
                        LEFT JOIN Request req ON req.Id = so.RequestId
                        LEFT JOIN RequestStatusCatalog reqec ON reqec.Id = req.StatusId
                        LEFT JOIN EstatusGNC egnc ON egnc.Id = so.StatusId
                        LEFT JOIN RelServicioEstatusGNC rsegnc ON rsegnc.id = egnc.Id and id_servicio = 1
                        LEFT JOIN SupplyOrderStatusCatalog sosc ON so.StatusId = sosc.Id
                        LEFT JOIN SuppliedSheet ss ON ss.RequestId = so.RequestId
                        LEFT JOIN GuiasAgrupadas ga ON ga.RequestId = so.RequestId
                        -- Eliminado LEFT JOIN directo a ShipmentTracking para evitar duplicados
                        LEFT JOIN CarrierSLA csla ON csla.carrier_id = (
                            SELECT TOP 1 CarrierId 
                            FROM ShipmentTracking st2 
                            WHERE st2.RequestId = so.RequestId 
                            ORDER BY st2.CreatedDate DESC
                        ) AND csla.service_id = 1
                        LEFT JOIN UltimoTSC tsc ON tsc.RequestId = so.RequestId
                        LEFT JOIN UltimoTSDHL tsdhl ON tsdhl.RequestId = so.RequestId
                        LEFT JOIN RelEventCode rec ON rec.EventCode = tsc.EventCode
                        LEFT JOIN RelEventCode rec2 ON rec2.EventCode = tsdhl.EventCode
                        LEFT JOIN ContadorOrdenes contador_ordenes ON contador_ordenes.ExternalOrderId = so.ExternalOrderId
	                    LEFT JOIN ExternalDestination ed ON ed.SupplyOrderId = so.Id
	                    LEFT JOIN [BDPROSCSQL01\MSSQLINTERNA].[iRoute].[dbo].[CanalVentaCatalogo] CVC ON CVC.id = ss.SalesChannel
                    WHERE 
                        so.OrderTypeId = 1 
                        AND so.StatusId in ('1','3','4','5')
                        AND (
                            (contador_ordenes.total_registros > 1 AND so.RequestQtty = so.SuppliedQtty)
                            OR contador_ordenes.total_registros = 1
                        )
                        AND ss.OrderDate >= CAST(DATEFROMPARTS(YEAR(GETDATE()), 1, 1) AS DATE)
	                    AND ga.GuiasConcatenadas IS NULL
	                    AND reqec.ShortName not in ('CANCELADA','FINALIZADA')
                    ";
                    // 1. Obtener órdenes base (de eom_reserve_transaction)
                    string queryOrdenes = @"
                    select 
                         preso.Id as Id_SupplyOrder,
	                     prereq.id as Id_RequestId,
                         preso.ExternalOrderId as ExternalOrderId,
                         SUBSTRING(preso.ExternalOrderId, CHARINDEX('|', preso.ExternalOrderId) + 1, 100) AS NumeroOrden,
	                     press.OrderDate as FechaCreacion,
	                     sosc.ShortName as EstatusSupplyOrder,
                         prereq.OrderSourceId as TiendaVende,
                         prereq.SourceId as TiendaSurte,
                         CASE
                            WHEN CVC.nombreCanal IS NULL
                            THEN 'Método no identificado'
                            ELSE CVC.nombreCanal
                        END AS MetodoCompra,
	                     press.PayMethod AS MetodoPago,
                         preed.ExternalId as Correo,
                         preed.Name as Cliente,
                         preed.Phone as Telefono,
                         preed.State as Estado,
                         preed.City as Ciudad,
                         preed.Street as Street,
                         preed.Suburb as Suburb,
                         preed.Number as Number,
                         preed.PostalCode as CodigoPostal,
                         preed.AddressReference as Referencia,
	                     prere.ErrorMessage as MotivoError
                    from PRESupplyOrder as preso
                     LEFT JOIN PRESuppliedSheet press ON press.RequestId = preso.RequestId
                     LEFT JOIN SupplyOrderStatusCatalog sosc ON preso.StatusId = sosc.Id
                     LEFT JOIN PRERequest prereq ON prereq.Id = preso.RequestId
                     LEFT JOIN PREExternalDestination preed ON preed.SupplyOrderId = preso.Id
                     LEFT JOIN PRERequestErrors prere ON prere.RequestId = prereq.Id
                     LEFT JOIN [BDPROSCSQL01\MSSQLINTERNA].[iRoute].[dbo].[CanalVentaCatalogo] CVC ON CVC.id = press.SalesChannel
                    where ExternalOrderId not in (select ExternalOrderId from SupplyOrder)
                    ";
                    // PENDIENTES EXPRESS
                    string queryExpress = @"
                        WITH UltimoEventoRappi AS (
                            SELECT *,
                                   ROW_NUMBER() OVER (PARTITION BY no_pedido ORDER BY create_date DESC) AS rn
                            FROM HistoricoEstatusRappi
                        )
                        select 
                        ph.no_pedido as NumeroOrden,
                        ph.create_date as FechaCreacion,
                        ph.last_update as FechaFinal,
                        CASE
                            WHEN CVC.nombreCanal IS NULL
                            THEN 'Método no identificado'
                            ELSE CVC.nombreCanal
                        END AS MetodoCompra,
                        CAST(ph.externalAff_id AS VARCHAR) AS TiendaVende,
                        ph.id_tienda_origen AS TiendaSurte,
                        lm.description AS Carrier,
                        'Entrega Express' AS Tipo_Servicio,
                        ed.email as Correo,
                        ed.address1 as Calle,
                        ed.address2 as Colonia,
                        ed.ciudad as Ciudad,
                        ed.estado as Estado,
                        ed.codigo_postal as CodigoPostal,
                        ed.referencia as Referencia,
                        ph.total_pedido as Total,
                        ep.descripcion as Estatus,
                        ph.iConvert_auto as DiaSiguiente
                        from PedidoHeader ph
                        LEFT JOIN EstatusPedido ep ON ep.id = ph.status_id
                        LEFT JOIN (SELECT * FROM UltimoEventoRappi WHERE rn = 1) uer ON uer.no_pedido = ph.no_pedido
                        LEFT JOIN EstatusPedidoRappi epr ON epr.id = uer.estatus_rappi
                        LEFT JOIN ExternalDestination ed ON ed.no_pedido = ph.no_pedido
                        LEFT JOIN LastMiller lm ON lm.id = 1
                        LEFT JOIN [dbo].[CanalVentaCatalogo] CVC ON CVC.id = ph.sales_channel
                        where ph.status_id = 2
                    ";
                    var ordenesIpick = await db.Database.SqlQuery<VMSinGuia>(queryOrdenIpick).ToListAsync();
                    var ordenesPREIpick = await db.Database.SqlQuery<VMSinGuia2>(queryOrdenes).ToListAsync();

                    List<VMSinGuia3> ordenesRappi;
                    // 6. Consultar órdenes en PedidoHeader
                    using (var db2 = new iRouteEntities())
                    {
                        var custOrderNos = ordenesPREIpick.Select(o => o.NumeroOrden).ToList();
                        // *********** AGREGAR QUE EL ESTATUSID SEA DISTINTO A 8 *****************
                        var ordenesExpress = db2.PedidoHeader
                            .Where(ph => custOrderNos.Contains(ph.no_pedido) && ph.status_id != 8)
                            .Select(ph => ph.no_pedido)
                            .Distinct()
                            .ToList();

                        // 7. Asignar el campo 'metodo'
                        foreach (var orden in ordenesPREIpick)
                        {
                            orden.MetodoEnvio = ordenesExpress.Contains(orden.NumeroOrden) ? "Entrega Express" : "Entrega Estandar";
                        }

                        ordenesRappi = await db2.Database.SqlQuery<VMSinGuia3>(queryExpress).ToListAsync();
                    }

                    using (var db3 = new EOMNotifyEntities())
                    {
                        // Verificar que ordenes en tablas PRE no esten en EOM como estatus Cancelados
                        // 1. Extraer los números de orden de PRE
                        var numerosOrdenPRE = ordenesPREIpick.Select(o => o.NumeroOrden).ToList();

                        // 2. Obtener solo las órdenes canceladas en EOM que coinciden con los números de orden en PRE
                        var ordenesCanceladasEOM = db3.EOMNotification_Header
                            .Where(e => e.OrderStatus == "Order Cancelled" && numerosOrdenPRE.Contains(e.orden_number))
                            .GroupBy(e => e.orden_number)
                            .Select(g => g.OrderByDescending(e => e.fecha_creacion).FirstOrDefault())
                            .ToList();

                        var ordenesCanceladasSet = new HashSet<string>(ordenesCanceladasEOM.Select(e => e.orden_number));

                        // 3. Filtrar las órdenes PRE que NO están canceladas en EOM
                        ordenesPREIpick = ordenesPREIpick
                            .Where(o => !ordenesCanceladasSet.Contains(o.NumeroOrden))
                            .ToList();
                    }

                    // 8. Calcular totales por método
                    var totalOrdenes = ordenesPREIpick.Count() + ordenesIpick.Count() + ordenesRappi.Count();
                    var totalOrdenesIpick = ordenesIpick.Count();
                    var totalEnvioExpress = ordenesRappi.Count();
                    var totalEnvioEstandar = ordenesPREIpick.Count();

                    // 9. Retornar resultado con totales
                    return Json(new
                    {
                        success = true,
                        ord = ordenesPREIpick,
                        totalOrdenesIpick,
                        ordenesIpick,
                        totalOrdenes,
                        totalEnvioExpress,
                        totalEnvioEstandar,
                        ordenesRappi
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult ValidarOrden(string no_pedido)
        {
            try
            {
                OrderServ.GetConfiguration conf = new OrderServ.GetConfiguration();
                var client_name = conf.GetClientName_EOM();
                var guid_soap = conf.GetGUID_EOM();

                OrderServ.Orders result = null;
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
                    // Reintentar en caso de fallo
                    client = new OrderServiceSoapClient();
                    var exist = client.GetOrderByOrderNumber(client_name, guid_soap, no_pedido, "");
                    string xml = exist.OuterXml;

                    var serializer = new XmlSerializer(typeof(OrderServ.Orders));

                    using (TextReader reader = new StringReader(xml))
                    {
                        result = (OrderServ.Orders)serializer.Deserialize(reader);
                    }
                }

                if (result != null && result.order != null)
                {
                    return Json(new { success = true, order = result.order }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false, message = "Orden no encontrada." }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (SoapException se)
            {
                return Json(new { success = false, message = "Error SOAP: " + se.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error general: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public JsonResult ActualizarDireccionOrden(int idSupplyOrder, string calle, string numero, string colonia, string ciudad, string estado, string codigoPostal, string referencia, bool esPre)
        {
            try
            {
                using (var db = new iPickEntities())
                {
                    if (esPre)
                    {
                        var destino = db.PREExternalDestination.FirstOrDefault(x => x.PRESupplyOrder.Id == idSupplyOrder);
                        if (destino == null)
                        {
                            return Json(new { success = false, message = "Destino no encontrado para la orden." });
                        }

                        destino.Street = calle;
                        destino.Number = numero;
                        destino.Suburb = colonia;
                        destino.City = ciudad;
                        destino.State = estado;
                        destino.PostalCode = codigoPostal;
                        destino.AddressReference = referencia;

                        // Cargar la orden y sus detalles relacionados
                        var orden = db.PRESupplyOrder
                            .Include("PRERequest.PRESuppliedSheet")
                            .Include("PRESupplyOrderDetail")
                            .FirstOrDefault(o => o.Id == idSupplyOrder);

                        if (orden == null)
                        {
                            return Json(new { success = false, message = "Orden no encontrada después de actualizar." });
                        }

                        var request = orden.PRERequest;
                        var suppliedSheet = request.PRESuppliedSheet.FirstOrDefault();

                        // Obtener DestinationName desde DestinationType
                        var destinationType = db.DestinationType.FirstOrDefault(d => d.DestinationId == request.DestinationId);

                        // Obtener OrderType ShortName
                        var orderType = db.OrderTypeCatalog.FirstOrDefault(t => t.Id == orden.OrderTypeId);

                        // Obtener GroupingReference Name
                        var groupingRef = db.GroupingReference.FirstOrDefault(g => g.Id == orden.GroupingReferenceId);

                        // Obtener SourceName desde InventorySource
                        var inventorySource = db.InventorySource.FirstOrDefault(s => s.SourceId == request.SourceId);
                        var inventoryOrderSourceId = db.InventorySource.FirstOrDefault(s => s.SourceId == request.OrderSourceId);

                        var resultado = new
                        {
                            Description = request.Description,
                            InventorySource = new
                            {
                                Id = request.SourceId,
                                Name = inventorySource?.SourceName ?? request.SourceId
                            },
                            OrderSource = new
                            {
                                Id = request.OrderSourceId ?? "null algoo",
                                Name = inventoryOrderSourceId?.SourceName ?? request.SourceId
                            },
                            Destination = new
                            {
                                Id = request.DestinationId,
                                Name = destinationType?.DestinationName ?? "CLIENTE algoo"
                            },
                            SuppliedSheet = new
                            {
                                Barcode = suppliedSheet?.Barcode,
                                OrderDate = suppliedSheet?.OrderDate.HasValue == true
                                ? suppliedSheet.OrderDate.Value.ToString("yyyy-MM-ddTHH:mm:ss")
                                : DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
                                PayMethod = suppliedSheet?.PayMethod ?? "Método no identificado",
                                Subtotal = suppliedSheet?.Subtotal ?? 0,
                                Discount = suppliedSheet?.Discount ?? 0,
                                ShippingCosts = suppliedSheet?.ShippingCosts ?? 0,
                                IVA = suppliedSheet?.IVA ?? 0,
                                Total = suppliedSheet?.Total ?? 0
                            },
                            Orders = new[]
                            {
                                new
                                {
                                    OrderType = new
                                    {
                                        Id = orden.OrderTypeId,
                                        Name = orderType?.ShortName ?? "EOM algoo"
                                    },
                                    GroupingReference = groupingRef?.Name ?? "ECOMMERCE algoo",
                                    ExternalOrderId = orden.ExternalOrderId,
                                    ExternalDestination = new
                                    {
                                        Id = destino.ExternalId,
                                        Name = destino.Name,
                                        Phone = destino.Phone,
                                        State = destino.State,
                                        City = destino.City,
                                        Street = destino.Street,
                                        Suburb = destino.Suburb,
                                        Number = destino.Number,
                                        PostalCode = destino.PostalCode,
                                        AddressReference = destino.AddressReference
                                    },
                                    Products = orden.PRESupplyOrderDetail.Select(p => new
                                    {
                                        Sku = p.SKU,
                                        ToSend = p.ToSendQtty,
                                        ToCancel = 0,
                                        Price = p.Price,
                                        ExternalItemId = p.ExternalItemID,
                                        UnitDiscount = p.UnitDiscount,
                                        UnitIVA = p.UnitIVA,
                                        UnitVits = p.UnitVits,
                                        TrackingNumber = (string)null,
                                        CarrierId = (string)null,
                                        CarrierName = (string)null,
                                        EndSuppliedDate = p.CreatedDate.HasValue
                                        ? p.CreatedDate.Value.ToString("yyyy-MM-ddTHH:mm:ss")
                                        : DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")
                                    }).ToList(),
                                    TotalUnits = orden.RequestQtty
                                }
                            }
                        };

                        string error;
                        int? folio;
                        bool enviado = EnviarJsonExterno(resultado, out error, out folio);

                        if (enviado)
                        {
                            db.SaveChanges();
                            return Json(new
                            {
                                success = true,
                                message = $"Dirección actualizada y enviada correctamente. Folio recibido: {folio}",
                                json = resultado
                            });
                        }
                        else
                        {
                            return Json(new
                            {
                                success = false,
                                message = "Intenta Nuevamente:  " + error,
                                json = resultado
                            });
                        }
                    }
                    else
                    {
                        var destino = db.ExternalDestination.FirstOrDefault(x => x.SupplyOrder.Id == idSupplyOrder);
                        if (destino == null)
                        {
                            return Json(new { success = false, message = "Destino no encontrado para la orden." });
                        }

                        destino.Street = calle;
                        destino.Number = numero;
                        destino.Suburb = colonia;
                        destino.City = ciudad;
                        destino.State = estado;
                        destino.PostalCode = codigoPostal;
                        destino.AddressReference = referencia;

                        db.SaveChanges();
                        return Json(new { success = true, message = "Dirección actualizada correctamente." });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al actualizar la orden: " + ex.Message });
            }
        }
        private bool EnviarJsonExterno(object jsonData, out string errorMessage, out int? folio)
        {
            errorMessage = null;
            folio = null;

            try
            {
                using (var client = new WebClient())
                {
                    client.Headers[HttpRequestHeader.ContentType] = "application/json";
                    string jsonString = JsonConvert.SerializeObject(jsonData);
                    string url = WebConfigurationManager.AppSettings["API_IPICK_AXERA"].ToString();

                    string response = client.UploadString(url, "POST", jsonString);

                    var parsed = JsonConvert.DeserializeObject<ExternalServiceResponse>(response);

                    if (parsed.Status < 0)
                    {
                        errorMessage = errorMessage = parsed.Details.Error ?? "Error desconocido del servicio externo.";
                        return false;
                    }

                    if (parsed.Details != null && parsed.Details.Folio != null)
                    {
                        folio = (int)parsed.Details.Folio;
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Error técnico al llamar al servicio externo: " + ex.Message;
                return false;
            }
        }


        public ActionResult FlujoOTD(DateTime? fechaIni, DateTime? fechaFin)
        {
            fechaFin = fechaFin ?? DateTime.Today.AddDays(1);
            fechaIni = fechaIni ?? fechaFin.Value.AddDays(-1);

            ViewBag.FechaActual = DateTime.Now.Date;

            List<Tienda> tiendas = new List<Tienda>();
            List<CarrierSLA> carriers = new List<CarrierSLA>();

            try
            {
                using (var db = new iRouteEntities())
                {
                    tiendas = db.Tienda.ToList();
                }

                using (var dbc = new iPickEntities())
                {
                    carriers = dbc.CarrierSLA.ToList();
                }

                var metodos = new List<VMMetodoEntrega>
                {
                    new VMMetodoEntrega { metodo = "Estandar"},
                    new VMMetodoEntrega { metodo = "Express"},
                    new VMMetodoEntrega { metodo = "Recoger en tienda"}
                };

                var metodosCompra = new List<VMMetodoCompra>();
                using (var db = new iRouteEntities())
                {
                    metodosCompra = db.CanalVentaCatalogo
                        .Select(x => new VMMetodoCompra { metodoCompra = x.nombreCanal, valueMetodo = x.id }).ToList();
                }

                ViewBag.FechaHoy = fechaFin?.ToString("yyyy-MM-dd");
                ViewBag.Tiendas = tiendas;
                ViewBag.Carriers = carriers;
                ViewBag.Metodos = metodos;
                ViewBag.MetodosCompra = metodosCompra;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return View();
        }

        public ActionResult PickPack(DateTime? fechaIni, DateTime? fechaFin)
        {
            fechaFin = fechaFin ?? DateTime.Today.AddDays(1);
            fechaIni = fechaIni ?? fechaFin.Value.AddDays(-1);

            ViewBag.FechaActual = DateTime.Now.Date;

            List<Tienda> tiendas = new List<Tienda>();
            List<CarrierSLA> carriers = new List<CarrierSLA>();

            try
            {
                using (var db = new iRouteEntities())
                {
                    tiendas = db.Tienda.ToList();
                }

                using (var dbc = new iPickEntities())
                {
                    carriers = dbc.CarrierSLA.Where(c => c.service_id == 1).ToList();
                }

                var metodosCompra = new List<VMMetodoCompra>();
                using (var db = new iRouteEntities())
                {
                    metodosCompra = db.CanalVentaCatalogo
                        .Select(x => new VMMetodoCompra { metodoCompra = x.nombreCanal, valueMetodo = x.id }).ToList();
                }

                ViewBag.FechaHoy = fechaFin?.ToString("yyyy-MM-dd");
                ViewBag.Tiendas = tiendas;
                ViewBag.Carriers = carriers;
                ViewBag.MetodosCompra = metodosCompra;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return View();
        }

        [HttpPost]
        public async Task<JsonResult> OrdenesIPick(DateTime? fechaIni, DateTime? fechaFin, List<int> tiendas, List<string> carriers, List<string> metodos, List<string> metodosCompra, bool primeraCarga = false)
        {
            try
            {
                fechaFin = fechaFin ?? DateTime.Today.AddDays(1);
                fechaIni = fechaIni ?? fechaFin.Value.AddDays(-1);

                var db = new iPickEntities();
                var db2 = new iRouteEntities();
                var db3 = new EOMNotifyEntities();
                var db4 = new iRouteEntities();

                var relCanalVentaTienda = db2.Rel_CanalVentaTienda.ToList();
                var CanalVentaCatalogo = db2.CanalVentaCatalogo.ToList();

                var baseQuery = @"
                   WITH UltimoTSC AS (
                        SELECT *
                        FROM (
                            SELECT *, ROW_NUMBER() OVER (PARTITION BY RequestId ORDER BY CreatedDate DESC) AS rn
                            FROM TrackShipmentCarrier
                        ) t
                        WHERE rn = 1
                    ),
                    UltimoTSDHL AS (
                        SELECT *
                        FROM (
                            SELECT *, ROW_NUMBER() OVER (PARTITION BY RequestId ORDER BY CretedDate DESC) AS rn
                            FROM TrackShipmentDHL
                        ) d
                        WHERE rn = 1
                    ),
                    ContadorOrdenes AS (
                        SELECT 
                            so.ExternalOrderId,
                            COUNT(*) AS total_registros
                        FROM SupplyOrder so
                        GROUP BY so.ExternalOrderId
                    ),
                    GuiasAgrupadas AS (
                        SELECT 
                            st.RequestId,
                            STRING_AGG(st.ShipmentIdentificationNumber, ', ') AS GuiasConcatenadas
                        FROM ShipmentTracking st
                        GROUP BY st.RequestId
                    )
                    SELECT 
                        so.ExternalOrderId as ExternalOrderId,
                        SUBSTRING(SO.ExternalOrderId, CHARINDEX('|', SO.ExternalOrderId) + 1, 100) AS NumeroOrden,
                        DATEADD(HOUR, -1, ss.OrderDate) AS FechaCreacion,
                        so.StartDateSupply as FechaInicio,
                        so.EndDateSupplied as FechaFinal,
                        sosc.ShortName as EstatusSupplyOrder,
                        req.SourceId as TiendaSurte,
                        req.OrderSourceId as TiendaVende,
                        reqec.ShortName as EstatusSurtido,
                        CASE 
                            WHEN so.StatusId = 6 THEN (
                                SELECT TOP 1 g.estatus_gnc
                                FROM RelServicioEstatusGNC rsg
                                JOIN EstatusGNC g ON g.Id = rsg.id_estatus_gnc
                                WHERE rsg.id_servicio = 1
                                  AND TRY_CAST(rsg.id_estatus_servicio AS INT) = so.StatusId
                            )
                            ELSE (
                                SELECT TOP 1 g.estatus_gnc
                                FROM RelServicioEstatusGNC rsg
                                JOIN EstatusGNC g ON g.Id = rsg.id_estatus_gnc
                                WHERE rsg.id_servicio = 1 AND (
                                    rsg.id_estatus_servicio = rec2.EventCodeIPick
                                    OR (rec2.EventCodeIPick IS NULL AND rsg.id_estatus_servicio = rec.EventCodeIPick)
                                    OR (
                                        rec2.EventCodeIPick IS NULL AND rec.EventCodeIPick IS NULL 
                                        AND ga.GuiasConcatenadas IS NOT NULL 
                                        AND rsg.id_estatus_servicio = 'Guia generada'
                                    )
                                    OR (
                                        rec2.EventCodeIPick IS NULL AND rec.EventCodeIPick IS NULL 
                                        AND ga.GuiasConcatenadas IS NULL
                                        AND TRY_CAST(rsg.id_estatus_servicio AS INT) = so.StatusId
                                    )
                                )
                                ORDER BY 
                                    CASE 
                                        WHEN rsg.id_estatus_servicio = rec2.EventCodeIPick THEN 1
                                        WHEN rsg.id_estatus_servicio = rec.EventCodeIPick THEN 2
                                        WHEN rsg.id_estatus_servicio = 'Guia generada' THEN 3
                                        ELSE 4
                                    END
                            )
                        END AS EstatusGNC,
                        REPLACE(req.Description, 'PEDIDO ', '') AS Correo,
                        ss.PayMethod AS MetodoPago,
                        ss.Subtotal as Subtotal,
                        ss.Discount as Descuento,
                        ss.ShippingCosts as Envio,
                        ss.IVA as Iva,
                        ss.Total as Total,
                        ga.GuiasConcatenadas as Guia,
                        csla.carrier_name as Carrier,
                        rec.EventCodeIPick as EventCodeIPick,
                        rec2.EventCodeIPick as EventCodeIPickDHL
                    FROM SupplyOrder SO
                        LEFT JOIN Request req ON req.Id = so.RequestId
                        LEFT JOIN RequestStatusCatalog reqec ON reqec.Id = req.StatusId
                        LEFT JOIN EstatusGNC egnc ON egnc.Id = so.StatusId
                        LEFT JOIN RelServicioEstatusGNC rsegnc ON rsegnc.id = egnc.Id and id_servicio = 1
                        LEFT JOIN SupplyOrderStatusCatalog sosc ON so.StatusId = sosc.Id
                        LEFT JOIN SuppliedSheet ss ON ss.RequestId = so.RequestId
                        LEFT JOIN GuiasAgrupadas ga ON ga.RequestId = so.RequestId
                        -- Eliminado LEFT JOIN directo a ShipmentTracking para evitar duplicados
                        LEFT JOIN CarrierSLA csla ON csla.carrier_id = (
                            SELECT TOP 1 CarrierId 
                            FROM ShipmentTracking st2 
                            WHERE st2.RequestId = so.RequestId 
                            ORDER BY st2.CreatedDate DESC
                        ) AND csla.service_id = 1
                        LEFT JOIN UltimoTSC tsc ON tsc.RequestId = so.RequestId
                        LEFT JOIN UltimoTSDHL tsdhl ON tsdhl.RequestId = so.RequestId
                        LEFT JOIN RelEventCode rec ON rec.EventCode = tsc.EventCode
                        LEFT JOIN RelEventCode rec2 ON rec2.EventCode = tsdhl.EventCode
                        LEFT JOIN ContadorOrdenes contador_ordenes ON contador_ordenes.ExternalOrderId = so.ExternalOrderId
                    WHERE 
                        so.OrderTypeId = 1 
                        AND (
                            (contador_ordenes.total_registros > 1 AND so.RequestQtty = so.SuppliedQtty)
                            OR contador_ordenes.total_registros = 1
                        )
	                AND CAST(DATEADD(HOUR, -1, ss.OrderDate) AS DATE) BETWEEN @FechaIni AND @FechaFin
                ";
                var queryRappi = @"
                WITH UltimoEventoRappi AS (
                    SELECT *,
                           ROW_NUMBER() OVER (PARTITION BY no_pedido ORDER BY create_date DESC) AS rn
                    FROM HistoricoEstatusRappi
                )
                select 
                DISTINCT
                ph.no_pedido as NumeroOrden,
                DATEADD(HOUR, -1, ed.fecha_creacion) AS FechaCreacion,
                ph.acepted_date as FechaInicio,
                ph.last_update as FechaFinal,
                '1198' AS TiendaVende,
                ph.id_tienda_origen AS TiendaSurte,
                lm.description AS Carrier,
                ph.handshake_code AS Guia,
                'Pedido Express' AS Tipo_Servicio,
                ed.email as Correo,
                ph.total_pedido as Total,
                ep.descripcion as Estatus,
                ph.iConvert_auto as DiaSiguiente,
                epr.status_rappi as EstatusRappi
                from PedidoHeader ph
                LEFT JOIN EstatusPedido ep ON ep.id = ph.status_id
                LEFT JOIN (SELECT * FROM UltimoEventoRappi WHERE rn = 1) uer ON uer.no_pedido = ph.no_pedido
                LEFT JOIN EstatusPedidoRappi epr ON epr.id = uer.estatus_rappi
                INNER JOIN ExternalDestination ed ON ed.no_pedido = ph.no_pedido
                LEFT JOIN LastMiller lm ON lm.id = 1
                where ph.status_id NOT IN (8) AND CAST(ed.fecha_creacion AS DATE) BETWEEN @FechaIni AND @FechaFin
                ";
                var queryEOM = @"
                 WITH UltimoEstatusEOM AS (
                    SELECT *,
                           ROW_NUMBER() OVER (
                               PARTITION BY orden_number
                               ORDER BY
                                   CASE 
                                       WHEN OrderStatus IN ('Order Complete') THEN 1
                                       ELSE 2
                                   END,
                                   fecha_creacion DESC
                           ) AS rn,
                           MIN(fecha_creacion) OVER (PARTITION BY orden_number) AS fecha_orden
                    FROM EOMNotification_Header
                    WHERE order_type = 'pickup'
                    AND orden_number NOT IN (
		                SELECT
			                no_pedido
		                FROM [iRoute].[dbo].[PedidoHeader]
		                WHERE CAST(create_date AS DATE) BETWEEN @FechaIni AND @FechaFin
	                )
                )
                SELECT a.*, hpu.canal_venta
                FROM UltimoEstatusEOM a
                INNER JOIN [dbo].[EOMNotification_HeaderPickUp] hpu ON hpu.OrderNumber = a.orden_number
                WHERE a.rn = 1
                  AND CAST(hpu.OrderDate AS DATE) BETWEEN @FechaIni AND @FechaFin
                ";
                var queryAlterno = @"
                    SELECT 
                        ph.no_pedido AS NumeroOrden,
                        ph.create_date AS FechaCreacion,
                        ph.last_update AS FechaFinal,
                        ph.id_tienda_origen AS TiendaOrigen,
	                    ti.description AS TiendaDescripcion,
                        epa.descripcion AS Estatus,
                        ph.total_pedido AS Total
                    FROM PedidoHeader_Alterno ph
                    INNER JOIN Tienda ti ON ph.id_tienda_origen = ti.store_code
                    INNER JOIN EstatusPedido_Alterno epa ON ph.status_id = epa.id
                    WHERE ph.status_id = 9
                    AND CAST(ph.last_update AS DATE) BETWEEN @FechaIni AND @FechaFin
                ";

                // Funciones para construir condiciones
                Func<string, string, string, string> construirCondiciones = (string tiendaCol, string carrierCol, string metCom) =>
                {
                    if (primeraCarga) return ""; // No aplicar filtros si es la primera carga

                    var condiciones = "";

                    if (tiendas?.Any() == true)
                        condiciones += $" AND {tiendaCol} IN ({string.Join(",", tiendas)})";

                    if (carriers?.Any() == true)
                    {
                        var includeNulls = carriers.Contains("__SIN_CARRIER__");
                        var carrierValues = carriers
                            .Where(c => c != "__SIN_CARRIER__")
                            .Select(c => $"'{c.Replace("'", "''")}'")
                            .ToList();

                        if (carrierValues.Any() && includeNulls)
                        {
                            condiciones += $" AND ({carrierCol} IN ({string.Join(",", carrierValues)}) OR {carrierCol} IS NULL)";
                        }
                        else if (carrierValues.Any())
                        {
                            condiciones += $" AND {carrierCol} IN ({string.Join(",", carrierValues)})";
                        }
                        else if (includeNulls)
                        {
                            condiciones += $" AND {carrierCol} IS NULL";
                        }
                    }

                    if (metodosCompra?.Any() != true)
                        return condiciones;

                    // Filtro por método de compra (sales_channel)
                    List<int> idsParaFiltro;

                    if (metodosCompra?.Any() == true)
                    {
                        // Si hay metodosCompra seleccionados, usar esos IDs
                        idsParaFiltro = metodosCompra.Select(int.Parse).ToList();
                    }
                    else
                    {
                        // Si no hay metodosCompra, usar todos los IDs de CanalVentaCatalogo
                        idsParaFiltro = CanalVentaCatalogo.Select(c => c.id).ToList();
                    }

                    // Aplicar el filtro IN para sales_channel
                    if (idsParaFiltro.Any())
                    {
                        condiciones += $" AND {metCom} IN ({string.Join(",", idsParaFiltro)})";
                    }

                    return condiciones;
                };
                // Versión para Pedidos Express
                Func<string, string, string, string> construirCondicionesRappiFinal = (string tiendaCol, string carrierCol, string metCom) =>
                {
                    if (primeraCarga) return "";

                    var condiciones = "";

                    // Filtro por tiendas
                    if (tiendas?.Any() == true)
                        condiciones += $" AND {tiendaCol} IN ({string.Join(",", tiendas)})";

                    // Filtro por carriers
                    if (carriers?.Any() == true)
                    {
                        var includeNulls = carriers.Contains("__SIN_CARRIER__");
                        var carrierValues = carriers
                            .Where(c => c != "__SIN_CARRIER__")
                            .Select(c => $"'{c.Replace("'", "''")}'")
                            .ToList();

                        if (carrierValues.Any() && includeNulls)
                        {
                            condiciones += $" AND ({carrierCol} IN ({string.Join(",", carrierValues)}) OR {carrierCol} IS NULL)";
                        }
                        else if (carrierValues.Any())
                        {
                            condiciones += $" AND {carrierCol} IN ({string.Join(",", carrierValues)})";
                        }
                        else if (includeNulls)
                        {
                            condiciones += $" AND {carrierCol} IS NULL";
                        }
                    }

                    // Filtro especial para método de compra
                    if (metodosCompra?.Any() != true)
                        return condiciones;

                    // Filtro por método de compra (sales_channel)
                    List<int> idsParaFiltro;

                    if (metodosCompra?.Any() == true)
                    {
                        // Si hay metodosCompra seleccionados, usar esos IDs
                        idsParaFiltro = metodosCompra.Select(int.Parse).ToList();
                    }
                    else
                    {
                        // Si no hay metodosCompra, usar todos los IDs de CanalVentaCatalogo
                        idsParaFiltro = CanalVentaCatalogo.Select(c => c.id).ToList();
                    }

                    // Aplicar el filtro IN para sales_channel
                    if (idsParaFiltro.Any())
                    {
                        condiciones += $" AND {metCom} IN ({string.Join(",", idsParaFiltro)})";
                    }

                    return condiciones;
                };
                // Versión actualizada para PickUp con canal_venta
                Func<string, string, string, string> construirCondicionesSoloTienda = (tiendaCol, canalVentaCol, metCom) =>
                {
                    if (primeraCarga) return "";

                    var condiciones = "";

                    // Filtro por tiendas
                    if (tiendas?.Any() == true)
                        condiciones += $" AND {tiendaCol} IN ({string.Join(",", tiendas)})";

                    // Filtro por método de compra
                    if (metodosCompra?.Any() != true)
                        return condiciones;

                    // Convertir a enteros para facilitar el manejo
                    var idsSeleccionados = metodosCompra.Select(int.Parse).ToList();
                    var idsSeleccionadosStr = string.Join(",", idsSeleccionados);

                    // Obtener las tiendas que tienen canales específicos asignados
                    var tiendasConCanal = relCanalVentaTienda
                        .Where(r => idsSeleccionados.Contains(r.canal_venta_id))
                        .Select(r => r.tienda_id)
                        .Distinct()
                        .ToList();

                    // Obtener canales que NO tienen tiendas específicas asignadas (como el canal 4 "En tienda")
                    var canalesSinTiendaEspecifica = idsSeleccionados
                        .Where(id => !relCanalVentaTienda.Any(r => r.canal_venta_id == id))
                        .ToList();

                    // Construir condiciones para la lógica de relCanalVentaTienda
                    var condicionesLista = new List<string>();

                    // Si hay tiendas con canales específicos, agregar condición IN
                    if (tiendasConCanal.Any())
                    {
                        var tiendasStr = string.Join(",", tiendasConCanal.Select(t => $"'{t}'"));
                        condicionesLista.Add($"{metCom} IN ({tiendasStr})");
                    }

                    // Si hay canales sin tiendas específicas, agregar condición NOT IN
                    if (canalesSinTiendaEspecifica.Any())
                    {
                        // Obtener todas las tiendas que SÍ tienen canales específicos asignados
                        var todasTiendasConCanalEspecifico = relCanalVentaTienda
                            .Select(r => r.tienda_id)
                            .Distinct()
                            .ToList();

                        if (todasTiendasConCanalEspecifico.Any())
                        {
                            var tiendasExcluidasStr = string.Join(",", todasTiendasConCanalEspecifico.Select(t => $"'{t}'"));
                            condicionesLista.Add($"{metCom} NOT IN ({tiendasExcluidasStr})");
                        }
                    }

                    // Combinar las condiciones de relCanalVentaTienda
                    string condicionRelTienda = "";
                    if (condicionesLista.Any())
                    {
                        if (condicionesLista.Count == 1)
                        {
                            condicionRelTienda = condicionesLista[0];
                        }
                        else
                        {
                            condicionRelTienda = $"({string.Join(" OR ", condicionesLista)})";
                        }
                    }

                    // LÓGICA PRINCIPAL: Primero canal_venta, luego fallback a relCanalVentaTienda
                    if (!string.IsNullOrEmpty(condicionRelTienda))
                    {
                        // Si canal_venta NO es nulo, filtrar directamente por canal_venta
                        // Si canal_venta ES nulo, usar la lógica de relCanalVentaTienda
                        condiciones += $" AND (({canalVentaCol} IS NOT NULL AND {canalVentaCol} IN ({idsSeleccionadosStr})) OR ({canalVentaCol} IS NULL AND {condicionRelTienda}))";
                    }
                    else
                    {
                        // Solo filtrar por canal_venta si no hay condiciones de relCanalVentaTienda
                        condiciones += $" AND {canalVentaCol} IN ({idsSeleccionadosStr})";
                    }

                    return condiciones;
                };

                var queryPrincipal = baseQuery + construirCondiciones("req.SourceId", "csla.carrier_name", "ss.SalesChannel") + " ORDER BY FechaCreacion DESC";
                var queryRappiCompleta = queryRappi + construirCondicionesRappiFinal("ph.id_tienda_origen", "lm.description", "ph.sales_channel") + " ORDER BY DATEADD(HOUR, -1, ed.fecha_creacion) DESC";
                var queryEOMcompleto = queryEOM + construirCondicionesSoloTienda("a.affiliate_externalid", "hpu.canal_venta", "a.affiliate_externalid") + " ORDER BY a.fecha_orden DESC";

                // Ejecución de tareas SQL de manera paralela
                var ipickTask = db.Database.SqlQuery<VMPickPack>(queryPrincipal, new SqlParameter("@FechaIni", fechaIni), new SqlParameter("@FechaFin", fechaFin)).ToListAsync();
                var rappiTask = db2.Database.SqlQuery<VMRappi>(queryRappiCompleta, new SqlParameter("@FechaIni", fechaIni), new SqlParameter("@FechaFin", fechaFin)).ToListAsync();
                var eomTask = db3.Database.SqlQuery<VMeom>(queryEOMcompleto, new SqlParameter("@FechaIni", fechaIni), new SqlParameter("@FechaFin", fechaFin)).ToListAsync();
                var alternoTask = db4.Database.SqlQuery<VMEnEspera>(queryAlterno,new SqlParameter("@FechaIni", fechaIni),new SqlParameter("@FechaFin", fechaFin)).ToListAsync();

                // Manejo de errores individuales
                var tasks = new List<Task>
                {
                    ipickTask.ContinueWith(t =>
                    {
                        if (t.IsFaulted) return new List<VMPickPack>();
                        return t.Result;
                    }),
                    rappiTask.ContinueWith(t =>
                    {
                        if (t.IsFaulted) return new List<VMRappi>();
                        return t.Result;
                    }),
                    eomTask.ContinueWith(t =>
                    {
                        if (t.IsFaulted) return new List<VMeom>();
                        return t.Result;
                    }),
                    alternoTask.ContinueWith(t =>
                    {
                        if (t.IsFaulted) return new List<VMEnEspera>();
                        return t.Result;
                    })
                };

                await Task.WhenAll(tasks); // Esperar todas las tareas

                var result = ipickTask.Result;
                var rappiResult = rappiTask.Result;
                var eomResult = eomTask.Result;
                var alternoResult = alternoTask.Result;

                // ===================== FECHA ACTUAL =====================
                var hoy = DateTime.Today;

                // ===================== OBTENER ORDENES UTF =====================
                var utfOrders = await _utfService.ObtenerPedidosUTF(
                    fechaIni.Value,
                    fechaFin.Value,
                    null,
                    null
                );

                // ===================== SET DE TODAS LAS ÓRDENES UTF (INCLUYE HOY) =====================
                var utfOrdenesSet = new HashSet<string>(
                    utfOrders.Select(x => x.orden)
                );

                // ===================== ELIMINAR DE iPick LAS ÓRDENES QUE EXISTEN EN UTF =====================
                result = result
                    .Where(r => !utfOrdenesSet.Contains(r.NumeroOrden))
                    .ToList();

                // ===================== FILTRAR UTF (EXCLUIR ÓRDENES DEL DÍA ACTUAL) =====================
                var utfOrdersSinHoy = utfOrders
                    .Where(x => x.fecha_orden == null || x.fecha_orden.Value.Date != hoy)
                    .ToList();

                // ===================== MAPEO UTF =====================
                var ipickNumeros = new HashSet<string>(
                    result.Select(r => r.NumeroOrden)
                );

                var utfAsUtf = utfOrdersSinHoy
                    // Solo agregar UTF que no existan en iPick
                    .Where(x => !ipickNumeros.Contains(x.orden))
                    .Select(x => new VMPickPack
                    {
                        ExternalOrderId = x.orden,
                        NumeroOrden = x.orden,
                        FechaCreacion = x.fecha_orden ?? fechaIni.Value,
                        FechaInicio = null,
                        FechaFinal = null,
                        EstatusSupplyOrder = "UTF",
                        EstatusGNC = x.estatus,
                        TiendaSurte = x.tienda_origen,
                        TiendaVende = x.tienda_origen,
                        Correo = x.cliente_correo,
                        MetodoPago = x.metodo_pago,
                        Subtotal = x.total_orden,
                        Total = x.total_orden,
                        Guia = null,
                        Carrier = "UTF",
                        EventCodeIPick = null,
                        EventCodeIPickDHL = null
                    })
                    .ToList();

                // ===================== MERGE FINAL =====================
                result.AddRange(utfAsUtf);


                // Filtrado por métodos
                if (metodos?.Any() == true)
                {
                    if (!metodos.Contains("Estandar"))
                    {
                        result = new List<VMPickPack>();
                    }

                    if (!metodos.Contains("Express"))
                    {
                        rappiResult = new List<VMRappi>();
                    }

                    if (!metodos.Contains("Recoger en tienda"))
                    {
                        eomResult = new List<VMeom>();
                    }
                }
                // ******************************** VARIABLES PARA ORDENES EN ESPERA DE CONVERSION *********************************** 
                int alternoTotal = alternoResult.Count;

                // ******************************** VARIABLES PARA ORDENES EN IPICK *********************************** 

                int EnSurtido = result.Count(x => x.EstatusGNC == "Pendiente");
                int EnTransito = result.Count(x => x.EstatusGNC == "Recolectada");
                int Entregadas = result.Count(x => x.EstatusGNC == "Entregada");
                int Canceladas = result.Count(x => x.EstatusGNC == "Cancelada" || x.EstatusGNC == "Devolucion");
                int surtidas = result.Count(x => x.EstatusGNC == "Con guia");

                var tiempos = result
                    .Where(x => x.FechaInicio.HasValue && x.FechaFinal.HasValue)
                    .Select(x =>
                    {
                        var inicio = x.FechaInicio.Value;
                        var final = x.FechaFinal.Value;

                        if (final < inicio)
                        {
                            final = final.AddHours(1); // Sumar 1 hora si la fecha final es menor
                        }

                        return (final - inicio).TotalMinutes;
                    })
                    .Where(t => t > 0)
                    .ToList();

                double promedio = tiempos.Any() ? tiempos.Average() : 0;
                double minimo = tiempos.Any() ? tiempos.Min() : 0;
                double maximo = tiempos.Any() ? tiempos.Max() : 0;
                int sinTiempos = result.Count(x => !x.FechaInicio.HasValue || !x.FechaFinal.HasValue);
                bool superaUmbral = promedio > 120;
                // Distribución de tiempos por rango
                var distribucion = new Dictionary<string, int>
                {
                    ["< 15 min"] = tiempos.Count(t => t < 15),
                    ["15–30 min"] = tiempos.Count(t => t >= 15 && t <= 30),
                    ["31–60 min"] = tiempos.Count(t => t > 30 && t <= 60),
                    ["61–120 min"] = tiempos.Count(t => t > 60 && t <= 120),
                    ["> 120 min"] = tiempos.Count(t => t > 120)
                };

                // Porcentaje SLA <= 2 horas (120 minutos)
                double porcentajeSLA = tiempos.Any() ? (tiempos.Count(t => t <= 120) * 100.0 / tiempos.Count) : 0;

                // Desviación estándar
                double desviacion = 0;
                if (tiempos.Any())
                {
                    desviacion = Math.Sqrt(tiempos.Sum(t => Math.Pow(t - promedio, 2)) / tiempos.Count);
                }

                // Top 5 tiendas más lentas por promedio de tiempo
                var topTiendasLentas = result
                    .Where(x => x.FechaInicio.HasValue && x.FechaFinal.HasValue)
                    .GroupBy(x => x.TiendaSurte)
                    .Select(g => new
                    {
                        Tienda = g.Key,
                        TiempoPromedio = Math.Round(g.Average(x => (x.FechaFinal.Value - x.FechaInicio.Value).TotalMinutes), 1),
                        Ordenes = g.Count()
                    })
                    .Where(x => x.TiempoPromedio > 0)
                    .OrderByDescending(x => x.TiempoPromedio)
                    .Take(5)
                    .ToList();

                // ***************************************************** VARIABLES PARA ORDENES EN IROUTE ( RAPPI ) ***************************************

                // ENTREGA EXPRESS MISMO DIA
                var rappiMismoDia = rappiResult.Where(x => x.DiaSiguiente != true).ToList();
                int rappiTotalmd = rappiMismoDia.Count;

                int rappiPendientes = rappiMismoDia.Count(x => x.Estatus == "Ordenado" || x.Estatus == "Aceptado" || x.Estatus == "Valido" || x.Estatus == "En validacion de asignacion");
                int rappiConGuia = rappiMismoDia.Count(x => x.Estatus == "CreadoRappi_EOM");
                int rappiEnTransito = rappiMismoDia.Count(x => x.Estatus == "En transito");
                int rappiEntregadas = rappiMismoDia.Count(x => x.Estatus == "Terminado");
                int rappiCanceladas = rappiMismoDia.Count(x => x.Estatus == "Cancelado" || x.Estatus == "Rechazado" || x.Estatus == "Recuperado");

                // ENTREGA EXPRESS DIA SIGUIENTE
                var rappiDiaSiguiente = rappiResult.Where(x => x.DiaSiguiente == true).ToList();
                int rappiTotalds = rappiDiaSiguiente.Count;

                int rappiPendientesDS = rappiDiaSiguiente.Count(x => x.Estatus == "Ordenado" || x.Estatus == "Aceptado" || x.Estatus == "Valido" || x.Estatus == "En validacion de asignacion");
                int rappiConGuiaDS = rappiDiaSiguiente.Count(x => x.Estatus == "CreadoRappi_EOM");
                int rappiEnTransitoDS = rappiDiaSiguiente.Count(x => x.Estatus == "En transito");
                int rappiEntregadasDS = rappiDiaSiguiente.Count(x => x.Estatus == "Terminado");
                int rappiCanceladasDS = rappiDiaSiguiente.Count(x => x.Estatus == "Cancelado" || x.Estatus == "Rechazado" || x.Estatus == "Recuperado");

                // ********************************* VARIABLES PARA ORDENES EN EOM ( PICKUP ) *****************************************************
                int eomTotal = eomResult.Count;

                int EnSurtidoEOM = eomResult.Count(x => x.OrderStatus == "Ordered");
                int EnTransitoEOM = 0;
                int EntregadasEOM = eomResult.Count(x => x.OrderStatus == "Order Complete");
                int surtidasEOM = eomResult.Count(x => x.OrderStatus == "Partially Complete - Shipping Pending");
                int canceladasEOM = eomResult.Count(x => x.OrderStatus == "Order Cancelled");

                return new JsonResult
                {
                    Data = new
                    {
                        // *************ENVIO ESTANDAR*************
                        total = result.Count,
                        totCom = Entregadas,
                        enTransito = EnTransito,
                        enSurtido = EnSurtido,
                        cancel = Canceladas,
                        conguia = surtidas,
                        promedio = Math.Round(promedio, 1),
                        minimo = Math.Round(minimo, 1),
                        maximo = Math.Round(maximo, 1),
                        sinTiempos,
                        superaUmbral,
                        desviacion = Math.Round(desviacion, 2),
                        sla30 = Math.Round(porcentajeSLA, 1),
                        distribucion,
                        topTiendasLentas,
                        // MISMO DIA
                        rappiMismoDia,
                        rappiTotalmd,
                        rappiPendientes,
                        rappiConGuia,
                        rappiEnTransito,
                        rappiEntregadas,
                        rappiCanceladas,
                        // DIA SIGUIENTE
                        rappiDiaSiguiente,
                        rappiTotalds,
                        rappiPendientesDS,
                        rappiConGuiaDS,
                        rappiEnTransitoDS,
                        rappiEntregadasDS,
                        rappiCanceladasDS,
                        // EOM PICKUP
                        eomTotal,
                        EnSurtidoEOM,
                        EnTransitoEOM,
                        EntregadasEOM,
                        surtidasEOM,
                        canceladasEOM,
                        data = result,
                        dataRappi = rappiResult,
                        dataEOM = eomResult,
                        dataEnEspera = alternoResult,
                        alternoTotal
                    },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    MaxJsonLength = int.MaxValue
                };
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ReporteNegados()
        {
            return View();
        }

        public ActionResult ReporteAdeudo()
        {
            DateTime fechaIni = new DateTime();
            DateTime fechaFin = new DateTime();

            if (vgFechaIni2.Date.ToString("d") != "01/01/0001" && vgFechaIni2 != null)
            {
                fechaFin = DateTime.Today.AddDays(1);
                fechaIni = DateTime.Today.AddDays(-7);
            }
            else
            {
                fechaFin = DateTime.Today.AddDays(1);
                fechaIni = DateTime.Today.AddDays(-7);
            }

            List<ATARI_LOCATION_REGION_ZONE_V> tiendas = new List<ATARI_LOCATION_REGION_ZONE_V>();
            List<ATARI_LOCATION_REGION_ZONE_V> zonas = new List<ATARI_LOCATION_REGION_ZONE_V>();
            List<ATARI_LOCATION_REGION_ZONE_V> regiones = new List<ATARI_LOCATION_REGION_ZONE_V>();

            try
            {
                using (var db2 = new me_xpr_01Entities())
                {
                    tiendas = db2.ATARI_LOCATION_REGION_ZONE_V
                        .GroupBy(z => z.location_code)
                        .Select(g => g.FirstOrDefault())
                        .OrderBy(z => z.location_code)
                        .ToList();

                    zonas = db2.ATARI_LOCATION_REGION_ZONE_V
                        .GroupBy(z => z.Zona)
                        .Select(g => g.FirstOrDefault())
                        .OrderBy(z => z.Zona)
                        .ToList();

                    regiones = db2.ATARI_LOCATION_REGION_ZONE_V
                          .GroupBy(r => r.Region)
                          .Select(g => g.FirstOrDefault())
                          .OrderBy(r => r.Region)
                          .ToList();
                }

                ViewBag.FechaIni = "" + fechaIni.Year.ToString() + "-" + fechaIni.Month.ToString("D2") + "-" + fechaIni.Day.ToString("D2");
                ViewBag.FechaFin = "" + fechaFin.Year.ToString() + "-" + fechaFin.Month.ToString("D2") + "-" + fechaFin.Day.ToString("D2");
                ViewBag.Tiendas = tiendas;
                ViewBag.Zonas = zonas;
                ViewBag.Regiones = regiones;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> BuscarOrdenesAdeudo(InventarioFiltro filtros)
        {
            try
            {
                using (var db = new iRouteEntities())
                {
                    string baseQuery = @"
                    SELECT
                        ph.rappi_order_id AS rappi_order_id,
                        ph.no_pedido AS NumeroOrden,
                        ph.id_tienda_origen AS TiendaSurte,
                        ph.cantidad_articulos AS Articulos,
                        ph.total_pedido AS Monto,
                        ph.create_date AS FechaCreacion,
                        ph.last_update AS FechaSurtido,
                        lc.motivo AS MotivoCancelacion,
                        lc.fecha AS FechaCancelacion,
                        ph.DevolucionPOS AS Devuelto
                    FROM PedidoHeader ph
                    JOIN (
                        SELECT no_pedido, MAX(create_date) AS MaxFecha
                        FROM HistoricoEstatusRappi
                        WHERE estatus_rappi = '9'
                        GROUP BY no_pedido
                    ) her_max 
                        ON ph.no_pedido = her_max.no_pedido
                    JOIN HistoricoEstatusRappi her
                        ON her.no_pedido = her_max.no_pedido
                        AND her.create_date = her_max.MaxFecha
                    LEFT JOIN (
                        SELECT no_pedido, MAX(fecha) AS MaxFecha
                        FROM LogCancelacion
                        WHERE motivo <> 'Cancelacion total por tienda'
                        GROUP BY no_pedido
                    ) lc_max 
                        ON ph.no_pedido = lc_max.no_pedido
                    LEFT JOIN LogCancelacion lc 
                        ON ph.no_pedido = lc.no_pedido 
                        AND lc.fecha = lc_max.MaxFecha
                    JOIN EstatusPedido ep 
                        ON ph.status_id = ep.id
                    WHERE ph.status_id IN (9, 12, 7, 10)
                    ";

                    if (filtros.Tiendas?.Any() == true)
                        baseQuery += $" AND ph.id_tienda_origen IN ({string.Join(",", filtros.Tiendas)})";

                    if (!string.IsNullOrEmpty(filtros.FechaDesde) && !string.IsNullOrEmpty(filtros.FechaHasta))
                    {
                        DateTime fechaIni = DateTime.Parse(filtros.FechaDesde);
                        DateTime fechaFin = DateTime.Parse(filtros.FechaHasta);
                        baseQuery += $" AND ph.create_date BETWEEN '{fechaIni:yyyy-MM-dd}' AND '{fechaFin:yyyy-MM-dd}'";
                    }

                    var resultado = await db.Database.SqlQuery<OrdenesAdeudo>(baseQuery).ToListAsync();

                    // Procesar SOAP async solo para Devuelto == null
                    var tareas = resultado
                        .Where(orden => orden.Devuelto == null)
                        .Select(async orden =>
                        {
                            try
                            {
                                var soapOrden = await ObtenerOrdenSOAPAsync(orden.NumeroOrden);
                                var items = soapOrden?.order?.orderItems?.item;

                                orden.Devuelto = items != null && items.All(i =>
                                    i.ItemStatus.Equals("Item Return Received", StringComparison.OrdinalIgnoreCase));
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine($"Error SOAP para orden {orden.NumeroOrden}: {ex.Message}");
                            }
                        });

                    await Task.WhenAll(tareas);

                    var totalOrdenes = resultado.Count;
                    var totalLiberadas = resultado.Count(x => x.Devuelto == true);
                    var totalAdeudo = resultado.Count(x => x.Devuelto != true);

                    return JsonLarge(new
                    {
                        success = true,
                        res = resultado,
                        TotalOrdenes = totalOrdenes,
                        TotalLiberadas = totalLiberadas,
                        TotalAdeudo = totalAdeudo
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, mensaje = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // SOAP asincrónico
        private async Task<OrderServ.Orders> ObtenerOrdenSOAPAsync(string no_pedido)
        {
            try
            {
                OrderServ.GetConfiguration conf = new OrderServ.GetConfiguration();
                var client_name = conf.GetClientName_EOM();
                var guid_soap = conf.GetGUID_EOM();

                OrderServiceSoapClient client = new OrderServiceSoapClient();
                var exist = await client.GetOrderByOrderNumberAsync(client_name, guid_soap, no_pedido, ""); // async
                string xml = exist.OuterXml;

                var serializer = new XmlSerializer(typeof(OrderServ.Orders));
                using (TextReader reader = new StringReader(xml))
                {
                    return (OrderServ.Orders)serializer.Deserialize(reader);
                }
            }
            catch
            {
                return null;
            }
        }

        public ActionResult VentasxWa()
        {
            var whatsaapAndTeleperformance = new List<int>
                    {
                        2, 3
                    };

            DateTime fechaIni = new DateTime();
            DateTime fechaFin = new DateTime();

            if (vgFechaIni2.Date.ToString("d") != "01/01/0001" && vgFechaIni2 != null)
            {
                fechaFin = DateTime.Today.AddDays(1);
                fechaIni = DateTime.Today.AddDays(-7);
            }
            else
            {
                fechaFin = DateTime.Today.AddDays(1);
                fechaIni = DateTime.Today.AddDays(-7);
            }

            try
            {
                ViewBag.FechaIni = "" + fechaIni.Year.ToString() + "-" + fechaIni.Month.ToString("D2") + "-" + fechaIni.Day.ToString("D2");
                ViewBag.FechaFin = "" + fechaFin.Year.ToString() + "-" + fechaFin.Month.ToString("D2") + "-" + fechaFin.Day.ToString("D2");

                using (var db = new iRouteEntities())
                {
                    var vlMetodoCompra = new List<SelectListItem>();
                    //vlMetodoCompra.Add(new SelectListItem { Value = "", Text = "Todos" });
                    var lista_canal = db.CanalVentaCatalogo.Where(x => whatsaapAndTeleperformance.Contains(x.id)).ToList();
                    foreach (var item in lista_canal)
                    {
                        vlMetodoCompra.Add(new SelectListItem { Value = item.nombreCanal, Text = item.nombreCanal });
                    }
                    ViewBag.MetodosCompra = vlMetodoCompra;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> OrdenesWhatsApp(string fechaIni, string fechaFin, string metodo_compra)
        {
            try
            {
                // Convertir strings YYYY-MM-DD a DateTime
                DateTime fechaInicio = DateTime.ParseExact(fechaIni, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                DateTime fechaFinal = DateTime.ParseExact(fechaFin, "yyyy-MM-dd", CultureInfo.InvariantCulture);

                var db = new iPickEntities();
                var db2 = new iRouteEntities();
                var db3 = new EOMNotifyEntities();

                // =============== CONSULTA CATALOGOS ===============
                var CanalVentaCatalogo = db2.CanalVentaCatalogo.Where(x => x.nombreCanal == metodo_compra).FirstOrDefault();
                var idTienda = CanalVentaCatalogo.id == 3
                    ? 1198
                    : db2.Rel_CanalVentaTienda
                    .Where(x => x.canal_venta_id == CanalVentaCatalogo.id)
                    .Select(x => x.tienda_id)
                    .FirstOrDefault();


                // =============== CONSULTA IPICK (Shipping) SOLO WHATSAPP ===============
                var queryIPick = $@"
                    WITH UltimoTSC AS (
                        SELECT *
                        FROM (
                            SELECT *, ROW_NUMBER() OVER (PARTITION BY RequestId ORDER BY CreatedDate DESC) AS rn
                            FROM TrackShipmentCarrier
                        ) t
                        WHERE rn = 1
                    ),
                    UltimoTSDHL AS (
                        SELECT *
                        FROM (
                            SELECT *, ROW_NUMBER() OVER (PARTITION BY RequestId ORDER BY CretedDate DESC) AS rn
                            FROM TrackShipmentDHL
                        ) d
                        WHERE rn = 1
                    ),
                    ContadorOrdenes AS (
                        SELECT 
                            so.ExternalOrderId,
                            COUNT(*) AS total_registros
                        FROM SupplyOrder so
                        GROUP BY so.ExternalOrderId
                    ),
                    GuiasAgrupadas AS (
                        SELECT 
                            st.RequestId,
                            STRING_AGG(st.ShipmentIdentificationNumber, ', ') AS GuiasConcatenadas
                        FROM ShipmentTracking st
                        GROUP BY st.RequestId
                    )
                    SELECT 
                        so.ExternalOrderId as ExternalOrderId,
                        SUBSTRING(SO.ExternalOrderId, CHARINDEX('|', SO.ExternalOrderId) + 1, 100) AS NumeroOrden,
                        ss.OrderDate as FechaCreacion,
                        so.StartDateSupply as FechaInicio,
                        so.EndDateSupplied as FechaFinal,
                        sosc.ShortName as EstatusSupplyOrder,
                        req.SourceId as TiendaSurte,
                        req.OrderSourceId as TiendaVende,
                        reqec.ShortName as EstatusSurtido,
                        (
                            SELECT TOP 1 g.estatus_gnc
                            FROM RelServicioEstatusGNC rsg
                            JOIN EstatusGNC g ON g.Id = rsg.id_estatus_gnc
                            WHERE rsg.id_servicio = 1 AND (
                                rsg.id_estatus_servicio = rec2.EventCodeIPick
                                OR (rec2.EventCodeIPick IS NULL AND rsg.id_estatus_servicio = rec.EventCodeIPick)
                                OR (
                                    rec2.EventCodeIPick IS NULL AND rec.EventCodeIPick IS NULL 
                                    AND ga.GuiasConcatenadas IS NOT NULL 
                                    AND rsg.id_estatus_servicio = 'Guia generada'
                                )
                                OR (
                                    rec2.EventCodeIPick IS NULL AND rec.EventCodeIPick IS NULL 
                                    AND ga.GuiasConcatenadas IS NULL
                                    AND TRY_CAST(rsg.id_estatus_servicio AS INT) = so.StatusId
                                )
                            )
                            ORDER BY 
                                CASE 
                                    WHEN rsg.id_estatus_servicio = rec2.EventCodeIPick THEN 1
                                    WHEN rsg.id_estatus_servicio = rec.EventCodeIPick THEN 2
                                    WHEN rsg.id_estatus_servicio = 'Guia generada' THEN 3
                                    ELSE 4
                                END
                        ) AS EstatusGNC,
                        REPLACE(req.Description, 'PEDIDO ', '') AS Correo,
                        ss.PayMethod AS MetodoPago,
                        ss.Subtotal as Subtotal,
                        ss.Discount as Descuento,
                        ss.ShippingCosts as Envio,
                        ss.IVA as Iva,
                        ss.Total as Total,
                        ga.GuiasConcatenadas as Guia,
                        csla.carrier_name as Carrier,
                        rec.EventCodeIPick as EventCodeIPick,
                        rec2.EventCodeIPick as EventCodeIPickDHL
                    FROM SupplyOrder SO
                        LEFT JOIN Request req ON req.Id = so.RequestId
                        LEFT JOIN RequestStatusCatalog reqec ON reqec.Id = req.StatusId
                        LEFT JOIN EstatusGNC egnc ON egnc.Id = so.StatusId
                        LEFT JOIN RelServicioEstatusGNC rsegnc ON rsegnc.id = egnc.Id and id_servicio = 1
                        LEFT JOIN SupplyOrderStatusCatalog sosc ON so.StatusId = sosc.Id
                        LEFT JOIN SuppliedSheet ss ON ss.RequestId = so.RequestId
                        LEFT JOIN GuiasAgrupadas ga ON ga.RequestId = so.RequestId
                        -- Eliminado LEFT JOIN directo a ShipmentTracking para evitar duplicados
                        LEFT JOIN CarrierSLA csla ON csla.carrier_id = (
                            SELECT TOP 1 CarrierId 
                            FROM ShipmentTracking st2 
                            WHERE st2.RequestId = so.RequestId 
                            ORDER BY st2.CreatedDate DESC
                        ) AND csla.service_id = 1
                        LEFT JOIN UltimoTSC tsc ON tsc.RequestId = so.RequestId
                        LEFT JOIN UltimoTSDHL tsdhl ON tsdhl.RequestId = so.RequestId
                        LEFT JOIN RelEventCode rec ON rec.EventCode = tsc.EventCode
                        LEFT JOIN RelEventCode rec2 ON rec2.EventCode = tsdhl.EventCode
                        LEFT JOIN ContadorOrdenes contador_ordenes ON contador_ordenes.ExternalOrderId = so.ExternalOrderId
                    WHERE 
                        so.OrderTypeId = 1 
                        AND (
                            (contador_ordenes.total_registros > 1 AND so.RequestQtty = so.SuppliedQtty)
                            OR contador_ordenes.total_registros = 1
                        )
	                AND CAST(ss.OrderDate AS DATE) BETWEEN @FechaIni AND @FechaFin
                    AND SS.SalesChannel = {CanalVentaCatalogo.id}
                    ORDER BY FechaCreacion DESC
                ";

                // =============== CONSULTA RAPPI (Express) SOLO WHATSAPP ===============
                var queryRappi = $@"
                WITH UltimoEventoRappi AS (
                    SELECT *,
                           ROW_NUMBER() OVER (PARTITION BY no_pedido ORDER BY create_date DESC) AS rn
                    FROM HistoricoEstatusRappi
                )
                select 
                DISTINCT
                ph.no_pedido as NumeroOrden,
                ph.create_date as FechaCreacion,
                ph.acepted_date as FechaInicio,
                ph.last_update as FechaFinal,
                '1198' AS TiendaVende,
                ph.id_tienda_origen AS TiendaSurte,
                lm.description AS Carrier,
                ph.handshake_code AS Guia,
                'Pedido Express' AS Tipo_Servicio,
                ed.email as Correo,
                ph.total_pedido as Total,
                ep.descripcion as Estatus,
                ph.iConvert_auto as DiaSiguiente,
                epr.status_rappi as EstatusRappi
                from PedidoHeader ph
                LEFT JOIN EstatusPedido ep ON ep.id = ph.status_id
                LEFT JOIN (SELECT * FROM UltimoEventoRappi WHERE rn = 1) uer ON uer.no_pedido = ph.no_pedido
                LEFT JOIN EstatusPedidoRappi epr ON epr.id = uer.estatus_rappi
                LEFT JOIN ExternalDestination ed ON ed.no_pedido = ph.no_pedido
                LEFT JOIN LastMiller lm ON lm.id = 1
                WHERE ph.status_id NOT IN (7,8)
                AND ph.sales_channel = {CanalVentaCatalogo.id}
                AND CAST(ed.fecha_creacion AS DATE) BETWEEN @FechaIni AND @FechaFin
                ORDER BY ph.create_date DESC
                ";

                // =============== CONSULTA EOM (Pickup) SOLO WHATSAPP ===============
                var queryEOM = $@"
                WITH UltimoEstatusEOM AS (
                    SELECT *,
                           ROW_NUMBER() OVER (
                               PARTITION BY orden_number
                               ORDER BY
                                   CASE 
                                       WHEN OrderStatus IN ('Order Complete') THEN 1
                                       ELSE 2
                                   END,
                                   fecha_creacion DESC
                           ) AS rn,
                           MIN(fecha_creacion) OVER (PARTITION BY orden_number) AS fecha_orden
                    FROM EOMNotification_Header
                    WHERE order_type = 'pickup'
                )
                SELECT a.*, hpu.canal_venta
                FROM UltimoEstatusEOM a
                INNER JOIN [dbo].[EOMNotification_HeaderPickUp] hpu ON hpu.OrderNumber = a.orden_number
                WHERE a.rn = 1
                AND hpu.canal_venta = ${CanalVentaCatalogo.id}
                AND CAST(a.fecha_orden AS DATE) BETWEEN @FechaIni AND @FechaFin
                ORDER BY a.fecha_orden DESC
                ";

                // Ejecutar consultas
                var ipickTask = db.Database.SqlQuery<VMPickPack>(queryIPick,
                    new SqlParameter("@FechaIni", fechaIni),
                    new SqlParameter("@FechaFin", fechaFin)
                ).ToListAsync();

                var rappiTask = db2.Database.SqlQuery<VMRappi>(queryRappi,
                    new SqlParameter("@FechaIni", fechaIni),
                    new SqlParameter("@FechaFin", fechaFin)
                ).ToListAsync();

                var eomTask = db3.Database.SqlQuery<VMeom>(queryEOM,
                    new SqlParameter("@FechaIni", fechaIni),
                    new SqlParameter("@FechaFin", fechaFin)
                ).ToListAsync();

                await Task.WhenAll(ipickTask, rappiTask, eomTask);

                // =======================
                // TOTALES
                // =======================
                var totalGeneral = ipickTask.Result.Count + rappiTask.Result.Count + eomTask.Result.Count;
                decimal totalVentas = ipickTask.Result.Sum(x => (decimal)(x.Total ?? 0)) + rappiTask.Result.Sum(x => (decimal)(x.Total ?? 0)) + eomTask.Result.Sum(x => (decimal)x.order_total);
                decimal promedioVentas = totalGeneral > 0 ? totalVentas / totalGeneral : 0;
                decimal totalIPick = ipickTask.Result.Sum(x => (decimal)(x.Total ?? 0));
                decimal totalRappi = rappiTask.Result.Sum(x => (decimal)(x.Total ?? 0));
                decimal totalEOM = eomTask.Result.Sum(x => (decimal)x.order_total);

                // =======================
                // VENTAS POR DÍA (para gráfica de barras)
                // =======================
                var ventasPorDia = new List<object>();

                // ipick
                var porDiaIPick = ipickTask.Result
                    .GroupBy(x => x.FechaCreacion.Date)
                    .Select(g => new
                    {
                        fecha = g.Key.ToString("yyyy-MM-dd"),
                        total = g.Sum(x => (decimal)(x.Total ?? 0))
                    });

                // rappi
                var porDiaRappi = rappiTask.Result
                    .GroupBy(x => x.FechaCreacion.Value.Date)
                    .Select(g => new
                    {
                        fecha = g.Key.ToString("yyyy-MM-dd"),
                        total = g.Sum(x => (decimal)(x.Total ?? 0))
                    });

                // eom
                var porDiaEOM = eomTask.Result
                    .Where(x => x.fecha_orden != null)
                    .GroupBy(x => x.fecha_orden.Value.Date)
                    .Select(g => new
                    {
                        fecha = g.Key.ToString("yyyy-MM-dd"),
                        total = g.Sum(z => (decimal)z.order_total)
                    });

                // unir todo
                ventasPorDia = porDiaIPick
                .Concat(porDiaRappi)
                .Concat(porDiaEOM)
                .GroupBy(x => x.fecha)
                .Select(g => new
                {
                    fecha = g.Key,
                    total = g.Sum(z => z.total)
                })
                .OrderBy(x => x.fecha)
                .ToList<object>();

                //Obtener todos los números de orden de los 3 procesos
                var ordenesIPick = ipickTask.Result.Select(x => x.NumeroOrden).ToList();
                var ordenesRappi = rappiTask.Result.Select(x => x.NumeroOrden).ToList();
                var ordenesEOM = eomTask.Result.Select(x => x.orden_number).ToList();

                // Lista combinada de todas las órdenes válidas
                var ordenesValidas = ordenesIPick
                    .Concat(ordenesRappi)
                    .Concat(ordenesEOM)
                    .Distinct()
                    .ToList();

                // ============================================
                // FILTRADO Y AGRUPACIÓN EOM DETAIL PARA CALCULOS
                // ============================================
                var detalleEOMRaw = db3.EOMNotification_Detail
                    .Where(d => ordenesValidas.Contains(d.order_number))
                    .ToList();

                var sinDuplicados = detalleEOMRaw
                    .GroupBy(d => new { d.order_number, d.sku, d.quantity })
                    .Select(g => g.OrderByDescending(x => x.fecha_creacion).First())
                    .ToList();

                var detalleEOMFiltrado = sinDuplicados
                    .GroupBy(d => d.sku)
                    .Select(g =>
                    {
                        var precioReciente = g.OrderByDescending(x => x.fecha_creacion).First().item_price;
                        var cantidadTotal = g.Sum(x => x.quantity);

                        return new
                        {
                            SKU = g.Key,
                            Cantidad = cantidadTotal,
                            ItemPrice = precioReciente,
                            ItemTotal = precioReciente * cantidadTotal
                        };
                    })
                    .ToList();

                // PRODUCTOS Y CATEGORIAS
                var skus = detalleEOMFiltrado.Select(x => x.SKU).ToList();

                var productos = db2.Producto
                    .Where(p => skus.Contains(p.sku))
                    .Select(p => new
                    {
                        p.sku,
                        p.description,
                        p.category_id
                    })
                    .ToList();

                // Productos más vendidos (top 5)
                var productosMasVendidos =
                    (from d in detalleEOMFiltrado
                     join p in productos on d.SKU equals p.sku into prodJoin
                     from p in prodJoin.DefaultIfEmpty()
                     orderby d.Cantidad descending
                     select new
                     {
                         SKU = d.SKU,
                         Descripcion = p?.description ?? "SIN DESCRIPCIÓN",
                         Categoria = p?.category_id ?? "SIN CATEGORIA",
                         Cantidad = d.Cantidad,
                         TotalMonto = d.ItemTotal
                     })
                    .Take(5)
                    .ToList();

                // Categorías más vendidas (top 5)
                var categoriasMasVendidas = detalleEOMFiltrado
                    .Join(productos,
                         d => d.SKU,
                         p => p.sku,
                         (d, p) => new
                         {
                             p.category_id,
                             d.Cantidad,
                             d.ItemTotal
                         })
                    .GroupBy(x => x.category_id)
                    .Select(g => new
                    {
                        Categoria = g.Key ?? "SIN CATEGORIA",
                        Unidades = g.Sum(x => x.Cantidad),
                        TotalMonto = g.Sum(x => x.ItemTotal)
                    })
                    .OrderByDescending(x => x.Unidades)
                    .Take(5)
                    .ToList();

                // ITEMS POR ORDEN Y PROMEDIO
                var productosPorOrden = detalleEOMRaw
                .GroupBy(d => new { d.order_number, d.sku, d.quantity })
                .Select(g => g.First())
                .GroupBy(d => new { d.order_number, d.sku })
                .Select(g => new
                {
                    Orden = g.Key.order_number,
                    SKU = g.Key.sku,
                    TotalSKU = g.Sum(x => x.quantity)
                })
                .ToList();

                // Sumar items por orden
                var totalItemsPorOrden = productosPorOrden
                .GroupBy(x => x.Orden)
                .Select(g => new
                {
                    Orden = g.Key,
                    TotalProductos = g.Sum(x => x.TotalSKU)
                })
                .ToList();

                // Promedio de items por ticket
                decimal itemsPorTicket = totalItemsPorOrden.Count > 0
                ? (decimal)totalItemsPorOrden.Average(x => x.TotalProductos)
                : 0;

                // =======================
                // MAPA DE CALOR DÍA × HORA
                // =======================
                var heatmap = new List<object>();
                int[,] matriz = new int[7, 24]; // 7 días, 24 horas

                // Función local para registrar una venta en día/hora
                void Registrar(DateTime fecha)
                {
                    int dia = (int)fecha.DayOfWeek;
                    if (dia == 0) dia = 6;
                    else dia -= 1;
                    matriz[dia, fecha.Hour]++;
                }

                // Registrar en cada fuente
                foreach (var x in ipickTask.Result)
                    Registrar(x.FechaCreacion);

                foreach (var x in rappiTask.Result)
                    if (x.FechaCreacion.HasValue)
                        Registrar(x.FechaCreacion.Value);

                foreach (var x in eomTask.Result)
                    if (x.fecha_orden.HasValue)
                        Registrar(x.fecha_orden.Value);

                // Convertir matriz en lista
                for (int d = 0; d < 7; d++)
                {
                    for (int h = 0; h < 24; h++)
                    {
                        heatmap.Add(new
                        {
                            x = d,
                            y = h,
                            v = matriz[d, h]
                        });
                    }
                }

                var countShipping = ipickTask.Result.Count;
                var countExpress = rappiTask.Result.Count;
                var countPickup = eomTask.Result.Count;

                // =======================
                // ESTATUS DE LA ORDEN (GRÁFICA)
                // =======================

                var estatusOrden = new List<object>();

                string JuntarEstatus(string estatus)
                {
                    if (string.IsNullOrWhiteSpace(estatus))
                        return "SIN ESTATUS";

                    estatus = estatus.Trim().ToUpper();

                    // Mapeo de equivalencias
                    if (estatus == "ENTREGADA" || estatus == "TERMINADO" || estatus == "ORDER COMPLETE")
                        return "ENTREGADO";

                    if (estatus == "CANCELADA" || estatus == "CANCELADO" || estatus == "ORDER CANCELLED")
                        return "CANCELADO";

                    if (estatus == "ORDERED")
                        return "PENDIENTE";

                    return estatus;
                }
                // iPick
                var estatusIPick = ipickTask.Result
                    .GroupBy(x => JuntarEstatus(x.EstatusGNC))
                    .Select(g => new
                    {
                        Estatus = g.Key,
                        Cantidad = g.Count()
                    });

                // Rappi
                var estatusRappi = rappiTask.Result
                    .GroupBy(x => JuntarEstatus(x.Estatus))
                    .Select(g => new
                    {
                        Estatus = g.Key,
                        Cantidad = g.Count()
                    });

                // EOM
                var estatusEOM = eomTask.Result
                    .GroupBy(x => JuntarEstatus(x.OrderStatus))
                    .Select(g => new
                    {
                        Estatus = g.Key,
                        Cantidad = g.Count()
                    });

                // Unir todo
                estatusOrden = estatusIPick
                    .Concat(estatusRappi)
                    .Concat(estatusEOM)
                    .GroupBy(x => x.Estatus)
                    .Select(g => new
                    {
                        Estatus = g.Key,
                        Cantidad = g.Sum(z => z.Cantidad)
                    })
                    .OrderByDescending(x => x.Cantidad)
                    .ToList<object>();

                // =======================
                // COORDENADAS PICKUP (EOM)
                // =======================
                // Solo órdenes pickup
                var ordenesPickup = eomTask.Result
                    .Select(x => x.orden_number)
                    .Distinct()
                    .ToList();

                // Traer todos los detalles de EOM para las órdenes pickup
                var detallesEOM = db3.EOMNotification_Detail
                    .Where(x => ordenesPickup.Contains(x.order_number))
                    .ToList();

                var detallesConTienda = detallesEOM
                    .Where(x => !string.IsNullOrEmpty(x.supplier_name))
                    .GroupBy(x => x.order_number)
                    .Select(g => g.First())
                    .ToList();

                // Convertir supplier_name (string) a int
                var tiendasPickup = detallesConTienda
                    .Select(x => new
                    {
                        Order = x.order_number,
                        Store = int.TryParse(x.supplier_name, out int s) ? s : 0
                    })
                    .Where(x => x.Store > 0)
                    .ToList();

                // Agrupar por tienda y contar órdenes
                var tiendasAgrupadas = tiendasPickup
                    .GroupBy(x => x.Store)
                    .Select(g => new
                    {
                        store_code = g.Key,
                        total_ordenes = g.Count()
                    })
                    .ToList();

                // Obtener info de tiendas desde iRoute
                var storeCodes = tiendasAgrupadas.Select(x => x.store_code).ToList();

                var tiendasIRoute = db2.Tienda
                    .Where(t => storeCodes.Contains(t.store_code))
                    .Select(t => new
                    {
                        t.store_code,
                        t.description,
                        t.latitude,
                        t.longitude
                    })
                    .ToList();

                // Unir datos finales
                var coordenadasTiendas = tiendasAgrupadas
                    .Join(tiendasIRoute,
                        a => a.store_code,
                        t => t.store_code,
                        (a, t) => new
                        {
                            store_code = t.store_code,
                            descripcion = t.description,
                            lat = t.latitude,
                            lng = t.longitude,
                            total_ordenes = a.total_ordenes,
                            tipo = "pickup"
                        })
                    .ToList();

                // =======================
                // COORDENADAS EXPRESS (IROUTE)
                // =======================
                var ordenesExpress = rappiTask.Result
                    .Select(x => x.NumeroOrden)
                    .Distinct()
                    .ToList();

                // Buscar coordenadas en ExternalDestination
                var destinosExpress = db2.ExternalDestination
                    .Where(ed => ordenesExpress.Contains(ed.no_pedido))
                    .Select(ed => new
                    {
                        Order = ed.no_pedido,
                        Lat = ed.latitud,
                        Lng = ed.longitud
                    })
                    .ToList();

                // Agrupar (si varias órdenes tienen misma lat/lng)
                var agrupadoExpress = destinosExpress
                    .GroupBy(e => new { e.Lat, e.Lng })
                    .Select(g => new
                    {
                        lat = g.Key.Lat,
                        lng = g.Key.Lng,
                        total_ordenes = g.Count()
                    })
                    .ToList();

                // Agregar express al mismo objeto
                coordenadasTiendas.AddRange(
                    agrupadoExpress.Select(e => new
                    {
                        store_code = 0,
                        descripcion = "Entrega Express",
                        lat = e.lat,
                        lng = e.lng,
                        total_ordenes = e.total_ordenes,
                        tipo = "express"
                    })
                );

                // =======================
                // COORDENADAS SHIPPING (IPICK)
                // =======================
                var ordenesShipping = ipickTask.Result
                    .Select(x => x.NumeroOrden)
                    .Distinct()
                    .ToList();

                var destinosShipping = db2.ExternalDestination
                    .Where(ed => ordenesShipping.Contains(ed.no_pedido))
                    .Select(ed => new
                    {
                        Order = ed.no_pedido,
                        Lat = ed.latitud,
                        Lng = ed.longitud
                    })
                    .ToList();

                var ordenesEncontradas = destinosShipping.Select(x => x.Order).ToList();
                var ordenesFaltantes = ordenesShipping.Except(ordenesEncontradas).ToList();

                var destinosShippingAlterno = db2.ExternalDestination_Alterno
                    .Where(ed => ordenesFaltantes.Contains(ed.no_pedido))
                    .Select(ed => new
                    {
                        Order = ed.no_pedido,
                        Lat = ed.latitud,
                        Lng = ed.longitud
                    })
                    .ToList();

                var ordenesEncontradasAlterno = destinosShippingAlterno.Select(x => x.Order).ToList();
                var ordenesAunFaltantes = ordenesFaltantes.Except(ordenesEncontradasAlterno).ToList();

                var pedidosHeader = db2.PedidoHeader
                    .Where(ph => ordenesAunFaltantes.Contains(ph.no_pedido_nuevo))
                    .Select(ph => new
                    {
                        PedidoNuevo = ph.no_pedido_nuevo,
                        PedidoOriginal = ph.no_pedido
                    })
                    .ToList();

                var pedidosOriginales = pedidosHeader.Select(x => x.PedidoOriginal).ToList();

                var destinosDesdeOriginal = db2.ExternalDestination
                    .Where(ed => pedidosOriginales.Contains(ed.no_pedido))
                    .Select(ed => new
                    {
                        Order = ed.no_pedido,
                        Lat = ed.latitud,
                        Lng = ed.longitud
                    })
                    .ToList();

                var encontradosOriginal = destinosDesdeOriginal.Select(x => x.Order).ToList();
                var originalesFaltantes = pedidosOriginales.Except(encontradosOriginal).ToList();

                var destinosDesdeOriginalAlterno = db2.ExternalDestination_Alterno
                    .Where(ed => originalesFaltantes.Contains(ed.no_pedido))
                    .Select(ed => new
                    {
                        Order = ed.no_pedido,
                        Lat = ed.latitud,
                        Lng = ed.longitud
                    })
                    .ToList();

                // =======================
                // Combinar TODOS los destinos
                // =======================
                var destinosFinales = destinosShipping
                    .Concat(destinosShippingAlterno)
                    .Concat(destinosDesdeOriginal)
                    .Concat(destinosDesdeOriginalAlterno)
                    .ToList();

                // =======================
                // Agrupar por coordenadas
                // =======================
                var agrupadoShipping = destinosFinales
                    .GroupBy(e => new { e.Lat, e.Lng })
                    .Select(g => new
                    {
                        lat = g.Key.Lat,
                        lng = g.Key.Lng,
                        total_ordenes = g.Count()
                    })
                    .ToList();

                // Agregar shipping al mismo objeto
                coordenadasTiendas.AddRange(
                    agrupadoShipping.Select(e => new
                    {
                        store_code = 0,
                        descripcion = "Entrega Shipping",
                        lat = e.lat,
                        lng = e.lng,
                        total_ordenes = e.total_ordenes,
                        tipo = "shipping"
                    })
                );

                // =======================
                // RESPUESTA JSON
                // =======================
                return Json(new
                {
                    totalGeneral = totalGeneral,
                    totalVentas = totalVentas,
                    promedioVentas = promedioVentas,

                    totalIPick = totalIPick,
                    totalRappi = totalRappi,
                    totalEOM = totalEOM,

                    countPickup = countPickup,
                    countExpress = countExpress,
                    countShipping = countShipping,

                    productosMasVendidos = productosMasVendidos,
                    categoriasMasVendidas = categoriasMasVendidas,
                    itemsPorTicket = itemsPorTicket,

                    data = ipickTask.Result,
                    dataRappi = rappiTask.Result,
                    dataEOM = eomTask.Result,

                    ventasPorDia = ventasPorDia,
                    heatmap = heatmap,
                    estatusOrden = estatusOrden,
                    coordenadasTiendas
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

    }
}