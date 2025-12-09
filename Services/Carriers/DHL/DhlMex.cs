using System.Runtime.Remoting;
using System.Web.Configuration;
using System;
using TorreControl.Services.Carriers.DHL;
using TorreControl.Models;
using System.Collections.Generic;
using TorreControl.Models.Carrier;
using TorreControl.Services;
using System.Linq;

namespace TorreControl.Services.Carriers
{
    public class DhlMex
    {
        private SoapService _SoapService;
        private string IdSitio = string.Empty;
        private string Password = string.Empty;
        private string Account = string.Empty;
        private string UsernameToken = string.Empty;

        public DhlMex()
        {
            IdSitio = WebConfigurationManager.AppSettings["DHLIdSitio"].ToString();
            Password = WebConfigurationManager.AppSettings["DHLPassword"].ToString();
            Account = WebConfigurationManager.AppSettings["DHLAccount"].ToString();
            UsernameToken = $"UsernameToken-IPICK2.0{DateTime.Now.ToString("yyyyMMddHHmmss")}";

        }

        public VMAlert DhlRate(int SupplyOrderId, string ExternalOrderId, int RequestId)
        {
            VMAlert _AlertViewModel = new VMAlert();
            try
            {
                string msg = string.Empty;

                var _DHLRateRequest = DHLGetOrderRate(SupplyOrderId, ref msg);

                if (_DHLRateRequest == null)
                {
                    _AlertViewModel.Message = msg;
                    _AlertViewModel.Type = "error";
                    return _AlertViewModel;
                }

                _DHLRateRequest.UsernameToken = UsernameToken;
                _DHLRateRequest.Username = IdSitio;
                _DHLRateRequest.Password = Password;
                _DHLRateRequest.Account = Account;

                _SoapService = new SoapService();

                var responseRate = _SoapService.GetRate(_DHLRateRequest).GetAwaiter().GetResult();

                if (responseRate != null)
                {
                    bool SaveRate = SaveNewRateDHL(responseRate, RequestId);

                    //Generacion de Shipping
                    if (SaveRate)
                    {
                        _AlertViewModel = DhlShipping(ExternalOrderId, SupplyOrderId, RequestId);
                    }
                    else
                    {
                        _AlertViewModel.Message = "No fue posible generar el rate de DHL";
                        _AlertViewModel.Type = "error";

                    }
                }
                else
                {
                    _AlertViewModel.Message = $"{_SoapService.Error.Code} - {_SoapService.Error.Message}";
                    _AlertViewModel.Type = "error";
                }

                return _AlertViewModel;
            }
            catch (Exception ex)
            {
                _AlertViewModel.Message = ex.Message;
                _AlertViewModel.Type = "error";
                // var saveJsonError = CatalogBC.SaveErrorLogs(ex.Message, "Ocurrio error al generar rate:" + this.GetType().Name);

                return _AlertViewModel;
            }
        }

        private VMAlert DhlShipping(string ExternalOrderId, int SupplyOrderId, int RequestId)
        {
            VMAlert _AlertViewModel = new VMAlert();

            try
            {
                string msg = string.Empty;

                var _DHLShipmentRequest = DHLGetOrderShipment(ExternalOrderId, SupplyOrderId, ref msg);

                if (_DHLShipmentRequest == null)
                {
                    _AlertViewModel.Message = msg;
                    _AlertViewModel.Type = "error";
                    return _AlertViewModel;
                }

                _DHLShipmentRequest.UsernameToken = UsernameToken;
                _DHLShipmentRequest.Username = IdSitio;
                _DHLShipmentRequest.Password = Password;
                _DHLShipmentRequest.Account = Account;

                _SoapService = new SoapService();

                var responseShip = _SoapService.GetShipping(_DHLShipmentRequest).GetAwaiter().GetResult();

                if (responseShip != null)
                {

                    bool saveShip = DHLSaveNewShipmentTracking(responseShip, RequestId);

                    if (saveShip)
                    {
                        _AlertViewModel.Message = $"Guía generada exitosamente '{responseShip.ShipmentIdentificationNumber}', ahora puedes realizar su impresion.";
                        _AlertViewModel.success = true;
                        _AlertViewModel.Type = "success";
                    }
                    else
                    {
                        _AlertViewModel.Message = "No fue posible generar la guia de DHL.";
                        _AlertViewModel.Type = "error";
                    }
                }
                else
                {
                    _AlertViewModel.Message = $"{_SoapService.Error.Code} - {_SoapService.Error.Message}";
                    _AlertViewModel.Type = "error";
                }

                return _AlertViewModel;
            }
            catch (Exception ex)
            {
                _AlertViewModel.Message = ex.Message;
                //var saveJsonError = CatalogBC.SaveErrorLogs(ex.Message, "Ocurrio error al generar guia:" + this.GetType().Name);

                return _AlertViewModel;
            }
        }


