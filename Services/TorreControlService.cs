using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using TorreControl.Models;
using TorreControl.Models.DTO;

namespace TorreControl.Services
{
    public class TorreControlService
    {
        private readonly iRouteEntities _context;
        public TorreControlService(iRouteEntities irouteEntities)
        {
            _context = irouteEntities;
        }

        public async Task<List<ViewModelOrdenesDistancia>> GetDataOrdenesCanceladosPrePickup(DateTime FechaIni, DateTime FechaFin)
        {
            try
            {
                DateTime vlFechaIni = FechaIni.Date;
                DateTime vlFechaFin = FechaFin.Date.AddDays(1);
                List<PedidoHeader> pedidos = new List<PedidoHeader>();
                List<ViewModelOrdenesDistancia> headers = new List<ViewModelOrdenesDistancia>();

                pedidos = await _context.PedidoHeader.Where(w => w.status_id == 9 && (w.last_update >= vlFechaIni && w.last_update <= vlFechaFin) || w.status_id == 10 && w.last_update >= vlFechaIni && w.last_update <= vlFechaFin).ToListAsync();

                foreach (var reg in pedidos)
                {
                    HistoricoEstatusRappi historico = new HistoricoEstatusRappi();
                    historico = _context.HistoricoEstatusRappi.Where(w => w.no_pedido == reg.no_pedido && w.estatus_rappi == "9").FirstOrDefault();

                    if (historico == null)
                    {
                        ViewModelOrdenesDistancia header = new ViewModelOrdenesDistancia();
                        ExternalDestination external = new ExternalDestination();
                        external = _context.ExternalDestination.Where(w => w.no_pedido == reg.no_pedido).FirstOrDefault();
                        header.Orden = reg.no_pedido;
                        header.Tienda_ID = reg.id_tienda_origen;
                        if (reg.id_tienda_origen != 0 || reg.id_tienda_origen != null)
                            header.TiendaAsignada = header.Tienda_ID + " - " + _context.Tienda.Where(w => w.store_code == reg.id_tienda_origen).Select(s => s.description).FirstOrDefault();
                        else
                            header.TiendaAsignada = "No tiene Tienda asignada";
                        header.Piezas = reg.cantidad_articulos;
                        DateTime vlFechaComprada = (DateTime)external.fecha_creacion;
                        header.FechaComprada = vlFechaComprada;
                        header.FechaAceptado = reg.acepted_date;
                        header.FechaRecolectada = _context.HistoricoEstatusRappi.Where(w => w.no_pedido == header.Orden && w.estatus_rappi == "9").Select(s => s.create_date).FirstOrDefault();
                        DateTime vltiempo = new DateTime();
                        vltiempo = Convert.ToDateTime(_context.HistoricoEstatusRappi.Where(w => w.no_pedido == header.Orden && (w.estatus_rappi == "14" || w.estatus_rappi == "17")).Select(s => s.create_date).FirstOrDefault());
                        TimeSpan spam = Convert.ToDateTime(header.FechaEntrega).Subtract(vltiempo);
                        header.Tiempo = Convert.ToInt32(spam.TotalMinutes);
                        header.FechaEntrega = reg.last_update;
                        header.Distancia = Math.Round(decimal.Parse(reg.distancia, CultureInfo.InvariantCulture), 2);
                        header.Motivo = _context.LogCancelacion.Where(w => w.no_pedido == header.Orden).Select(s => s.motivo).ToList().LastOrDefault();
                        //ViewBag.Status_ID = reg.status_id;

                        headers.Add(header);
                    }
                }

                return headers;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}