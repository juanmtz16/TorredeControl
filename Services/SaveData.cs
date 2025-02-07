using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web;
using TorreControl.Models;

namespace TorreControl.Services
{
    public class SaveData
    {
        public static void UpdateStatusOrder(string order_no, int status)
        {
            try
            {
                using (var db = new iRouteEntities())
                {
                    PedidoHeader result = (from p in db.PedidoHeader
                                           where p.no_pedido == order_no
                                           select p).SingleOrDefault();

                    result.status_id = status;
                    result.last_update = DateTime.Now.Date;

                    db.SaveChanges();
                }
            }
            catch (DbEntityValidationException ex)
            {
                foreach (var eve in ex.EntityValidationErrors)
                {
                    Loggs.File_errors(String.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State), 4);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Loggs.File_errors(String.Format("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage), 5);
                    }
                }
            }
            catch (Exception e)
            {
                Loggs.File_errors(String.Format("- Message: \"{0}\", Exception: \"{1}\"",
                           e.Message, e.InnerException), 5);

            }
        }

        public static void UpdatePedidoHeader(OrderShip _dataSave)
        {
            try
            {
                using (var db = new iRouteEntities())
                {
                    PedidoHeader result = (from p in db.PedidoHeader
                                           where p.no_pedido == _dataSave.pedido.no_pedido
                                           select p).SingleOrDefault();

                    result.cargo_order_id = _dataSave.pedido.cargo_order_id;
                    result.rappi_order_id = _dataSave.pedido.rappi_order_id;
                    result.tracking_url = _dataSave.pedido.tracking_url;

                    db.SaveChanges();
                }
            }
            catch (DbEntityValidationException ex)
            {
                foreach (var eve in ex.EntityValidationErrors)
                {
                    Loggs.File_errors(String.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State), 4);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Loggs.File_errors(String.Format("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage), 5);
                    }
                }
            }
            catch (Exception e)
            {
                Loggs.File_errors(String.Format("- Message: \"{0}\", Exception: \"{1}\"",
                           e.Message, e.InnerException), 5);

            }
        }

        public static void SaveLogRappi(LogEventosRappi _dataSave)
        {
            try
            {
                using (var db = new iRouteEntities())
                {
                    db.LogEventosRappi.Add(_dataSave);
                    db.LogEventosRappi.AddOrUpdate(_dataSave);
                    db.SaveChanges();
                }
            }
            catch (DbEntityValidationException ex)
            {
                foreach (var eve in ex.EntityValidationErrors)
                {
                    Loggs.File_errors(String.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State), 4);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Loggs.File_errors(String.Format("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage), 5);
                    }
                }
            }
            catch (Exception e)
            {
                Loggs.File_errors(String.Format("- Message: \"{0}\", Exception: \"{1}\"",
                           e.Message, e.InnerException), 5);

            }
        }
    }
}