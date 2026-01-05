using DocumentFormat.OpenXml.Office2010.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TorreControl.Models;
using TorreControl.Models.Carrier;
using TorreControl.Services.Carriers;

namespace TorreControl.Services
{
    public class CarrierService
    {
        //public  List<PostalCodeAndStoreViewModel> GetAllCarrierPriority(int OrderId, int requestId)
        //{
        //    try
        //    {
        //        //var user = UserBC.GetUserById(userId);

        //        using (var db = new iPickEntities())
        //        {

        //            //Seccion para obtener lista de carriers habilitados por codigo postal y tienda origen. Para cada orden surtida. [Azeneth]
        //            var response = new List<PostalCodeAndStoreViewModel>();
        //            var CatCarriers = db.CarriersCatalog
        //                           .Where(w => w.IsActive == true).ToList();

        //            var postalCodeDest = db.ExternalDestination.Where(w => w.SupplyOrder.Id == OrderId).Select(s => s.PostalCode).FirstOrDefault();
        //            var sourceId = db.Request.Where(w => w.Id == requestId).Select(s => s.SourceId).FirstOrDefault();
        //            var postalCode = db.PostalCode.Where(s => s.Code == postalCodeDest).Select(x => x.ServiceLocal).FirstOrDefault();
        //            var postalCodeCarrier = db.PostalCode.Where(s => s.Code == postalCodeDest).Select(x => x.CarriersCatalog.Id).FirstOrDefault();

        //            var d = CatCarriers.Where(w => w.Id == postalCodeCarrier).ToList();

        //            var data = db.PostalCodeAndStore.Where(s => s.Code == postalCodeDest && s.SourceId == sourceId).OrderBy(c => c.Priority).ToList();
        //            var relCodeAndStore = db.PostalCodeAndStore.Where(s => s.Code == postalCodeDest && s.SourceId == sourceId).OrderBy(c => c.Priority).Select(x => x.CarrierId).FirstOrDefault();

        //            foreach (var item in data)
        //            {
        //                response.Add(new PostalCodeAndStoreViewModel()
        //                {
        //                    intento = 0,
        //                    Code = item.Code,
        //                    SourceId = item.SourceId,
        //                    CarrierId = item.CarrierId,
        //                    Priority = item.Priority
        //                });
        //            }
        //            if (!response.Any())
        //            {
        //                //List<PostalCodeAndStore> items = new List<PostalCodeAndStore>
        //                //    {
        //                //       new PostalCodeAndStore { CarrierId=(int)postalCodeCarrier, Priority =1, intento=0 }
        //                //    };
        //                response.Add(new PostalCodeAndStoreViewModel { CarrierId = (int)postalCodeCarrier, Priority = 1, intento = 0 });
        //            }

