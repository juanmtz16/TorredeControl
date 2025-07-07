using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using TorreControl.Models;
using TorreControl.Models.Carrier;

namespace TorreControl.Services.Carriers
{
    public class MoovaMex
    {

        public VMAlert CarrierShipment(int SupplyOrderId, string ExternalOrderId, int RequestId, int CarrierId)
        {
            VMAlert _AlertViewModel = new VMAlert();
            try
            {
                string msg = string.Empty;

                var db = DBHelper.GetDatabase();
                var parameters = db.GetConfigParameter().ToDictionary(t => t.Name, t => t.Value);

                var _carrierGetOrderShipment = CarrierService.GeneralCarrierGetOrderShipment(ExternalOrderId, SupplyOrderId, ref msg, Int32.Parse(parameters["limitItems_Default"]), CarrierId);
                //var _coverage = _carrierGetOrderShipment != null ? Coverage(CarrierId, _carrierGetOrderShipment) : null;

                if (_carrierGetOrderShipment != null) // && _coverage.status != "error")
                {
                    DataSet ds = Dbsp.getDataCarrierRequest(CarrierId.ToString());
                    string URLBase = ds.Tables[0].Rows[0]["Api_url"].ToString();
                    string endpoint = ds.Tables[0].Rows[0]["Endpoint_CreateGuide"].ToString();
                    string key = ds.Tables[0].Rows[0]["Password"].ToString();
                    string appId = ds.Tables[0].Rows[0]["Usuario"].ToString();

                    _carrierGetOrderShipment.trip.order_number = ExternalOrderId;

                    decimal total_weigth = 0;

                    foreach (var package in _carrierGetOrderShipment.trip.packages)
                    {
                        total_weigth += Convert.ToDecimal(package.package_weigth);
                    }

                    if (total_weigth <= Int32.Parse(parameters["limitWeight_Moova"]))
                    {
                        //validacion tipo de envio
                        TimeSpan currentTime = DateTime.Now.TimeOfDay;
                        DateTime currentDate = DateTime.Now.Date;
                        TimeSpan horario = Convert.ToDateTime(parameters["horario_smd_Moova"]).TimeOfDay;
                        string delivery_type = string.Empty;

                        if (currentTime <= horario)
                        {
                            //En caso de generar una guia antes de las 03:00 pm, es apto para mismo dia
                            delivery_type = (parameters["tarifa_smd_Moova"]).ToString();
                        }
                        else
                        {
                            delivery_type = (parameters["tarifa_Moova"]).ToString();
                        }

                        _carrierGetOrderShipment.trip.deliveryType = delivery_type;
                        //Llena json base FillJsonBase_CreateMultipleGuides
                        var jsonRequest = CarrierService.FillJsonBase_CreateMultipleGuides(CarrierId, _carrierGetOrderShipment);

                        MoovaShipmentResponse moovaShipmentResponse = new MoovaShipmentResponse();
                        CarrierShipmentResponse carrierShipmentResponse = new CarrierShipmentResponse();
                        CarrierShipmentResponse carrierGetDocGuideResponse = new CarrierShipmentResponse();

                        using (var client = new HttpClient())
                        {
                            //var guia_generada = db.ShipmentTrackings.Where(s => s.RequestId == RequestId).FirstOrDefault();
                            //if (guia_generada == null)
                            //{
                                client.BaseAddress = new Uri(URLBase);

                                client.DefaultRequestHeaders.Clear();

                                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(key);

                                var contenidoRequest = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                                HttpResponseMessage Res = client.PostAsync(URLBase + endpoint + "?appId=" + appId, contenidoRequest).GetAwaiter().GetResult();

                                string d = Res.Content.ReadAsStringAsync().Result;

                                if (Res.IsSuccessStatusCode)
                                {
                                    var response = Res.Content.ReadAsStringAsync().Result;
                                    var guides_count = 0;
                                    var trackingIds = string.Empty;
                                    moovaShipmentResponse = JsonConvert.DeserializeObject<MoovaShipmentResponse>(response);

                                    if (moovaShipmentResponse.addressErrors == null)
                                    {
                                        carrierShipmentResponse.tracking_number = moovaShipmentResponse.id;
                                        carrierShipmentResponse.price = moovaShipmentResponse.price;
                                        carrierShipmentResponse.package_size = moovaShipmentResponse.size;
                                        carrierShipmentResponse.internalKey = moovaShipmentResponse.id;
                                        carrierShipmentResponse.trackingId = moovaShipmentResponse.id;

                                        //datos de guia
                                        carrierGetDocGuideResponse = GenerateGuide(CarrierId, carrierShipmentResponse);

                                        if (String.IsNullOrEmpty(carrierShipmentResponse.pdf) == false)
                                        {
                                            bool saveShip = CarrierService.CarrierSaveNewShipmentTracking(carrierGetDocGuideResponse, RequestId, CarrierId);
                                            trackingIds = trackingIds + carrierGetDocGuideResponse.trackingId.ToString() + ", ";
                                            //guides_count++;
                                        }
                                        else if (carrierGetDocGuideResponse.responseCode == 0)
                                        {
                                            _AlertViewModel.Message = d;
                                            _AlertViewModel.Type = "error";
                                            var saveJsonError = CarrierService.SaveErrorLogs(d, "ERROR 510 :Ocurrio error al generar guia: " + "no.Orden " + ExternalOrderId);
                                        }
                                        else
                                        {
                                            var saveJsonError = CarrierService.SaveErrorLogs(d, "ERROR 510 :Ocurrio error al generar guia: " + "no.Orden " + ExternalOrderId);
                                            _AlertViewModel.Message = $"{carrierGetDocGuideResponse.responseCode} - {carrierGetDocGuideResponse.message}";
                                            _AlertViewModel.Type = "error";
                                        }

                                        _AlertViewModel.Message = $"Guía generada exitosamente '{trackingIds.TrimEnd(',', ' ')}', ahora puedes realizar su impresion.";
                                        _AlertViewModel.Type = "success";
                                        _AlertViewModel.success = true;

                                        List<string> tracking_list = trackingIds.TrimEnd(',', ' ').Replace(" ", "").Split(',').ToList();
                                        int count = 0;

                                        foreach (var package in _carrierGetOrderShipment.trip.packages)
                                        {
                                            //agregar costo de envio
                                            bool saveShip = CarrierService.SaveNewRate(carrierShipmentResponse, RequestId, CarrierId);

                                            //agregar detalle de guia
                                            bool saveShipDetail = CarrierService.SaveShipmentDetail(package, CarrierId, tracking_list[count]);
                                            count++;
                                        }
                                    }
                                    else
                                    {
                                        _AlertViewModel.Message = "Dirección no reconocida por Moova";
                                        _AlertViewModel.Type = "error";
                                        var saveJsonError = CarrierService.SaveErrorLogs(d, "ERROR 510 : Dirección no reconocida por Moova" + "no.Orden " + ExternalOrderId);
                                    }
                                }
                                else
                                {
                                    _AlertViewModel.Message = "No fue posible generar la guia de Moova.";
                                    _AlertViewModel.Type = "error";
                                    //guardar error 
                                    var saveJsonError = CarrierService.SaveErrorLogs(d, "ERROR 510 :Ocurrio error al generar guia: " + "no.Orden " + ExternalOrderId);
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
                            //    //var result = email.SendErrorLogNotification(email.ErrorLogNotificationTemplate(ExternalOrderId, CarrierId, _AlertViewModel.Message, _AlertViewModel.InnerMessage));
                            //    return _AlertViewModel;
                            //}
                        }
                    }
                    else
                    {
                        _AlertViewModel.Message = $"Limite de peso excedido";
                        _AlertViewModel.Type = "error";
                        var saveJsonError = CarrierService.SaveErrorLogs("Sin cobertura", "ERROR 510: Limite de peso excedido Moova:" + "no.Orden " + ExternalOrderId);

                        return _AlertViewModel;
                    }
                }
                else if (_carrierGetOrderShipment == null)
                {

                    _AlertViewModel.Message = $"La información de los productos a enviar del Pedido no se encuentra disponible";
                    _AlertViewModel.Type = "info";
                    var saveJsonError = CarrierService.SaveErrorLogs("Sin cobertura", "ERROR 510 :Sin cobertura Moova:" + "no.Orden " + ExternalOrderId);

                    return _AlertViewModel;
                }
                //else if (_carrierGetOrderShipment.trip.hasCoverage==false) {
                //    _AlertViewModel.Message = $" Sin cobertura Moova ";
                //    _AlertViewModel.Type = "error";
                //    var saveJsonError = CatalogBC.SaveErrorLogs("error", "ERROR 510 :Ocurrio error al generar guia: " + "no.Orden " + ExternalOrderId);
                //
                //    return _AlertViewModel;
                //}
                else
                {
                    _AlertViewModel.Message = $"No fue posible generar la guia de envio Moova";
                    _AlertViewModel.Type = "error";
                    var saveJsonError = CarrierService.SaveErrorLogs("error", "ERROR 510 :Ocurrio error al generar guia: " + "no.Orden " + ExternalOrderId);

                    return _AlertViewModel;
                }
            }
            catch (Exception ex)
            {
                _AlertViewModel.Message = $"No fue posible generar la guia de envio Moova";
                _AlertViewModel.Type = "error";
                _AlertViewModel.InnerMessage = ex.Message;
                var saveJsonError = CarrierService.SaveErrorLogs(ex.Message, "ERROR 510: Ocurrio error al generar guia:" + "no.Orden " + ExternalOrderId + " " + this.GetType().Name);

                return _AlertViewModel;
            }
        }

        //private MoovaCoverageResponse Coverage(int CarrierId, CarrierShipmentRequest CarrierShipmentRequest)
        //{
        //    MoovaCoverageResponse coverageResponse = new MoovaCoverageResponse();
        //    try
        //    {
        //        bool hasCoverage = false;
        //        using (var db = Business.DBHelper.GetDatabase())
        //        {
        //            DataSet ds = Dbsp.getDataCarrierRequest(CarrierId.ToString());

        //            //if (ds.Tables[0].Rows.Count != 0) { }
        //            string jsonBase = ds.Tables[0].Rows[0]["BaseJson_Coverage"].ToString();
        //            string URLBase = ds.Tables[0].Rows[0]["Api_url"].ToString();
        //            string endpoint = ds.Tables[0].Rows[0]["Endpoint_Coverage"].ToString();
        //            string key = ds.Tables[0].Rows[0]["Password"].ToString();
        //            string appId = ds.Tables[0].Rows[0]["Usuario"].ToString();
        //            CarrierShipmentRequest.appId = appId;

        //            //Llena json base 
        //            var param = CarrierBC.FillJsonBase_Coverage(CarrierId, CarrierShipmentRequest);


        //            using (var client = new HttpClient())
        //            {
        //                client.BaseAddress = new Uri(URLBase);

        //                client.DefaultRequestHeaders.Clear();

        //                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(key);

        //                var contenidoRequest = new StringContent("", Encoding.UTF8, "application/json");

        //                string endpoint_complete = URLBase + endpoint + param;

        //                HttpResponseMessage Res = client.PostAsync(URLBase + endpoint + param, contenidoRequest).GetAwaiter().GetResult();


        //                string d = Res.Content.ReadAsStringAsync().Result;
        //                if (Res.IsSuccessStatusCode)
        //                {
        //                    var response = Res.Content.ReadAsStringAsync().Result;
        //                    coverageResponse = JsonConvert.DeserializeObject<MoovaCoverageResponse>(response);
        //                    //hasCoverage = coverageResponse.data.hasCoverage;

        //                }
        //                else {
        //                    var saveJsonError = CatalogBC.SaveErrorLogs(d, "ERROR 510 : Ocurrio error al consultar cobertura:" + "Origen: " + CarrierShipmentRequest.trip.shipper_postalcode + " Destino: " + CarrierShipmentRequest.trip.recipient_postalcode);
        //                    coverageResponse.status = "error";
        //                }
        //            }

        //            return coverageResponse;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        var saveJsonError = CatalogBC.SaveErrorLogs(ex.Message, "Ocurrio error al consultar cobertura:" + this.GetType().Name);
        //        return coverageResponse;
        //    }
        //}

        private CarrierShipmentResponse GenerateGuide(int CarrierId, CarrierShipmentResponse carrierShipmentResponse)
        {
            try
            {
                using (var db = new iPickEntities())
                {
                    DataSet ds = Dbsp.getDataCarrierRequest(CarrierId.ToString());

                    string URLBase = ds.Tables[0].Rows[0]["Api_url"].ToString();
                    string endpoint = ds.Tables[0].Rows[0]["Endpoint_DocGuide"].ToString();
                    string key = ds.Tables[0].Rows[0]["Password"].ToString();
                    string appId = ds.Tables[0].Rows[0]["Usuario"].ToString();
                    carrierShipmentResponse.appId = appId;

                    var param = CarrierService.FillJsonBase_DocGuide(CarrierId, carrierShipmentResponse);

                    MoovaDocumentGuideResponse DocResponse = new MoovaDocumentGuideResponse();

                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(URLBase);

                        client.DefaultRequestHeaders.Clear();

                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(key);

                        var contenidoRequest = new StringContent("", Encoding.UTF8, "application/json");

                        HttpResponseMessage Res = client.GetAsync(URLBase + endpoint + param).GetAwaiter().GetResult();

                        string d = Res.Content.ReadAsStringAsync().Result;

                        if (Res.IsSuccessStatusCode)
                        {
                            var response = Res.Content.ReadAsStringAsync().Result;
                            DocResponse = JsonConvert.DeserializeObject<MoovaDocumentGuideResponse>(response);

                            //Complementar respuesta CarrierShipment
                            carrierShipmentResponse.url_pdf = DocResponse.label;
                            string base64String;

                            try
                            {
                                //Convertir url a pdf
                                if (String.IsNullOrEmpty(DocResponse.label) == false)
                                {

                                    using (WebClient webclient = new WebClient())
                                    {
                                        var bytes = webclient.DownloadData(DocResponse.label);
                                        base64String = Convert.ToBase64String(bytes);
                                    }
                                    carrierShipmentResponse.pdf = base64String;
                                }
                            }
                            catch (Exception)
                            {
                                carrierShipmentResponse.pdf = string.Empty;
                            }
                        }
                        else
                        {
                            var saveJsonError = CarrierService.SaveErrorLogs(d + "; ", "ERROR 530 :Ocurrio error al generar documento de guia:" + carrierShipmentResponse.trackingId.ToString());
                        }
                    }

                    if (String.IsNullOrEmpty(carrierShipmentResponse.pdf))
                    {
                        var saveJsonError = CarrierService.SaveErrorLogs("No encuentra documento" + DocResponse.message + DocResponse.exception, "INFO 530 :Ocurrio error al generar documento de guia:" + carrierShipmentResponse.trackingId.ToString());
                    }

                    return carrierShipmentResponse;
                }
            }
            catch (Exception ex)
            {
                var saveJsonError = CarrierService.SaveErrorLogs(ex.Message, "ERROR 530 :Ocurrio error al generar documento de guia:" + this.GetType().Name);

                return carrierShipmentResponse;
            }
        }

    }
}