using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using TorreControl.Models;
using TorreControl.Models.Carrier;

namespace TorreControl.Services.Carriers
{
    public class TeikerMex
    {
        public VMAlert CarrierShipment(int SupplyOrderId, string ExternalOrderId, int RequestId, int CarrierId)
        {
            VMAlert _AlertViewModel = new VMAlert();
            try
            {
                string msg = string.Empty;
                var db = DBHelper.GetDatabase();
                var parameters = db.GetConfigParameter().ToDictionary(t => t.Name, t => t.Value);

                var _carrierGetOrderShipment = CarrierService.GeneralCarrierGetOrderShipment(ExternalOrderId, SupplyOrderId, ref msg, Int32.Parse(parameters["limitWeight_Teiker"]), CarrierId);
               

                if (_carrierGetOrderShipment != null)
                {
                    if (_carrierGetOrderShipment.trip.packages.Count() <= 10)
                    {
                        DataSet ds = Dbsp.getDataCarrierRequest(CarrierId.ToString());
                        string URLBase = ds.Tables[0].Rows[0]["Api_url"].ToString();
                        string endpoint = ds.Tables[0].Rows[0]["Endpoint_CreateGuide"].ToString();
                        string user = ds.Tables[0].Rows[0]["Usuario"].ToString();
                        string password = ds.Tables[0].Rows[0]["Password"].ToString();
                        int TipoTarifa = Int32.Parse(parameters["tarifa_Teiker"]);

                        TimeSpan currentTime = DateTime.Now.TimeOfDay;
                        DateTime currentDate = DateTime.Now.Date;
                        TimeSpan horario = Convert.ToDateTime(parameters["horario_smd_Teiker"]).TimeOfDay;


                        var culture = new System.Globalization.CultureInfo("es-ES");
                        string dia_actual = culture.DateTimeFormat.GetDayName(DateTime.Today.DayOfWeek);
                        //string dia_sabado = culture.DateTimeFormat.GetDayName(DayOfWeek.Saturday);
                        List<string> dias_indisponibles = parameters["dias_nodisponibles_Teiker"].Split(',').ToList();

                        // Identificar tarifa
                        if (dias_indisponibles.Contains(dia_actual) == false)
                        {
                            if (currentTime <= horario)
                            {
                                //En caso de generar una guia antes de las 12:30 pm, es apto para mismo dia
                                TipoTarifa = Int32.Parse(parameters["tarifa_smd_Teiker"]);
                            }
                            else
                            {
                                TipoTarifa = Int32.Parse(parameters["tarifa_Teiker"]);
                            }
                        }
                        else
                        {
                            TipoTarifa = Int32.Parse(parameters["tarifa_Teiker"]);
                        }

                        _carrierGetOrderShipment.trip.tipoTarifa = TipoTarifa.ToString();
                        _carrierGetOrderShipment.user = user;
                        _carrierGetOrderShipment.password = password;

                        if (TipoTarifa != 0)
                        {
                            // Llena json base 
                            var jsonRequest = CarrierService.FillJsonBase_CreateSingleGuide(CarrierId, _carrierGetOrderShipment);

                            TeikerShipmentResponse teikerShipmentResponse = new TeikerShipmentResponse();
                            CarrierShipmentResponse carrierShipmentResponse = new CarrierShipmentResponse();

                            using (var client = new HttpClient())
                            {
                                //ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
                                //client.BaseAddress = new Uri(URLBase);
                                //var guia_generada = db.ShipmentTrackings.Where(s => s.RequestId == RequestId).FirstOrDefault();
                                //if (guia_generada == null)
                                //{

                                    client.DefaultRequestHeaders.Clear();

                                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                                    var contenidoRequest = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                                    HttpResponseMessage Res = client.PostAsync(URLBase + endpoint, contenidoRequest).GetAwaiter().GetResult();

                                    string d = Res.Content.ReadAsStringAsync().Result;

                                    if (Res.IsSuccessStatusCode)
                                    {
                                        var response = Res.Content.ReadAsStringAsync().Result;
                                        var guides_count = 0;
                                        var trackingIds = string.Empty;
                                        try
                                        {
                                            teikerShipmentResponse = JsonConvert.DeserializeObject<TeikerShipmentResponse>(response);
                                        }
                                        catch (Exception ex)
                                        {
                                            teikerShipmentResponse.Status = "false";
                                            teikerShipmentResponse.Mensaje = "Error al deserializar objeto:" + ex;
                                            //throw;
                                        }


                                        // 2do intento Dia Siguiente
                                        if (teikerShipmentResponse.Status != "Ok" && _carrierGetOrderShipment.trip.tipoTarifa == parameters["tarifa_smd_Teiker"])
                                        {
                                            _carrierGetOrderShipment.trip.tipoTarifa = parameters["tarifa_Teiker"];
                                            jsonRequest = string.Empty;
                                            jsonRequest = CarrierService.FillJsonBase_CreateSingleGuide(CarrierId, _carrierGetOrderShipment);
                                            contenidoRequest = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                                            Res = client.PostAsync(URLBase + endpoint, contenidoRequest).GetAwaiter().GetResult();
                                            d = Res.Content.ReadAsStringAsync().Result;
                                        }


                                        //Pasar resultado a respuesta general
                                        carrierShipmentResponse.pdf = teikerShipmentResponse.PDF;
                                        carrierShipmentResponse.trackingId = teikerShipmentResponse.IdEnvio;
                                        carrierShipmentResponse.internalKey = teikerShipmentResponse.IdEnvio;


                                        if (String.IsNullOrEmpty(carrierShipmentResponse.pdf) == false)
                                        {
                                            bool saveShip = CarrierService.CarrierSaveNewShipmentTracking(carrierShipmentResponse, RequestId, CarrierId);
                                            trackingIds = trackingIds + carrierShipmentResponse.trackingId.ToString() + ", ";
                                            guides_count++;

                                            _AlertViewModel.Message = $"Guía generada exitosamente '{trackingIds.TrimEnd(',', ' ')}', ahora puedes realizar su impresion.";
                                            _AlertViewModel.Type = "success";
                                            _AlertViewModel.success = true;

                                            List<string> tracking_list = trackingIds.TrimEnd(',', ' ').Replace(" ", "").Split(',').ToList();
                                            int count = 0;

                                            //agregar costo de envio
                                            foreach (var package in _carrierGetOrderShipment.trip.packages)
                                            {
                                                //var _pricing = Coverage(CarrierId, _carrierGetOrderShipment);
                                                if (_carrierGetOrderShipment.trip.tipoTarifa == parameters["tarifa_smd_Teiker"])
                                                {
                                                    carrierShipmentResponse.deliveryType = "Mismo Dia";
                                                }
                                                else
                                                {
                                                    carrierShipmentResponse.deliveryType = "NXD";
                                                }
                                                carrierShipmentResponse.price = "0.00";

                                                //carrierShipmentResponse.price = (_pricing.Precio == null) ? "0": _pricing.Precio;
                                                //carrierShipmentResponse.deliveryType = (_pricing.Cobertura == null) ? "Envio Dia Siguiente": "Envio Dia Siguiente";

                                                bool saveRate = CarrierService.SaveNewRate(carrierShipmentResponse, RequestId, CarrierId);

                                                //agregar detalle de guia
                                                bool saveShipDetail = CarrierService.SaveShipmentDetail(package, CarrierId, tracking_list[0]);
                                                count++;
                                            }
                                        }
                                        else
                                        {
                                            _AlertViewModel.Message = "No fue posible generar la guia de Teiker.";
                                            _AlertViewModel.Type = "error";
                                            var saveJsonError = CarrierService.SaveErrorLogs(d + " " + Res.Content.ToString(), "ERROR 510: Ocurrio error al generar guia:" + this.GetType().Name);
                                        }
                                    }
                                    else
                                    {
                                        _AlertViewModel.Message = "No fue posible generar la guia de Teiker";
                                        _AlertViewModel.Type = "error";
                                        _AlertViewModel.InnerMessage = d;
                                        var saveJsonError = CarrierService.SaveErrorLogs(d + " " + Res.Content.ToString(), "ERROR 510: Ocurrio error al generar guia:" + this.GetType().Name);
                                    }
                                    return _AlertViewModel;
                                //}
                                //else
                                //{
                                //    _AlertViewModel.Message = $"Guía generada exitosamente " + guia_generada.ShipmentIdentificationNumber + ", ahora puedes realizar su impresion.";
                                //    _AlertViewModel.Type = "success";
                                //    _AlertViewModel.InnerMessage = "INFO : Intento de generacion de guia doble, Orden: " + ExternalOrderId + ";" + "Intento de duplicación de guia " + jsonRequest + this.GetType().Name;

                                //    var saveJsonError = CarrierService.SaveErrorLogs("Intento de duplicación de guia" + jsonRequest, "INFO : Intento de generacion de guia doble, Orden: " + ExternalOrderId + ";" + this.GetType().Name);

                                //    //EmailService email = new EmailService();
                                //   // var result = email.SendEmail(email.erro(ExternalOrderId, CarrierId, _AlertViewModel.Message, _AlertViewModel.InnerMessage));
                                //    return _AlertViewModel;
                                //}
                            }
                        }
                        else
                        {
                            var saveJsonError = CarrierService.SaveErrorLogs("Sin cobertura", "ERROR 510 :Sin cobertura Teiker:" + "no.Orden " + ExternalOrderId);
                            _AlertViewModel.Message = $"Sin cobertura Teiker";
                            _AlertViewModel.Type = "error";
                            return _AlertViewModel;
                        }
                    }
                    else
                    {
                        var saveJsonError = CarrierService.SaveErrorLogs("Sin cobertura", "ERROR 510 :No cubre limite de peso Teiker:" + "no.Orden " + ExternalOrderId);
                        _AlertViewModel.Message = $"Sin cobertura Teiker";
                        _AlertViewModel.Type = "error";
                        return _AlertViewModel;
                    }
                }
                else if (_carrierGetOrderShipment == null)
                {
                    _AlertViewModel.Message = $"La información de los productos a enviar del Pedido no se encuentra disponible";
                    _AlertViewModel.Type = "info";
                    return _AlertViewModel;
                }
                else
                {
                    _AlertViewModel.Message = $"No fue posible generar la guia de envio Teiker";
                    _AlertViewModel.Type = "error";
                    return _AlertViewModel;
                }
            }
            catch (Exception ex)
            {
                _AlertViewModel.Message = $"No fue posible generar la guia de envio Teiker";
                _AlertViewModel.Type = "error";
                _AlertViewModel.InnerMessage = ex.Message;
                var saveJsonError = CarrierService.SaveErrorLogs(ex.Message, "ERROR 510: Ocurrio error al generar guia:" + this.GetType().Name);

                return _AlertViewModel;
            }
        }

        private static int calcTarifa(decimal? weight)
        {
            int size;

            if (weight <= 5.99m)
            {
                return size = 1;
            }
            else if (weight > 6 && weight <= 10.99m)
            {
                return size = 3;
            }
            else if (weight > 11 && weight <= 15.99m)
            {
                return size = 4;
            }
            else if (weight > 16 && weight <= 20.99m)
            {
                return size = 5;
            }
            else if (weight > 21 && weight <= 25.99m)
            {
                return size = 6;
            }
            else if (weight > 26 && weight <= 30.99m)
            {
                return size = 7;
            }
            else if (weight > 31 && weight <= 35.99m)
            {
                return size = 8;
            }
            else if (weight > 36 && weight <= 40.99m)
            {
                return size = 9;
            }
            else if (weight > 41 && weight <= 45.99m)
            {
                return size = 10;
            }
            else if (weight > 46 && weight <= 50)
            {
                return size = 11;
            }
            else
            {
                return size = 0;
            }
        }

        public CarrierTokenResponse GenerateToken(int CarrierId)
        {
            throw new NotImplementedException();
        }

    }
}