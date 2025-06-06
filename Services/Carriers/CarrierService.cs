using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using TorreControl.Models;
using TorreControl.Models.Carrier;
using TorreControl.Services.Carriers;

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


        #region Metodos Generales

        public static CarrierShipmentRequest GeneralCarrierGetOrderShipment(string ExternalOrderId, int SupplyOrderId, ref string message, int chunck_size, int CarrierId)
        {
            try
            {
                var db = DBHelper.GetDatabase();

                SupplyOrder data_supply_orders = new SupplyOrder();
                VIEW_IPICK_TIENDAS_INV shipper = new VIEW_IPICK_TIENDAS_INV();
                ExternalDestination recipient = new ExternalDestination();

                GetOrdersGeneric(SupplyOrderId, ref data_supply_orders, ref shipper, ref recipient);

                if (data_supply_orders == null)
                {
                    message = "La información del Pedido no se encuentra disponible.";
                    return null;
                }

                if (shipper == null || recipient == null)
                {
                    message = "La información de envío del Pedido no se encuentra disponible.";
                    return null;
                }

                string location_code = shipper.location_code;

                CarrierShipmentRequest carrierShipmentRequest = new CarrierShipmentRequest()
                {
                    trip = new CarrierTrip()
                    {
                        //orderFolio = int.Parse(ExternalOrderId),
                        orderFolio = ExternalOrderId.Length > 10 ? ExternalOrderId.Substring(0, 10) : ExternalOrderId,
                        package_counts = 1,
                        shipper_name = shipper.address_line1, //  "Priv. La Puerta, Pq. Ind. La Puerta",
                        shipper_companyname = shipper.address_name, // "GNC México",
                        shipper_phone = shipper.contact_number, // "01 800 462 8483",
                        shipper_email = shipper.address_email, // "contacto@gnc.com.mx"
                        shipper_street = shipper.address_line2, // "Bodega #2990-5 y 2990-6",
                        shipper_reference = shipper.address_line2,
                        //shipper_city = $"{shipper.address_city}, {shipper.address_state}", //  "Santa Catarina, N.L.",
                        shipper_state = shipper.address_state,
                        shipper_city = shipper.address_city,
                        shipper_postalcode = shipper.address_zip_code, // "66350",
                        shipper_country = "MX",

                        recipient_name = recipient.Name, //"eurocaria 19",
                        recipient_companyname = recipient.Name, // "Ricardo Garcia",
                        recipient_phone = recipient.Phone, // "7773525475",
                        recipient_email = recipient.ExternalId, // "prueba13.morwi1@gmail.com"
                        recipient_address = $"{recipient.Street} {recipient.Number} {recipient.Suburb} {recipient.City} {recipient.State} {recipient.PostalCode}", // "Villa Santiago",
                        recipient_suburb = recipient.Suburb,
                        recipient_state = recipient.State,
                        recipient_street = $"{recipient.Street}", // "Villa Santiago",
                        recipient_city = recipient.City, //"Cuernavaca",
                        recipient_number = recipient.Number,
                        recipient_postalcode = recipient.PostalCode, // "62306",
                        recipient_country = "MX",
                        comments = recipient.AddressReference,
                        order_timestamp_d = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
                        order_timestamp_o = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
                        order_timestamp_interval_e = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
                        order_timestamp_interval_s = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
                    }
                };


                carrierShipmentRequest.trip.packages = new List<CarrierPackageShipmentRequest>();
                // Se agrega index para identificar productos por caja
                int index = 0;
                var products = (from sod in data_supply_orders.SupplyOrderDetails
                                join vp in db.VIEW_IPICK_PRODUCTOS_SAT_KEY on sod.SKU equals vp.Sku
                                select new SupplyOrderDetailViewModel
                                {
                                    index = index++,
                                    SKU = sod.SKU,
                                    SuppliedQtty = sod.AuditedQtty != null ? sod.AuditedQtty.Value : sod.SuppliedQtty,
                                    Width = vp.Width,
                                    Height = vp.Height,
                                    Lenght = vp.Lenght,
                                    Weight = vp.Weight,
                                    Descripcion = vp.Descripcion,
                                    sat_key = vp.sat_key
                                }).ToList();

                /* Dividir productos por limite establecido por carrier: */

                //int chunck_size = 4; 
                Chunck ch = new Chunck();
                var parameters = db.GetConfigParameter().ToDictionary(t => t.Name, t => t.Value);
                var chunked = ch.BuildChunks(products, products.Count()).ToList();

                if (CarrierId == Int32.Parse(parameters["carrier_id_99min"]))
                {
                    chunked = ch.BuildChunks(products, chunck_size).ToList();
                }
                else if (CarrierId == Int32.Parse(parameters["carrier_id_teiker"]))
                {
                    var product_list_qqty = new List<SupplyOrderDetailViewModel>();

                    foreach (var item in products)
                    {
                        var totalItems = item.SuppliedQtty;

                        if (totalItems >= 1)
                        {
                            int count = 0;
                            while (count < totalItems)
                            {
                                product_list_qqty.Add(item);
                                count++;
                                //product_list_qqty[countprod_list].SuppliedQtty = 1;
                                //countprod_list++;
                            }
                        }
                        totalItems = 0;
                    }

                    product_list_qqty.ForEach(c => c.SuppliedQtty = 1);

                    chunked = ch.BuildChunksByWeight(product_list_qqty, chunck_size).ToList();
                }


                foreach (var package in chunked)
                {
                    //Volumen Total
                    decimal? totalValue = 0;
                    foreach (var item in package)
                    {
                        decimal? productItemHeight = item.Height;
                        decimal? productItemLenght = item.Lenght;
                        decimal? productItemWidth = item.Width;
                        decimal? multiplyValue = (productItemHeight * productItemLenght * productItemWidth);

                        totalValue += (multiplyValue * item.SuppliedQtty);
                    }

                    #region Dimensiones y peso por caja
                    //Dimensiones y Pesos por Caja
                    //M2
                    double a = BoxSizes.M2.volume;
                    decimal totalWeightA = BoxSizes.M2.totalWeight;
                    var m2 = BoxSizes.M2;
                    //M1
                    double b = BoxSizes.M1.volume;
                    decimal totalWeightB = BoxSizes.M1.totalWeight;
                    var m1 = BoxSizes.M1;
                    //CAJA MINI
                    double c = BoxSizes.MINIBOX.volume;
                    decimal totalWeightC = BoxSizes.MINIBOX.totalWeight;
                    var miniBox = BoxSizes.MINIBOX;
                    //CAJA CHICA
                    double d = BoxSizes.SMALLBOX.volume;
                    decimal totalWeightD = BoxSizes.SMALLBOX.totalWeight;
                    var smallBox = BoxSizes.SMALLBOX;
                    //CAJA MEDIANA
                    double e = BoxSizes.MEDIUMBOX.volume;
                    decimal totalWeightE = BoxSizes.MEDIUMBOX.totalWeight;
                    var mediumBox = BoxSizes.MEDIUMBOX;

                    var _default = BoxSizes.DEFAULT;

                    #endregion

                    //Peso Total
                    decimal? totalWeight = 0;

                    var itemsQuantity = 0;
                    foreach (var item in package)
                    {
                        totalWeight += (item.Weight * item.SuppliedQtty);
                        itemsQuantity += item.SuppliedQtty;
                    }

                    int i = 1;
                    bool aux = true;
                    var totalVolumen = _default;

                    #region Calculo de cajas
                    while (totalValue > 0 && aux)
                    {
                        if (totalValue > 0 && totalValue < Convert.ToDecimal(a) && totalWeight <= totalWeightA)
                        {
                            totalVolumen = m2;
                            totalWeight = totalWeightB;
                            aux = false;
                        }
                        else if (totalValue >= Convert.ToDecimal(a) && totalValue < Convert.ToDecimal(b) || totalWeight > totalWeightA && totalWeight <= totalWeightB)
                        {
                            totalVolumen = m1;
                            aux = false;
                        }
                        else if (totalValue >= Convert.ToDecimal(b) && totalValue < Convert.ToDecimal(c) || totalWeight > totalWeightB && totalWeight <= totalWeightC)
                        {
                            totalVolumen = miniBox;
                            aux = false;
                        }
                        else if (totalValue >= Convert.ToDecimal(c) && totalValue < Convert.ToDecimal(d) || totalWeight > totalWeightC && totalWeight <= totalWeightD)
                        {
                            totalVolumen = smallBox;
                            aux = false;
                        }
                        else if (totalValue >= Convert.ToDecimal(d) && totalValue < Convert.ToDecimal(e) || totalWeight > totalWeightD && totalWeight <= totalWeightE)
                        {
                            totalVolumen = mediumBox;
                            aux = false;
                        }

                        else if (totalValue >= Convert.ToDecimal(e) || totalWeight >= totalWeightE)
                        {
                            var itemWeigth = (totalWeight / itemsQuantity);
                            var itemVolumen = (totalValue / itemsQuantity);
                            var itemsInBox = (Convert.ToDecimal(e) / itemVolumen);
                            totalWeight = (itemsInBox * itemWeigth);
                            var remainingItems = (itemsQuantity - itemsInBox);
                            totalVolumen = mediumBox;
                            totalValue = totalValue - Convert.ToDecimal(e);

                            string weight = Math.Round(totalWeight.Value, 2).ToString();
                            string lenght = totalVolumen.lenght.ToString();
                            string width = totalVolumen.width.ToString();
                            string height = totalVolumen.height.ToString();

                            int index_count = 0;
                            index_count += (int)itemsInBox;
                            var items_fill = new List<CarrierItem>();

                            foreach (var prod in package)
                            {
                                //Se agrega tamaño de paquete -requerimiento de 99 minutos. 

                                if (prod.index >= index_count)
                                {
                                    items_fill.Add(new CarrierItem()
                                    {
                                        description = prod.Descripcion,
                                        pieces = prod.SuppliedQtty,
                                        SKU = prod.SKU,
                                        size = calcSize(prod.Weight),
                                        product_service_code = prod.sat_key
                                    });
                                }
                            }

                            carrierShipmentRequest.trip.packages.Add(new CarrierPackageShipmentRequest()
                            {
                                package_id = i,
                                package_weigth = Math.Round(totalWeight.Value, 2).ToString(),
                                package_length = totalVolumen.lenght.ToString(),
                                package_width = totalVolumen.width.ToString(),
                                package_height = totalVolumen.height.ToString(),
                                package_standar99_size = calcSize(Math.Round(totalWeight.Value, 2)),
                                items = items_fill
                            });

                            totalWeight = (remainingItems * itemWeigth);
                            ++i;
                        }
                        else
                        {
                            //this->log('DHL - We found an error in this proccesss');
                            aux = false;
                        }
                    }

                    if (aux == false)
                    {
                        string weight = Math.Round(totalWeight.Value, 2).ToString();
                        string lenght = totalVolumen.lenght.ToString();
                        string width = totalVolumen.width.ToString();
                        string height = totalVolumen.height.ToString();
                        var items_fill = new List<CarrierItem>();

                        foreach (var prod in package)
                        {
                            //Se agrega tamaño de paquete -requerimiento de 99 minutos. 
                            items_fill.Add(new CarrierItem()
                            {
                                description = prod.Descripcion,
                                pieces = prod.SuppliedQtty,
                                SKU = prod.SKU,
                                //size = calcSize(prod.Weight),
                                size = calcSize(Math.Round(totalWeight.Value, 2)),
                                product_service_code = prod.sat_key
                            });

                        }

                        carrierShipmentRequest.trip.packages.Add(new CarrierPackageShipmentRequest()
                        {
                            package_id = i,
                            package_weigth = Math.Round(totalWeight.Value, 2).ToString(),
                            package_length = totalVolumen.lenght.ToString(),
                            package_width = totalVolumen.width.ToString(),
                            package_height = totalVolumen.height.ToString(),
                            package_standar99_size = calcSize(Math.Round(totalWeight.Value, 2)),
                            items = items_fill
                        });

                        ++i;
                    }

                    //foreach (var pack in carrierShipmentRequest.trip.packages)
                    //{
                    //    pack.items = new List<CarrierItem>();
                    //
                    //    foreach (var prod in package)
                    //    {
                    //        pack.items.Add(new CarrierItem()
                    //        {
                    //            description = prod.Descripcion,
                    //            pieces = prod.SuppliedQtty,
                    //            SKU = prod.SKU,
                    //            //Se agrega tamaño de item -requerimiento de 99 minutos. 
                    //            size = calcSize(prod.Weight),
                    //            product_service_code = prod.sat_key
                    //        });
                    //    }
                    //}

                    #endregion


                    if (carrierShipmentRequest.trip.packages.Count <= 0)
                    {
                        message = "La información de los productos a enviar del Pedido no se encuentra disponible.";
                        return null;
                    }
                }

                return carrierShipmentRequest;
            }
            catch (Exception ex)
            {
                //var saveJsonError = CatalogBC.SaveErrorLogs(ex.Message, "Ocurrio error al obtener datos" + typeof(CarrierBC).ToString());
                var saveJsonError = CatalogBC.SaveErrorLogs(ex.Message, "Ocurrio error al obtener datos :" + nameof(CarrierBC).ToString());

                return null;
            }
        }

        private static string calcSize(decimal? weight)
        {
            string size;
            if (weight <= 1)
            {
                return size = "xs";
            }
            else if (weight > 1.01m && weight <= 2)
            {
                return size = "s";
            }
            else if (weight > 2.01m && weight <= 3)
            {
                return size = "m";
            }
            else if (weight > 3.01m && weight <= 5)
            {
                return size = "l";
            }
            else if (weight > 5 && weight <= 25)
            {
                return size = "xl";
            }
            else
            {
                return size = "xl";
            }
        }

        public static bool CarrierSaveNewShipmentTracking(CarrierShipmentResponse _carrierShipmentResponse, int RequestId, int CarrierId)
        {
            using (var db = DBHelper.GetDatabase())
            {
                //var _carrier = db.CarriersCatalogs
                //                .Where(w => w.ShortName.Trim() == "99minutos").FirstOrDefault();

                using (var com = db.Database.BeginTransaction())
                {
                    try
                    {
                        db.ShipmentTrackings.Add(new ShipmentTracking()
                        {
                            RequestId = RequestId,
                            CarrierId = CarrierId,
                            CreatedDate = DateTime.Now,
                            TrackingNumber = _carrierShipmentResponse.internalKey.ToString(),
                            ImageFormat = "PDF",
                            GraphicImage = _carrierShipmentResponse.pdf,
                            ShipmentIdentificationNumber = _carrierShipmentResponse.trackingId.ToString()
                        });

                        db.SaveChanges();

                        com.Commit();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        com.Rollback();

                        var saveJsonError = CatalogBC.SaveErrorLogs(ex.Message, "Ocurrio error al guardar datos de envío: RequestId" + RequestId);

                        return false;
                    }
                }
            }
        }

        private static void GetOrdersGeneric(int SupplyOrderId, ref SupplyOrder data_supply_orders, ref VIEW_IPICK_TIENDAS_INV shipper, ref ExternalDestination recipient)
        {
            try
            {
                var db = DBHelper.GetDatabase();

                data_supply_orders = db.SupplyOrders
                                        .Where(w => w.Id == SupplyOrderId)
                                        .Include(j => j.SupplyOrderDetails)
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

        public static List<string> GetPDFShipmentTracking(int OrderId)
        {
            try
            {
                using (var db = DBHelper.GetDatabase())
                {
                    var graph = db.SupplyOrders
                                .Include(i => i.Request.ShipmentTrackings)
                                .Where(w => w.Id == OrderId).FirstOrDefault();

                    return graph.Request.ShipmentTrackings.Select(x => x.GraphicImage).ToList();
                    // return graph.Request.ShipmentTrackings.Select(x => x.GraphicImage).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static bool SaveNewRate(CarrierShipmentResponse _RateResponse, int RequestId, int CarrierId)
        {
            using (var db = DBHelper.GetDatabase())
            {

                DateTime current_date = DateTime.Now;

                using (var com = db.Database.BeginTransaction())
                {
                    try
                    {
                        db.CarrierRates.Add(new CarrierRate()
                        {
                            RequestId = RequestId,
                            CreatedDate = current_date,
                            CarrierId = CarrierId,
                            ServiceType = _RateResponse.deliveryType,
                            Currency = "MXN",
                            ChargeCode = null,
                            ChargeType = null,
                            ChargeAmount = decimal.Parse(_RateResponse.price),
                            DeliveryTime = null,
                            CutoffTime = null,
                            NextBusinessDayInd = null
                        });

                        db.SaveChanges();

                        com.Commit();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        com.Rollback();

                        var saveJsonError = CatalogBC.SaveErrorLogs(ex.Message, "ERROR 540 :Ocurrio error al guardar costo de envio: " + "RequestId: " + RequestId);

                        return false;
                    }
                }
            }

        }

        public static bool SaveShipmentDetail(CarrierPackageShipmentRequest package, int CarrierId, string guide)
        {

            using (var db = new iPickEntities())
            {

                DateTime current_date = DateTime.Now;

                using (var com = db.Database.BeginTransaction())
                {
                    try
                    {
                        foreach (var item in package.items)
                        {
                            db.ShipmentDetails.Add(new ShipmentDetail()
                            {
                                CarrierId = CarrierId,
                                ShipmentIdentificationNumber = guide,
                                Package_weight = package.package_weigth,
                                SKU = item.SKU,
                                Descripcion = item.description,
                                SuppliedQtty = item.pieces,
                            });
                        }

                        db.SaveChanges();

                        com.Commit();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        //var saveJsonError = CatalogBC.SaveErrorLogs(ex.Message, "ERROR 540 :Ocurrio error al guardar detalle de pedido: " + "guia: " + guide);
                        com.Rollback();

                        return false;
                    }
                }
            }

        }


        #endregion

    }
}