        //            return response;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        public static List<PostalCodeAndStoreViewModel> GetAllCarrierPriority(int OrderId, int requestId)
        {
            try
            {
                using (var db = new iPickEntities())
                {
                    var db_iRoute = new iRouteEntities();

                    //Seccion para obtener lista de carriers habilitados por codigo postal y tienda origen. Para cada orden surtida. [Azeneth]
                    var response = new List<PostalCodeAndStoreViewModel>();
                    var CatCarriers = db.CarriersCatalog
                        .Where(w => w.IsActive == true)
                        .Select(s => s.Id)
                        .ToList();
                    // Se obtiene el código postal del destino.
                    var postalCodeDest = db.ExternalDestination.Where(w => w.SupplyOrder.Id == OrderId).Select(s => s.PostalCode).FirstOrDefault();
                    // Se obtiene el id (SourceId) de la tienda que surte.
                    var sourceId = db.Request.Where(w => w.Id == requestId).Select(s => s.SourceId).FirstOrDefault();

                    // Obtener los carriers y prioridades de la tienda que surte.
                    var dataCarriersByStore = db_iRoute.Carrier_By_Store.Where(x => x.storeId == sourceId && CatCarriers.Contains(x.carrierId)).OrderBy(x => x.priority).ToList();

                    var postalCodeCarrier = db.PostalCode.Where(s => s.Code == postalCodeDest).Select(x => x.CarriersCatalog.Id).FirstOrDefault();

                    foreach (var item in dataCarriersByStore)
                    {

                        if ((SearchPostalCodeInDHL(postalCodeDest) && item.carrierId == 1) // DHL
                            || (SearchPostalCodeIn99minutos(postalCodeDest) && item.carrierId == 3) // 99minutos
                            || (SearchPostalCodeInTeiker(postalCodeDest) && item.carrierId == 5) // Teiker
                            || (SearchPostalCodeInMoova(postalCodeDest) && item.carrierId == 6)) // Moova
                        {
                            response.Add(new PostalCodeAndStoreViewModel()
                            {
                                intento = 0,
                                Code = postalCodeDest,
                                SourceId = item.storeId,
                                CarrierId = item.carrierId,
                                Priority = item.priority
                            });
                        }
                    }
                    if (!response.Any())
                    {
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

        public static void GetOrdersGeneric(int SupplyOrderId, ref SupplyOrder data_supply_orders, ref VIEW_IPICK_TIENDAS_INV shipper, ref ExternalDestination_Ipick recipient)
        {
            try
            {
                var db = new iPickEntities();

                data_supply_orders = db.SupplyOrder
                                        .Where(w => w.Id == SupplyOrderId)
                                        .Include(j => j.SupplyOrderDetail)
                                        .Include(j => j.ExternalDestination)
                                        .Include(j => j.Request).FirstOrDefault();


                string location_code = data_supply_orders.Request.SourceId;

                shipper = db.VIEW_IPICK_TIENDAS_INV
                                .Where(w => w.location_code == location_code)
                                .FirstOrDefault();

                recipient = data_supply_orders.ExternalDestination.FirstOrDefault();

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

        // Método para buscar código postal en DHL (ID 1)
        public static Boolean SearchPostalCodeInDHL(string code)
        {
            Boolean value = false;
            var db = new iPickEntities();
            var isContent = db.PostalCode.Where(x => x.CarriersCatalog.Id == 1 && x.Code == code).Select(x => x.Code).FirstOrDefault();
            if (!String.IsNullOrEmpty(isContent))
            {
                value = true;
            }
            return value;
        }

        // Método para buscar código postal en 99minutos (ID 3)
        public static Boolean SearchPostalCodeIn99minutos(string code)
        {
            Boolean value = false;
            var db = new iPickEntities();
            var isContent = db.CoberturaNacional_99minutos.Where(x => x.Code == code).Select(x => x.Code).FirstOrDefault();
            if (!String.IsNullOrEmpty(isContent))
            {
                value = true;
            }
            return value;
        }

        // Método para buscar código postal en Teiker (ID 5)
        public static Boolean SearchPostalCodeInTeiker(string code)
        {
            Boolean value = false;
            var db = new iPickEntities();
            var isContent = db.Cobertura_Teiker.Where(x => x.Code == code).Select(x => x.Code).FirstOrDefault();
            if (!String.IsNullOrEmpty(isContent))
            {
                value = true;
            }
            return value;
        }

        // Método para buscar código postal en Moova (ID 6)
        public static Boolean SearchPostalCodeInMoova(string code)
        {
            Boolean value = false;
            var db = new iPickEntities();
            var isContent = db.Cobertura_Moova.Where(x => x.Code == code).Select(x => x.Code).FirstOrDefault();
            if (!String.IsNullOrEmpty(isContent))
            {
                value = true;
            }
            return value;
        }

        #region Metodos Generales

        public static CarrierShipmentRequest GeneralCarrierGetOrderShipment(string ExternalOrderId, int SupplyOrderId, ref string message, int chunck_size, int CarrierId)
        {
            try
            {
                var db = DBHelper.GetDatabase();

                SupplyOrder data_supply_orders = new SupplyOrder();
                VIEW_IPICK_TIENDAS_INV shipper = new VIEW_IPICK_TIENDAS_INV();
                ExternalDestination_Ipick recipient = new ExternalDestination_Ipick();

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
                var products = (from sod in data_supply_orders.SupplyOrderDetail
                                join vp in db.VIEW_IPICK_PRODUCTOS_SAT_KEY on sod.SKU equals vp.Sku
                                select new ViewModelSupplyOrderDetail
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
                    var product_list_qqty = new List<ViewModelSupplyOrderDetail>();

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
                //var saveJsonError = CatalogBC.SaveErrorLogs(ex.Message, "Ocurrio error al obtener datos :" + nameof(CarrierBC).ToString());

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



        //public static bool CarrierSaveNewShipmentTracking(CarrierShipmentResponse _carrierShipmentResponse, int RequestId, int CarrierId)
        //{
        //    using (var db = DBHelper.GetDatabase())
        //    {
        //        // Validar si la orden tiene una guia, si tiene una guia activa se registra en el historial y se actualiza la nueva guia.
        //        var guias_anteriores = db.ShipmentTrackings.Where(x => x.RequestId == RequestId).ToList();
        //        var historial_guias = db.ArchivedLabels.Where(x => x.RequestId == RequestId).Count();


        //        if (guias_anteriores != null)
        //        {
        //            using (var com = db.Database.BeginTransaction())
        //            {
        //                try
        //                {
        //                    // Insertar guia anterior en historial: ArchivedLabels
        //                    foreach (var item in guias_anteriores)
        //                    {
        //                        db.ArchivedLabels.Add(new ArchivedLabels()
        //                        {
        //                            RequestId = item.RequestId,
        //                            CarrierId = item.CarrierId,
        //                            CreatedDate = item.CreatedDate,
        //                            TrackingNumber = item.TrackingNumber,
        //                            ImageFormat = item.ImageFormat,
        //                            GraphicImage = item.GraphicImage,
        //                            ShipmentIdentificationNumber = item.ShipmentIdentificationNumber,
        //                            url_tracking = item.url_trackinglabel,
        //                            ExpirationDate = DateTime.Now,
        //                            Attempt = null
        //                        });
        //                    }
        //                    db.SaveChanges();

        //                    // Eliminar guias anteriores de la tabla original
        //                    db.ShipmentTrackings.RemoveRange(guias_anteriores);
        //                    db.SaveChanges();

        //                    //Agregar nueva  guia a la tabla principal

        //                    db.ShipmentTrackings.Add(new ShipmentTracking()
        //                    {
        //                        RequestId = RequestId,
        //                        CarrierId = CarrierId,
        //                        CreatedDate = DateTime.Now,
        //                        TrackingNumber = _carrierShipmentResponse.internalKey.ToString(),
        //                        ImageFormat = "PDF",
        //                        GraphicImage = _carrierShipmentResponse.pdf,
        //                        ShipmentIdentificationNumber = _carrierShipmentResponse.trackingId.ToString()
        //                    });

        //                    db.SaveChanges();
        //                    com.Commit();
        //                    return true;
        //                }
        //                catch (Exception ex)
        //                {
        //                    com.Rollback();

        //                    var saveJsonError = SaveErrorLogs(ex.Message, "Error al insertar RequestId:" + RequestId + " guia nueva:"+ _carrierShipmentResponse.trackingId.ToString());

        //                    return false;
        //                }
        //            }
        //        }
        //        else {
        //            using (var com = db.Database.BeginTransaction())
        //            {
        //                try
        //                {
        //                    db.ShipmentTrackings.Add(new ShipmentTracking()
        //                    {
        //                        RequestId = RequestId,
        //                        CarrierId = CarrierId,
        //                        CreatedDate = DateTime.Now,
        //                        TrackingNumber = _carrierShipmentResponse.internalKey.ToString(),
        //                        ImageFormat = "PDF",
        //                        GraphicImage = _carrierShipmentResponse.pdf,
        //                        ShipmentIdentificationNumber = _carrierShipmentResponse.trackingId.ToString()
        //                    });

        //                    db.SaveChanges();

        //                    com.Commit();

        //                    return true;
        //                }
        //                catch (Exception ex)
        //                {
        //                    com.Rollback();

        //                    var saveJsonError = SaveErrorLogs(ex.Message, "Ocurrio error al guardar datos de envío: RequestId" + RequestId);

        //                    return false;
        //                }
        //            }
        //        }
        //    }
        //}

        public static bool CarrierSaveNewShipmentTracking(CarrierShipmentResponse _carrierShipmentResponse, int RequestId, int CarrierId)
        {
            using (var db = DBHelper.GetDatabase())
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // Obtener guias anterirores
                        var guias_anteriores = db.ShipmentTrackings.Where(x => x.RequestId == RequestId).ToList();
                        var tracking = db.TrackShipmentCarrier.Where(x => x.RequestId == RequestId).ToList();
                        var tracking_dhl = db.TrackShipmentDHLs.Where(x => x.RequestId == RequestId).ToList();

                        //  Si existen guias, guardarlas en el historial
                        if (guias_anteriores.Any())
                        {

                            foreach (var item in guias_anteriores)
                            {
                                db.ArchivedLabels.Add(new ArchivedLabels()
                                {
                                    RequestId = item.RequestId,
                                    CarrierId = item.CarrierId,
                                    CreatedDate = item.CreatedDate,
                                    TrackingNumber = item.TrackingNumber,
                                    ImageFormat = item.ImageFormat,
                                    GraphicImage = item.GraphicImage,
                                    ShipmentIdentificationNumber = item.ShipmentIdentificationNumber,
                                    url_tracking = item.url_trackinglabel,
                                    ExpirationDate = DateTime.Now,
                                    Attempt = GetNextAttemptNumber(RequestId, db)
                                });
                            }

                            if (tracking != null)
                            {
                                db.TrackShipmentCarrier.RemoveRange(tracking);
                                db.TrackShipmentDHLs.RemoveRange(tracking_dhl);
                            }

                            // Eliminar guias existentes despues de respaldar info
                            db.ShipmentTrackings.RemoveRange(guias_anteriores);
                        }

                        // Agregar nueva guia
                        var newTracking = new ShipmentTracking()
                        {
                            RequestId = RequestId,
                            CarrierId = CarrierId,
                            CreatedDate = DateTime.Now,
                            TrackingNumber = _carrierShipmentResponse.internalKey?.ToString() ?? string.Empty,
                            ImageFormat = "PDF",
                            GraphicImage = _carrierShipmentResponse.pdf,
                            ShipmentIdentificationNumber = _carrierShipmentResponse.trackingId?.ToString() ?? string.Empty

                        };

                        db.ShipmentTrackings.Add(newTracking);

                        // Guardar todos los cambios
                        db.SaveChanges();
                        transaction.Commit();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        var errorMessage = $"Error al insertar RequestId: {RequestId}, ShipmentIdentificationNumber: {_carrierShipmentResponse.trackingId}, GraphicImage: {_carrierShipmentResponse.pdf}";
                        var saveJsonError = SaveErrorLogs(ex.Message, errorMessage);


                        System.Diagnostics.Debug.WriteLine($"CarrierSaveNewShipmentTracking Error: {ex}");
                        EmailService email = new EmailService();
                        email.SendErrorLogNotificationV(email.ErrorLogNotificationTemplate(RequestId.ToString(), "Error al guardar guia", errorMessage + $" carrierId:{CarrierId} TRACKING_NUMBER:{_carrierShipmentResponse.internalKey?.ToString() ?? string.Empty}" ));
                        return false;
                    }
                }
            }
        }

        public static int GetNextAttemptNumber(int requestId, iPickEntities db)
        {
            var maxAttempt = db.ArchivedLabels
                .Where(x => x.RequestId == requestId)
                .Max(x => (int?)x.Attempt) ?? 0;
            return maxAttempt + 1;
        }

        public static List<string> GetPDFShipmentTracking(int OrderId)
        {
            try
            {
                using (var db = DBHelper.GetDatabase())
                {
                    var graph = db.SupplyOrder
                                .Include(i => i.Request.ShipmentTracking)
                                .Where(w => w.Id == OrderId).FirstOrDefault();

                    return graph.Request.ShipmentTracking.Select(x => x.GraphicImage).ToList();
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

                        var saveJsonError = SaveErrorLogs(ex.Message, "ERROR 540 :Ocurrio error al guardar costo de envio: " + "RequestId: " + RequestId);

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
                        var saveJsonError = SaveErrorLogs(ex.Message, "ERROR 540 :Ocurrio error al guardar detalle de pedido: " + "guia: " + guide);
                        com.Rollback();

                        return false;
                    }
                }
            }

        }

        public static string FillJsonBase_CreateMultipleGuides(int carrierId, CarrierShipmentRequest _carrierGetOrderShipment)
        {
            DataSet ds = Dbsp.getDataCarrierRequest(carrierId.ToString());
            string jsonShipment = ds.Tables[0].Rows[0]["BaseJson_CreateGuide"].ToString();
            string jsonItem = ds.Tables[0].Rows[0]["BaseJson_CreateGuide_Item"].ToString();
            string jsonPackage = ds.Tables[0].Rows[0]["BaseJson_CreateGuide_Package"].ToString();
            string jsonRequest = ds.Tables[0].Rows[0]["BaseJson_CreateGuide_Shipment"].ToString();

            var jsonRequestShipment = string.Empty;
            //int contador_item = 0;

            CommonMethod obj = new CommonMethod();

            if (String.IsNullOrEmpty(jsonPackage) == false)
            {
                var package_d = new Dictionary<string, string>();
                var items_dpack = new Dictionary<string, string>();
                string fillPackage = string.Empty;
                string fillitemPackage = string.Empty;

                string jsonPackage_loop = jsonPackage;
                string jsonItem_loop = jsonItem;
                string jsonShipment_loop = jsonShipment;

                foreach (var pack in _carrierGetOrderShipment.trip.packages)
                {
                    foreach (var item in pack.items)
                    {
                        var total_items = pack.items.Count();
                        items_dpack.Add("{{item_size}}", item.size);
                        items_dpack.Add("{{item_pieces}}", (item.pieces).ToString());
                        items_dpack.Add("{{item_ServiceCode}}", (item.pieces).ToString());
                        items_dpack.Add("{{item_description}}", item.description);
                        items_dpack.Add("{{item_weight}}", Math.Ceiling(Convert.ToDecimal(pack.package_weigth)).ToString());
                        items_dpack.Add("{{item_length}}", Math.Ceiling(Convert.ToDecimal(pack.package_length)).ToString());
                        items_dpack.Add("{{item_width}}", Math.Ceiling(Convert.ToDecimal(pack.package_width)).ToString());
                        items_dpack.Add("{{item_height}}", Math.Ceiling(Convert.ToDecimal(pack.package_height)).ToString());
                        items_dpack.Add("{{product_serviceCode}}", item.product_service_code);
                        fillitemPackage = fillitemPackage + obj.replaceMultipleString(jsonItem_loop, items_dpack) + ",";
                        items_dpack.Clear();
                    }

                    package_d.Add("{{item_height_float}}", pack.package_height);
                    package_d.Add("{{item_length_float}}", pack.package_length);
                    package_d.Add("{{item_weight_float}}", pack.package_weigth);
                    package_d.Add("{{item_width_float}}", pack.package_width);
                    package_d.Add("{{item_weight}}", Math.Ceiling(Convert.ToDecimal(pack.package_weigth)).ToString());
                    package_d.Add("{{item_length}}", Math.Ceiling(Convert.ToDecimal(pack.package_length)).ToString());
                    package_d.Add("{{item_width}}", Math.Ceiling(Convert.ToDecimal(pack.package_width)).ToString());
                    package_d.Add("{{item_height}}", Math.Ceiling(Convert.ToDecimal(pack.package_height)).ToString());
                    package_d.Add("{{items}}", fillitemPackage.TrimEnd(',', ' '));
                    //package_d.Add("{{items}}", jsonItem);
                    jsonPackage_loop = fillPackage + obj.replaceMultipleString(jsonPackage_loop, package_d) + ",";

                    jsonPackage_loop = jsonPackage_loop.TrimEnd(',', ' ');

                    var characters = new Dictionary<string, string>(){
                        //Datos de origen
                        {"{{sender_name}}", Regex.Replace(_carrierGetOrderShipment.trip.shipper_companyname.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{sender_lastname}}", " "},
                        //{"{{sender_lastname}}", _carrierGetOrderShipment.trip.shipper_companyname},
                        {"{{sender_phone}}",  Regex.Replace("+"+_carrierGetOrderShipment.trip.shipper_phone, @"\s+", "")},
                        {"{{sender_phone_sp}}", _carrierGetOrderShipment.trip.shipper_phone},
                        {"{{sender_phone_sf}}", Regex.Replace((_carrierGetOrderShipment.trip.shipper_phone.Replace( " ", "" )).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{sender_email}}", _carrierGetOrderShipment.trip.shipper_email },
                        {"{{sender_adressline1}}", Regex.Replace(_carrierGetOrderShipment.trip.shipper_name.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{sender_street}}",  Regex.Replace(_carrierGetOrderShipment.trip.shipper_street.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{sender_suburb}}", Regex.Replace(_carrierGetOrderShipment.trip.shipper_street.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{sender_city}}", Regex.Replace(_carrierGetOrderShipment.trip.shipper_city.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "") },
                        {"{{sender_state}}", Regex.Replace(_carrierGetOrderShipment.trip.shipper_state.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "") },
                        {"{{origin_address}}", _carrierGetOrderShipment.trip.shipper_name + ' ' + _carrierGetOrderShipment.trip.shipper_city +' '+ _carrierGetOrderShipment.trip.shipper_state },
                        {"{{origin_reference}}", _carrierGetOrderShipment.trip.shipper_reference},
                        {"{{origin_zipcode}}", _carrierGetOrderShipment.trip.shipper_postalcode },
                        //Datos destino
                        {"{{recipent_name}}", Regex.Replace((_carrierGetOrderShipment.trip.recipient_name.Replace("  "," ")).Normalize(NormalizationForm.FormD),@"[^a-zA-z0-9 ]+","" )},
                        {"{{recipent_lastname}}", " "},
                        //{"{{recipent_lastname}}", _carrierGetOrderShipment.trip.recipient_name},
                        {"{{recipent_phone}}", Regex.Replace("+"+_carrierGetOrderShipment.trip.recipient_phone, @"\s+", "")},
                        {"{{recipent_phone_sp}}", _carrierGetOrderShipment.trip.recipient_phone},
                        {"{{recipent_phone_sf}}", Regex.Replace((_carrierGetOrderShipment.trip.recipient_phone.Replace(" ", "" )).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{recipent_email}}", _carrierGetOrderShipment.trip.recipient_email},
                        {"{{recipient_city}}", Regex.Replace(_carrierGetOrderShipment.trip.recipient_city.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{dest_address}}",  Regex.Replace(( _carrierGetOrderShipment.trip.recipient_address.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "") },
                        {"{{dest_street}}", Regex.Replace((_carrierGetOrderShipment.trip.recipient_street.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{dest_street&number}}", Regex.Replace((_carrierGetOrderShipment.trip.recipient_street.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "") + " " + Regex.Replace((_carrierGetOrderShipment.trip.recipient_number.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{dest_reference}}", Regex.Replace((_carrierGetOrderShipment.trip.comments.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{dest_zipcode}}",   Regex.Replace((_carrierGetOrderShipment.trip.recipient_postalcode.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{dest_suburb}}",  Regex.Replace((_carrierGetOrderShipment.trip.recipient_suburb.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{dest_state}}", Regex.Replace((_carrierGetOrderShipment.trip.recipient_state.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{dest_exnumber}}", Regex.Replace((_carrierGetOrderShipment.trip.recipient_number.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "") },
                        {"{{dest_city}}", Regex.Replace((_carrierGetOrderShipment.trip.recipient_city.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},

                        {"{{items}}", jsonItem_loop },
                        {"{{packages}}", jsonPackage_loop },
                        {"{{deliveryType}}", _carrierGetOrderShipment.trip.deliveryType}, // para prueba, package.package_99min_deliveryType  definir por paquete individual o por por orden.
                        {"{{order_folio}}", _carrierGetOrderShipment.trip.orderFolio},
                        {"{{order_timestamp_d}}", _carrierGetOrderShipment.trip.order_timestamp_d},
                        {"{{order_timestamp_interval_e}}", _carrierGetOrderShipment.trip.order_timestamp_d},
                        {"{{order_timestamp_interval_s}}", _carrierGetOrderShipment.trip.order_timestamp_d},
                        {"{{order_timestamp_o}}", _carrierGetOrderShipment.trip.order_timestamp_d},
                        {"{{token}}", _carrierGetOrderShipment.token},
                        {"{{User}}", _carrierGetOrderShipment.user},
                        {"{{Password}}", _carrierGetOrderShipment.password},
                        {"{{TipoTarifa}}", _carrierGetOrderShipment.trip.tipoTarifa}

                    };

                    switch (carrierId)
                    {
                        case 5:
                            characters["{{sender_name}}"] = GetStringLength(characters["{{sender_name}}"], 30);
                            characters["{{sender_phone_sf}}"] = GetStringLength(characters["{{sender_phone_sf}}"].TrimStart('0', ' '), 10);
                            characters["{{sender_email}}"] = GetStringLength(characters["{{sender_email}}"], 50);
                            characters["{{sender_state}}"] = GetStringLength(characters["{{sender_state}}"], 50);
                            characters["{{sender_city}}"] = GetStringLength(characters["{{sender_city}}"], 50);
                            characters["{{sender_suburb}}"] = GetStringLength(characters["{{sender_suburb}}"], 50);
                            characters["{{origin_zipcode}}"] = GetStringLength(characters["{{origin_zipcode}}"], 5);
                            characters["{{sender_adressline1}}"] = GetStringLength(characters["{{sender_adressline1}}"], 25);
                            characters["{{recipent_name}}"] = GetStringLength(characters["{{recipent_name}}"], 30);
                            characters["{{recipent_phone_sf}}"] = GetStringLength(characters["{{recipent_phone_sf}}"], 10);
                            characters["{{dest_state}}"] = GetStringLength(characters["{{dest_state}}"], 50);
                            characters["{{dest_city}}"] = GetStringLength(characters["{{dest_city}}"], 50);
                            characters["{{dest_suburb}}"] = GetStringLength(characters["{{dest_suburb}}"], 50);
                            characters["{{dest_zipcode}}"] = GetStringLength(characters["{{dest_zipcode}}"], 50);
                            characters["{{dest_street}}"] = GetStringLength(characters["{{dest_street}}"], 25);
                            characters["{{dest_exnumber}}"] = GetStringLength(characters["{{dest_exnumber}}"], 5);

                            break;
                    }

                    jsonRequestShipment = jsonRequestShipment + obj.replaceMultipleString(jsonShipment_loop, characters) + ',';

                    package_d.Clear();
                    fillPackage = string.Empty;
                    fillitemPackage = string.Empty;
                    jsonPackage_loop = jsonPackage;
                    jsonItem_loop = jsonItem;
                    jsonShipment_loop = jsonShipment;
                }

            }


            jsonRequestShipment = jsonRequestShipment.TrimEnd(',', ' ');

            if (String.IsNullOrEmpty(jsonRequest) == false)
            {
                var shipment = new Dictionary<string, string>()
                {
                    {"{{shipments}}", jsonRequestShipment}
                };
                jsonRequestShipment = obj.replaceMultipleString(jsonRequest, shipment);
            }

            return jsonRequestShipment;
        }

        public static string FillJsonBase_DocGuide(int carrierId, CarrierShipmentResponse carrierShipmentResponse)
        {
            CommonMethod obj = new CommonMethod();
            DataSet ds = Dbsp.getDataCarrierRequest(carrierId.ToString());
            string jsonBase = ds.Tables[0].Rows[0]["BaseJson_DocGuide"].ToString();

            var characters = new Dictionary<string, string>(){
                    {"{identifier}", carrierShipmentResponse.trackingId},
                    {"{size}", "zebra"}
             };

            var jsonRequestShipment = obj.replaceMultipleString(jsonBase, characters);
            return jsonRequestShipment;
        }

        public static string FillJsonBase_Pricing(string size, string deliveryType, int carrierId)
        {
            CommonMethod obj = new CommonMethod();
            DataSet ds = Dbsp.getDataCarrierRequest(carrierId.ToString());
            string jsonBase = ds.Tables[0].Rows[0]["BaseJson_Pricing"].ToString();

            var characters = new Dictionary<string, string>(){
                    {"{{size}}", size},
                    {"{{delivery_type}}", deliveryType}
             };

            var jsonRequestShipment = obj.replaceMultipleString(jsonBase, characters);
            return jsonRequestShipment;
        }
        public static string FillJsonBase_Coverage(int carrierId, CarrierShipmentRequest carrierShipmentResponse)
        {
            CommonMethod obj = new CommonMethod();
            DataSet ds = Dbsp.getDataCarrierRequest(carrierId.ToString());
            string jsonBase = ds.Tables[0].Rows[0]["BaseJson_Coverage"].ToString();

            var characters = new Dictionary<string, string>(){
                    {"{{Usuario}}",carrierShipmentResponse.user},
                    {"{{Password}}",carrierShipmentResponse.password},
                    {"{{origin_zipcode}}", carrierShipmentResponse.trip.shipper_postalcode},
                    {"{{dest_zipcode}}", carrierShipmentResponse.trip.recipient_postalcode},
                    {"{{package_height}}", carrierShipmentResponse.trip.packages[0].package_height},
                    {"{{package_length}}", carrierShipmentResponse.trip.packages[0].package_length},
                    {"{{package_weigth}}", carrierShipmentResponse.trip.packages[0].package_weigth},
                    {"{{package_width}}", carrierShipmentResponse.trip.packages[0].package_width}
                };

            var jsonRequestShipment = obj.replaceMultipleString(jsonBase, characters);
            return jsonRequestShipment;
        }

        public static string FillJsonBase_CreateSingleGuide(int carrierId, CarrierShipmentRequest _carrierGetOrderShipment)
        {
            DataSet ds = Dbsp.getDataCarrierRequest(carrierId.ToString());
            string jsonRequest = ds.Tables[0].Rows[0]["BaseJson_CreateGuide"].ToString();
            string jsonItem = ds.Tables[0].Rows[0]["BaseJson_CreateGuide_Item"].ToString();
            string jsonPackage = ds.Tables[0].Rows[0]["BaseJson_CreateGuide_Package"].ToString();
            string fillPackage = string.Empty;
            string fillitemPackage = string.Empty;
            string jsonPackage_loop = jsonPackage;
            //int contador_item = 0;

            CommonMethod obj = new CommonMethod();

            if (String.IsNullOrEmpty(jsonItem) == false)
            {
                var items_d = new Dictionary<string, string>();
                string fillitem = string.Empty;
                foreach (var pack in _carrierGetOrderShipment.trip.packages)
                {
                    foreach (var item in pack.items)
                    {
                        var total_items = pack.items.Count();
                        items_d.Add("{{item_size}}", item.size);
                        items_d.Add("{{item_description}}", item.description);
                        items_d.Add("{{item_weight}}", Math.Round(Convert.ToDecimal(pack.package_weigth)).ToString());
                        items_d.Add("{{item_length}}", Math.Round(Convert.ToDecimal(pack.package_length)).ToString());
                        items_d.Add("{{item_width}}", Math.Round(Convert.ToDecimal(pack.package_width)).ToString());
                        items_d.Add("{{item_height}}", Math.Round(Convert.ToDecimal(pack.package_height)).ToString());
                        fillitem = fillitem + obj.replaceMultipleString(jsonItem, items_d) + ",";
                        items_d.Clear();
                    }
                }
                jsonItem = fillitem.TrimEnd(',', ' ');
            }

            if (String.IsNullOrEmpty(jsonPackage) == false)
            {
                var package_d = new Dictionary<string, string>();
                var items_dpack = new Dictionary<string, string>();


                foreach (var pack in _carrierGetOrderShipment.trip.packages)
                {
                    foreach (var item in pack.items)
                    {
                        items_dpack.Add("{{item_size}}", item.size);
                        items_dpack.Add("{{item_description}}", item.description);
                        items_dpack.Add("{{item_weight}}", Math.Round(Convert.ToDecimal(pack.package_weigth)).ToString());
                        items_dpack.Add("{{item_length}}", Math.Round(Convert.ToDecimal(pack.package_length)).ToString());
                        items_dpack.Add("{{item_width}}", Math.Round(Convert.ToDecimal(pack.package_width)).ToString());
                        items_dpack.Add("{{item_height}}", Math.Round(Convert.ToDecimal(pack.package_height)).ToString());
                        items_dpack.Add("{{item_SKU}}", item.SKU);
                        items_dpack.Add("{{item_pieces}}", item.pieces.ToString());
                        fillitemPackage = fillitemPackage + obj.replaceMultipleString(jsonItem, items_dpack) + ",";
                        items_dpack.Clear();
                    }

                    package_d.Add("{{item_height_float}}", pack.package_height);
                    package_d.Add("{{item_length_float}}", pack.package_length);
                    package_d.Add("{{item_weight_float}}", pack.package_weigth);
                    package_d.Add("{{item_width_float}}", pack.package_width);
                    package_d.Add("{{item_weight}}", Math.Ceiling(Convert.ToDecimal(pack.package_weigth)).ToString());
                    package_d.Add("{{item_length}}", Math.Ceiling(Convert.ToDecimal(pack.package_length)).ToString());
                    package_d.Add("{{item_width}}", Math.Ceiling(Convert.ToDecimal(pack.package_width)).ToString());
                    package_d.Add("{{item_height}}", Math.Ceiling(Convert.ToDecimal(pack.package_height)).ToString());
                    package_d.Add("{{items}}", fillitemPackage.TrimEnd(',', ' '));
                    jsonPackage_loop = fillPackage + obj.replaceMultipleString(jsonPackage_loop, package_d) + ",";
                    fillPackage = jsonPackage_loop;
                    jsonPackage_loop = jsonPackage;
                    package_d.Clear();
                    //jsonPackage = fillPackage + obj.replaceMultipleString(jsonPackage, package_d) + ",";
                }
                fillPackage = fillPackage.TrimEnd(',', ' ');
            }

            var characters = new Dictionary<string, string>(){
                        //Datos de origen
                        {"{{sender_name}}", Regex.Replace(_carrierGetOrderShipment.trip.shipper_companyname.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{sender_lastname}}", " "},
                        //{"{{sender_lastname}}", _carrierGetOrderShipment.trip.shipper_companyname},
                        {"{{sender_phone}}",  Regex.Replace("+"+_carrierGetOrderShipment.trip.shipper_phone, @"\s+", "")},
                        {"{{sender_phone_sp}}", _carrierGetOrderShipment.trip.shipper_phone},
                        {"{{sender_phone_sf}}", Regex.Replace((_carrierGetOrderShipment.trip.shipper_phone.Replace( " ", "" )).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{sender_email}}", _carrierGetOrderShipment.trip.shipper_email },
                        {"{{sender_adressline1}}", Regex.Replace(_carrierGetOrderShipment.trip.shipper_name.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{sender_street}}",  Regex.Replace(_carrierGetOrderShipment.trip.shipper_street.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{sender_suburb}}", Regex.Replace(_carrierGetOrderShipment.trip.shipper_street.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{sender_city}}", Regex.Replace(_carrierGetOrderShipment.trip.shipper_city.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "") },
                        {"{{sender_state}}", Regex.Replace(_carrierGetOrderShipment.trip.shipper_state.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "") },
                        {"{{origin_address}}", _carrierGetOrderShipment.trip.shipper_name +' '+ _carrierGetOrderShipment.trip.shipper_street +' '+ _carrierGetOrderShipment.trip.shipper_city +' '+ _carrierGetOrderShipment.trip.shipper_state },
                        {"{{origin_reference}}", " "},
                        {"{{origin_zipcode}}", _carrierGetOrderShipment.trip.shipper_postalcode },
                        //Datos destino
                        {"{{recipent_name}}", Regex.Replace((_carrierGetOrderShipment.trip.recipient_name.Replace("  "," ")).Normalize(NormalizationForm.FormD),@"[^a-zA-z0-9 ]+","" )},
                        {"{{recipent_lastname}}", " "},
                        //{"{{recipent_lastname}}", _carrierGetOrderShipment.trip.recipient_name},
                        {"{{recipent_phone}}", Regex.Replace("+"+_carrierGetOrderShipment.trip.recipient_phone, @"\s+", "")},
                        {"{{recipent_phone_sp}}", _carrierGetOrderShipment.trip.recipient_phone},
                        {"{{recipent_phone_sf}}", Regex.Replace((_carrierGetOrderShipment.trip.recipient_phone.Replace(" ", "" )).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{recipent_email}}", _carrierGetOrderShipment.trip.recipient_email},
                        {"{{recipient_city}}", Regex.Replace(_carrierGetOrderShipment.trip.recipient_city.Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{dest_address}}",  Regex.Replace(( _carrierGetOrderShipment.trip.recipient_address.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "") },
                        {"{{dest_street}}", Regex.Replace((_carrierGetOrderShipment.trip.recipient_street.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{dest_street&number}}", Regex.Replace((_carrierGetOrderShipment.trip.recipient_street.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "") + " " + Regex.Replace((_carrierGetOrderShipment.trip.recipient_number.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{dest_reference}}", Regex.Replace((_carrierGetOrderShipment.trip.comments.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{dest_zipcode}}",   Regex.Replace((_carrierGetOrderShipment.trip.recipient_postalcode.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{dest_suburb}}",  Regex.Replace((_carrierGetOrderShipment.trip.recipient_suburb.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{dest_state}}", Regex.Replace((_carrierGetOrderShipment.trip.recipient_state.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},
                        {"{{dest_exnumber}}", Regex.Replace((_carrierGetOrderShipment.trip.recipient_number.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "") },
                        {"{{dest_city}}", Regex.Replace((_carrierGetOrderShipment.trip.recipient_city.Replace(@"\", "")).Normalize(NormalizationForm.FormD), @"[^a-zA-z0-9 ]+", "")},

                        {"{{items}}", fillitemPackage },
                        {"{{packages}}", fillPackage },
                        {"{{deliveryType}}", _carrierGetOrderShipment.trip.deliveryType}, // para prueba, package.package_99min_deliveryType  definir por paquete individual o por por orden.
                        {"{{order_folio}}", _carrierGetOrderShipment.trip.orderFolio},
                        {"{{order_timestamp_d}}", _carrierGetOrderShipment.trip.order_timestamp_d},
                        {"{{order_timestamp_interval_e}}", _carrierGetOrderShipment.trip.order_timestamp_d},
                        {"{{order_timestamp_interval_s}}", _carrierGetOrderShipment.trip.order_timestamp_d},
                        {"{{order_timestamp_o}}", _carrierGetOrderShipment.trip.order_timestamp_d},
                        {"{{token}}", _carrierGetOrderShipment.token},
                        {"{{User}}", _carrierGetOrderShipment.user},
                        {"{{Password}}", _carrierGetOrderShipment.password},
                        {"{{TipoTarifa}}", _carrierGetOrderShipment.trip.tipoTarifa}

                    };

            switch (carrierId)
            {
                case 5:
                    characters["{{sender_name}}"] = GetStringLength(characters["{{sender_name}}"], 30);
                    characters["{{sender_phone_sf}}"] = GetStringLength(characters["{{sender_phone_sf}}"].TrimStart('0', ' '), 10);
                    characters["{{sender_email}}"] = GetStringLength(characters["{{sender_email}}"], 50);
                    characters["{{sender_state}}"] = GetStringLength(characters["{{sender_state}}"], 50);
                    characters["{{sender_city}}"] = GetStringLength(characters["{{sender_city}}"], 50);
                    characters["{{sender_suburb}}"] = GetStringLength(characters["{{sender_suburb}}"], 50);
                    characters["{{origin_zipcode}}"] = GetStringLength(characters["{{origin_zipcode}}"], 5);
                    characters["{{sender_adressline1}}"] = GetStringLength(characters["{{sender_adressline1}}"], 25);
                    characters["{{recipent_name}}"] = GetStringLength(characters["{{recipent_name}}"], 30);
                    characters["{{recipent_phone_sf}}"] = GetStringLength(characters["{{recipent_phone_sf}}"], 10);
                    characters["{{dest_state}}"] = GetStringLength(characters["{{dest_state}}"], 50);
                    characters["{{dest_city}}"] = GetStringLength(characters["{{dest_city}}"], 50);
                    characters["{{dest_suburb}}"] = GetStringLength(characters["{{dest_suburb}}"], 50);
                    characters["{{dest_zipcode}}"] = GetStringLength(characters["{{dest_zipcode}}"], 50);
                    characters["{{dest_street}}"] = GetStringLength(characters["{{dest_street}}"], 25);
                    characters["{{dest_exnumber}}"] = GetStringLength(characters["{{dest_exnumber}}"], 5);
                    characters["{{dest_street}}"] = GetStringLength(characters["{{dest_street}}"], 25);
                    characters["{{dest_reference}}"] = GetStringLength(characters["{{dest_reference}}"], 25);
                    break;
            }

            var jsonRequestShipment = obj.replaceMultipleString(jsonRequest, characters);
            return jsonRequestShipment;

        }


        #endregion

        public static string GetStringLength(string text, int length)
        {
            string return_string = string.Empty;

            if (string.IsNullOrEmpty(text))
            {
                return_string = "";
                return return_string;
            }
            else
            {
                if (text.Length > length)
                {
                    return_string = text.Substring(0, length);

                    return return_string;
                }
                else
                {
                    return_string = text;

                    return return_string;
                }
            }
        }

        public async static Task<bool> SaveErrorLogs(string ErrorMessage, string UserMessage)
        {
            var db = DBHelper.GetDatabase();
            try
            {
                LogEvent log = new LogEvent
                {
                    LogDate = DateTime.Now,
                    LogErrorMessage = ErrorMessage,
                    LogMessageUser = UserMessage
                };
                db.LogEvent.Add(log);

                return db.SaveChanges() > 0;
            }
            catch (Exception ex)
            {

                return false;
            }

        }


    }
}