using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using TorreControl.Models;

namespace TorreControl.Services
{
    public class CarrierService
    {
        public static List<PostalCodeAndStoreViewModel> GetAllCarrierPriority(int OrderId, int requestId)
        {
            try
            {
                //var user = UserBC.GetUserById(userId);

                using (var db = new iPickEntities())
                {

                    //Seccion para obtener lista de carriers habilitados por codigo postal y tienda origen. Para cada orden surtida. [Azeneth]
                    var response = new List<PostalCodeAndStoreViewModel>();
                    var CatCarriers = db.CarriersCatalog
                                   .Where(w => w.IsActive == true).ToList();

                    var postalCodeDest = db.ExternalDestination_alias.Where(w => w.SupplyOrder.Id == OrderId).Select(s => s.PostalCode).FirstOrDefault();
                    var sourceId = db.Request.Where(w => w.Id == requestId).Select(s => s.SourceId).FirstOrDefault();
                    var postalCode = db.PostalCode.Where(s => s.Code == postalCodeDest).Select(x => x.ServiceLocal).FirstOrDefault();
                    var postalCodeCarrier = db.PostalCode.Where(s => s.Code == postalCodeDest).Select(x => x.CarriersCatalog.Id).FirstOrDefault();

                    var d = CatCarriers.Where(w => w.Id == postalCodeCarrier).ToList();

                    var data = db.PostalCodeAndStore.Where(s => s.Code == postalCodeDest && s.SourceId == sourceId).OrderBy(c => c.Priority).ToList();
                    var relCodeAndStore = db.PostalCodeAndStore.Where(s => s.Code == postalCodeDest && s.SourceId == sourceId).OrderBy(c => c.Priority).Select(x => x.CarrierId).FirstOrDefault();

                    foreach (var item in data)
                    {
                        response.Add(new PostalCodeAndStoreViewModel()
                        {
                            intento = 0,
                            Code = item.Code,
                            SourceId = item.SourceId,
                            CarrierId = item.CarrierId,
                            Priority = item.Priority
                        });
                    }
                    if (!response.Any())
                    {
                        //List<PostalCodeAndStore> items = new List<PostalCodeAndStore>
                        //    {
                        //       new PostalCodeAndStore { CarrierId=(int)postalCodeCarrier, Priority =1, intento=0 }
                        //    };
                        response.Add(new PostalCodeAndStoreViewModel { CarrierId = (int)postalCodeCarrier, Priority = 1, intento = 0 });
                    }

                    return response;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static string GetCarrier(int CarrierId)
        {
            try
            {
                using (var db = new iPickEntities())
                {

                    var ShortName = db.CarriersCatalog
                                      .Where(x => x.Id == CarrierId)
                                      .Select(s => s.ShortName).FirstOrDefault();

                    return ShortName;
                }

            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static void GetOrdersGeneric(int SupplyOrderId, ref SupplyOrder data_supply_orders, ref VIEW_IPICK_TIENDAS_INV shipper, ref ExternalDestination_alias recipient)
        {
            try
            {
                var db = new iPickEntities();

                data_supply_orders = db.SupplyOrder
                                        .Where(w => w.Id == SupplyOrderId)
                                        .Include(j => j.SupplyOrderDetail)
                                        .Include(j => j.ExternalDestinations)
                                        .Include(j => j.Request).FirstOrDefault();


                string location_code = data_supply_orders.Request.SourceId;

                shipper = db.VIEW_IPICK_TIENDAS_INV
                                .Where(w => w.location_code == location_code)
                                .FirstOrDefault();

                recipient = data_supply_orders.ExternalDestinations.FirstOrDefault();

            }
            catch (Exception ex)
            {

            }
        }

        public static PostalCode GetPostalCode(string Code, string SourceId)
        {
            try
            {
                using (var db = new iPickEntities())
                {
                    var postalCode = db.PostalCode
                                     .Where(w => w.Code == Code && w.SourceId == SourceId)
                                     .FirstOrDefault();

                    //.FirstOrDefault(x => x.Code == Code);
                    return postalCode;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }


    }
}