        public static DHLRateRequest DHLGetOrderRate(int SupplyOrderId, ref string message)
        {
            try
            {
                var db = new iPickEntities();

                SupplyOrder data_supply_orders = new SupplyOrder();
                VIEW_IPICK_TIENDAS_INV shipper = new VIEW_IPICK_TIENDAS_INV();
                ExternalDestination_Ipick recipient = new ExternalDestination_Ipick();
                List<RateRequestedPackages> RateRequestedPackages = new List<RateRequestedPackages>();

                CarrierService.GetOrdersGeneric(SupplyOrderId, ref data_supply_orders, ref shipper, ref recipient);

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

                DateTime? _fechaactiva = DateTime.Now;

                //Fecha de programación: proximo dia disponible
                // _fechaactiva = new DateTime(2025,3,16);
                DateTime oDate = DateTime.Parse(_fechaactiva.ToString());
                var parameters = db.GetConfigParameter().ToDictionary(t => t.Name, t => t.Value);
                List<string> dias_indisponibles = parameters["dias_nodisponibles_DHL"].Split(',').ToList();
                var culture = new System.Globalization.CultureInfo("es-ES");
                string dia_actual = culture.DateTimeFormat.GetDayName(oDate.DayOfWeek);
                int siguiente_lunes;
                if (dias_indisponibles.Contains(dia_actual) == true)
                {
                    siguiente_lunes = ((int)DayOfWeek.Monday - (int)oDate.DayOfWeek + 7) % 7;
                    _fechaactiva = oDate.AddDays(siguiente_lunes);
                }

                /* "iPick Tiendas" = 1 && "iPick eComm"   = 2 */
                _fechaactiva = db.GetnextDayAvailableCarrier(DateTime.Now, 1).FirstOrDefault();

                DHLRateRequest _DHLRateRequest = new DHLRateRequest()
                {
                    Shipper = new RateShipper()
                    {
                        City = shipper.address_city,
                        PostalCode = shipper.address_zip_code,
                        CountryCode = "MX"
                    },
                    Recipient = new RateRecipient()
                    {
                        City = recipient.City,
                        PostalCode = recipient.PostalCode,
                        CountryCode = "MX"
                    },
                    //ShipTimestamp = DateTime.Now.ToString("yyyy-MM-ddThh:00:00+00:00"),//"2021-02-01T18:00:00+00:00"
                    ShipTimestamp = _fechaactiva.Value.ToString("yyyy-MM-ddThh:00:00+00:00"),//"2021-02-01T18:00:00+00:00"

                    DropOffType = DropOffType_DHLConstants.REGULAR_PICKUP,
                    UnitOfMeasurement = UnitOfMeasurement_DHLConstants.SI,
                    Content = Content_DHLConstants.NON_DOCUMENTS,
                    PaymentInfo = PaymentInfo_DHLConstants.DDU,
                };

                _DHLRateRequest.RequestedPackages = new List<Models.Carrier.RateRequestedPackages>();

                var products = (from sod in data_supply_orders.SupplyOrderDetail
                                join vp in db.VIEW_IPICK_PRODUCTOS on sod.SKU equals vp.Sku
                                select new
                                {
                                    sod.SKU,
                                    SuppliedQtty = sod.AuditedQtty != null ? sod.AuditedQtty.Value : sod.SuppliedQtty,
                                    vp.Width,
                                    vp.Height,
                                    vp.Lenght,
                                    vp.Weight
                                }).ToList();

                //Volumen Total
                decimal? totalValue = 0;
                foreach (var item in products)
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
                foreach (var item in products)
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


                        _DHLRateRequest.RequestedPackages.Add(new RateRequestedPackages
                        {
                            Number = i.ToString(),
                            Weight = new RateWeight()
                            {
                                value = Math.Round(totalWeight.Value, 2).ToString()
                            },
                            Dimensions = new RateDimensions()
                            {
                                Length = totalVolumen.lenght.ToString(),
                                Width = totalVolumen.width.ToString(),
                                Height = totalVolumen.height.ToString()
                            }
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

                    _DHLRateRequest.RequestedPackages.Add(new RateRequestedPackages
                    {
                        Number = i.ToString(),
                        Weight = new RateWeight()
                        {
                            value = Math.Round(totalWeight.Value, 2).ToString()
                        },
                        Dimensions = new RateDimensions()
                        {
                            Length = totalVolumen.lenght.ToString(),
                            Width = totalVolumen.width.ToString(),
                            Height = totalVolumen.height.ToString()
                        }
                    });

                    ++i;
                }

                #endregion


                if (_DHLRateRequest.RequestedPackages.Count <= 0)
                {
                    message = "La información de los productos a enviar del Pedido no se encuentra disponible.";
                }

                return _DHLRateRequest;
            }
            catch (Exception ex)
            {
                //var saveJsonError = CatalogBC.SaveErrorLogs(ex.Message, "Ocurrio error al generar rate:" + nameof(CarrierBC).ToString());
                return null;
            }
        }

        public static DHLShipmentRequest DHLGetOrderShipment(string ExternalOrderId, int SupplyOrderId, ref string message)
        {
            try
            {
                var db = new iPickEntities();

                SupplyOrder data_supply_orders = new SupplyOrder();
                VIEW_IPICK_TIENDAS_INV shipper = new VIEW_IPICK_TIENDAS_INV();
                ExternalDestination_Ipick recipient = new ExternalDestination_Ipick();

                CarrierService.GetOrdersGeneric(SupplyOrderId, ref data_supply_orders, ref shipper, ref recipient);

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
                var typeServiceDHL = CarrierService.GetPostalCode(recipient.PostalCode.Trim(), location_code);

                if (typeServiceDHL == null)
                {
                    message = "La información de envío del Pedido no se encuentra disponible.";
                    return null;
                }

                DateTime? _fechaactiva = DateTime.Now;

                //Fecha de programación: proximo dia disponible
                // _fechaactiva = new DateTime(2025,3,16);
                DateTime oDate = DateTime.Parse(_fechaactiva.ToString());
                var parameters = db.GetConfigParameter().ToDictionary(t => t.Name, t => t.Value);
                List<string> dias_indisponibles = parameters["dias_nodisponibles_DHL"].Split(',').ToList();
                var culture = new System.Globalization.CultureInfo("es-ES");
                string dia_actual = culture.DateTimeFormat.GetDayName(oDate.DayOfWeek);
                int siguiente_lunes;
                if (dias_indisponibles.Contains(dia_actual) == true)
                {
                    siguiente_lunes = ((int)DayOfWeek.Monday - (int)oDate.DayOfWeek + 7) % 7;
                    _fechaactiva = oDate.AddDays(siguiente_lunes);
                }

                /* "iPick Tiendas" = 1 && "iPick eComm"   = 2 */
                _fechaactiva = db.GetnextDayAvailableCarrier(DateTime.Now, 1).FirstOrDefault();


                DHLShipmentRequest _DHLShipmentRequest = new DHLShipmentRequest()
                {
                    DropOffType = DropOffType_DHLConstants.REGULAR_PICKUP,
                    ServiceType = typeServiceDHL.ServiceTypeDHL,
                    Currency = "MXN",
                    UnitOfMeasurement = UnitOfMeasurement_DHLConstants.SI,
                    PackagesCount = PackagesCount_DHLConstants.One,
                    RequestWaybillDocument = RequestWaybillDocument_DHLConstants.Y,
                    //ShipTimestamp = $"{ DateTime.Now.ToString("yyyy-MM-dd") }T{DateTime.Now.AddHours(1).ToString("HH:mm")}:00GMT-06:00",
                    ShipTimestamp = $"{_fechaactiva.Value.ToString("yyyy-MM-dd")}T{_fechaactiva.Value.AddHours(1).ToString("HH:mm")}:00GMT-06:00",
                    PaymentInfo = PaymentInfo_DHLConstants.DDU,
                    Description = Description_DHLConstants.Multivitaminas,
                    Shipper = new ShipmentShipper()
                    {
                        Contact = new ShipmentContact()
                        {
                            PersonName = shipper.address_line1, //  "Priv. La Puerta, Pq. Ind. La Puerta",
                            CompanyName = shipper.address_name, // "GNC México",
                            PhoneNumber = shipper.contact_number, // "01 800 462 8483",
                            EmailAddress = shipper.address_email // "contacto@gnc.com.mx"
                        },
                        Address = new ShipmentAddress()
                        {
                            StreetLines = shipper.address_line2, // "Bodega #2990-5 y 2990-6",
                            City = $"{shipper.address_city}, {shipper.address_state}", //  "Santa Catarina, N.L.",
                            PostalCode = shipper.address_zip_code, // "66350",
                            CountryCode = "MX"
                        }
                    },
                    Recipient = new ShipmentRecipient()
                    {
                        Contact = new ShipmentContact()
                        {
                            PersonName = recipient.Name, //"eurocaria 19",
                            CompanyName = recipient.Name, // "Ricardo Garcia",
                            PhoneNumber = recipient.Phone, // "7773525475",
                            EmailAddress = recipient.ExternalId // "prueba13.morwi1@gmail.com"

                            //PersonName = $"{recipient.Street} {recipient.Number}", //"eurocaria 19",
                            //CompanyName = recipient.Name, // "Ricardo Garcia",
                            //PhoneNumber = recipient.Phone, // "7773525475",
                            //EmailAddress = recipient.ExternalId // "prueba13.morwi1@gmail.com"
                        },
                        Address = new ShipmentAddress()
                        {
                            StreetLines = $"{recipient.Street} {recipient.Number}", // "Villa Santiago",
                            City = recipient.City, //"Cuernavaca",
                            StreetLines2 = recipient.Suburb,
                            StreetLines3 = recipient.AddressReference,
                            PostalCode = recipient.PostalCode, // "62306",
                            CountryCode = "MX"

                            //StreetLines = recipient.City, // "Villa Santiago",
                            //City = recipient.State, //"Cuernavaca",
                            //PostalCode = recipient.PostalCode, // "62306",
                            //CountryCode = "MX"
                        }
                    }
                };

                _DHLShipmentRequest.RequestedPackages = new List<ShipmentRequestedPackages>();

                var products = (from sod in data_supply_orders.SupplyOrderDetail
                                join vp in db.VIEW_IPICK_PRODUCTOS on sod.SKU equals vp.Sku
                                select new
                                {
                                    sod.SKU,
                                    SuppliedQtty = sod.AuditedQtty != null ? sod.AuditedQtty.Value : sod.SuppliedQtty,
                                    vp.Width,
                                    vp.Height,
                                    vp.Lenght,
                                    vp.Weight
                                }).ToList();

                //Volumen Total
                decimal? totalValue = 0;
                foreach (var item in products)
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
                foreach (var item in products)
                {
                    totalWeight += (item.Weight * item.SuppliedQtty);

                    itemsQuantity += item.SuppliedQtty;
                }

                _DHLShipmentRequest.NumberOfPieces = itemsQuantity.ToString();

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


                        _DHLShipmentRequest.RequestedPackages.Add(new ShipmentRequestedPackages
                        {
                            InsuredValue = InsuredValue_DHLConstants.Cero,
                            Number = i.ToString(),
                            Weight = Math.Round(totalWeight.Value, 2).ToString(),
                            Dimensions = new ShipmentDimensions()
                            {
                                Length = totalVolumen.lenght.ToString(),
                                Width = totalVolumen.width.ToString(),
                                Height = totalVolumen.height.ToString()
                            },
                            CustomerReferences = ExternalOrderId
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

                    _DHLShipmentRequest.RequestedPackages.Add(new ShipmentRequestedPackages
                    {
                        InsuredValue = InsuredValue_DHLConstants.Cero,
                        Number = i.ToString(),
                        Weight = Math.Round(totalWeight.Value, 2).ToString(),
                        Dimensions = new ShipmentDimensions()
                        {
                            Length = totalVolumen.lenght.ToString(),
                            Width = totalVolumen.width.ToString(),
                            Height = totalVolumen.height.ToString()
                        },
                        CustomerReferences = ExternalOrderId
                    });

                    ++i;
                }

                #endregion

                if (_DHLShipmentRequest.RequestedPackages.Count <= 0)
                {
                    message = "La información de los productos a enviar del Pedido no se encuentra disponible.";
                    return null;
                }

                return _DHLShipmentRequest;
            }
            catch (Exception ex)
            {
                //var saveJsonError = CatalogBC.SaveErrorLogs(ex.Message, "Ocurrio error al consultar orden:" + nameof(CarrierBC).ToString());
                return null;
            }
        }

        public static bool SaveNewRateDHL(DHLRateResponse _DHLRateResponse, int RequestId)
        {
            using (var db = new iPickEntities())
            {

                //string jsonString = JsonConvert.SerializeObject(_DHLRateResponse);

                var _carrier = db.CarriersCatalog
                                .Where(w => w.ShortName.Trim() == _DHLRateResponse.Provider.code.Trim()).FirstOrDefault();

                string[] typeService = _carrier.ServiceType.Split(',');

                var _RateToSave = _DHLRateResponse.Provider.Service
                                    .Where(w => typeService.Contains(w.type)).ToList();


                DateTime current_date = DateTime.Now;

                using (var com = db.Database.BeginTransaction())
                {
                    try
                    {
                        foreach (var rates in _RateToSave)
                        {
                            foreach (var charges in rates.Charges.Charge)
                            {
                                db.CarrierRates.Add(new CarrierRate()
                                {
                                    RequestId = RequestId,
                                    CreatedDate = current_date,
                                    CarrierId = _carrier.Id,
                                    ServiceType = rates.type,
                                    Currency = rates.Charges.Currency,
                                    ChargeCode = charges.ChargeCode,
                                    ChargeType = charges.ChargeType,
                                    ChargeAmount = charges.ChargeAmount,
                                    DeliveryTime = rates.DeliveryTime,
                                    CutoffTime = rates.CutoffTime,
                                    NextBusinessDayInd = rates.NextBusinessDayInd
                                });

                                db.SaveChanges();
                            }
                        }

                        com.Commit();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        com.Rollback();

                        return false;
                    }
                }
            }

        }

        public bool DHLSaveNewShipmentTracking(DHLShipmentResponse _DHLShipmentResponse, int RequestId)
        {
            using (var db = new iPickEntities())
            {
                var _carrier = db.CarriersCatalog
                                .Where(w => w.ShortName.Trim() == "DHL").FirstOrDefault();

                // Obtener guias anterirores
                var guias_anteriores = db.ShipmentTrackings.Where(x => x.RequestId == RequestId).ToList();
                var tracking = db.TrackShipmentDHLs.Where(x => x.RequestId == RequestId).ToList();
                var tracking_carrier = db.TrackShipmentCarrier.Where(x => x.RequestId == RequestId).ToList();

                using (var com = db.Database.BeginTransaction())
                {
                    try
                    {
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
                                    Attempt = CarrierService.GetNextAttemptNumber(RequestId, db)
                                });
                            }

                            if(tracking != null) { 
                                db.TrackShipmentDHLs.RemoveRange(tracking);
                                db.TrackShipmentCarrier.RemoveRange(tracking_carrier);
                            }
                            // Eliminar guias existentes despues de respaldar info
                            db.ShipmentTrackings.RemoveRange(guias_anteriores);
                        }

                        db.ShipmentTrackings.Add(new ShipmentTracking()
                        {
                            RequestId = RequestId,
                            CarrierId = _carrier.Id,
                            CreatedDate = DateTime.Now,
                            TrackingNumber = _DHLShipmentResponse.PackagesResult.PackageResult.TrackingNumber,
                            ImageFormat = _DHLShipmentResponse.LabelImage.LabelImageFormat,
                            GraphicImage = _DHLShipmentResponse.LabelImage.GraphicImage,
                            ShipmentIdentificationNumber = _DHLShipmentResponse.ShipmentIdentificationNumber.ToString()
                        });

                        db.SaveChanges();

                        com.Commit();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        com.Rollback();

                        var errorMessage = $"Error al insertar RequestId: {RequestId}, ShipmentIdentificationNumber: {_DHLShipmentResponse.ShipmentIdentificationNumber}, GraphicImage: {_DHLShipmentResponse.LabelImage.GraphicImage}";
                        var saveJsonError = CarrierService.SaveErrorLogs(ex.Message, errorMessage);

                        EmailService email = new EmailService();
                        email.SendErrorLogNotificationV(email.ErrorLogNotificationTemplate(RequestId.ToString(), "Error al guardar guia", errorMessage + $" carrierId:DHL, TRACKING_NUMBER:{_DHLShipmentResponse.PackagesResult.PackageResult.TrackingNumber}"));

                        System.Diagnostics.Debug.WriteLine($"CarrierSaveNewShipmentTracking Error: {ex}");

                        return false;
                    }
                }
            }
        }


    }


}