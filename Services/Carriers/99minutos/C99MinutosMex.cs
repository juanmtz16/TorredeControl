using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Web.Configuration;
using TorreControl.Models.Carrier;
using TorreControl.Models;

namespace TorreControl.Services.Carriers
{
    public class C99MinutosMex
    {
        public CarrierTokenResponse GenerateToken(int CarrierId)
        {
            CommonMethod obj = new CommonMethod();
            using (var db = DBHelper.GetDatabase())
            {
                DataSet ds = Dbsp.getDataCarrierRequest(CarrierId.ToString());

                string jsonToken = ds.Tables[0].Rows[0]["BaseJson_RequestToken"].ToString();
                string URLBase = ds.Tables[0].Rows[0]["Api_url"].ToString();
                string endpoint = ds.Tables[0].Rows[0]["Endpoint_RequestToken"].ToString();

                var jsonvalues_di = new Dictionary<string, string>(){
                        {"{{Usuario}}", ds.Tables[0].Rows[0]["Usuario"].ToString()},
                        {"{{Password}}", ds.Tables[0].Rows[0]["Password"].ToString()}
                    };

                jsonToken = obj.replaceMultipleString(jsonToken, jsonvalues_di);
                //string jsonSpidyToken = JsonConvert.SerializeObject(Token);
                C99MinutosTokenResponse c99MinutosTokenResponse = new C99MinutosTokenResponse();
                CarrierTokenResponse carrierTokenResponse = new CarrierTokenResponse();

                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(URLBase);

                    client.DefaultRequestHeaders.Clear();

                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    var contenidoRequest = new StringContent(jsonToken, Encoding.UTF8, "application/json");

                    HttpResponseMessage Res = client.PostAsync(URLBase + endpoint, contenidoRequest).GetAwaiter().GetResult();

                    if (Res.IsSuccessStatusCode)
                    {
                        var response = Res.Content.ReadAsStringAsync().Result;
                        c99MinutosTokenResponse = JsonConvert.DeserializeObject<C99MinutosTokenResponse>(response);
                        //Pasar respuesta a objeto de respuesta general: 
                        carrierTokenResponse.token = c99MinutosTokenResponse.access_token;
                        carrierTokenResponse.token_type = c99MinutosTokenResponse.token_type;
                        carrierTokenResponse.expires_in = c99MinutosTokenResponse.expires_in;
                        carrierTokenResponse.responseCode = c99MinutosTokenResponse.responseCode;
                        carrierTokenResponse.message = c99MinutosTokenResponse.message;
                    }
                    else
                    {
                        //var saveJsonError = CatalogBC.SaveErrorLogs(Res.Content.ToString(), "ERROR 510: Ocurrio error al generar guia:" + this.GetType().Name);
                    }
                }

                return carrierTokenResponse;
            }
        }

        public VMAlert CarrierShipment(int SupplyOrderId, string ExternalOrderId, int RequestId, int CarrierId)
        {
            VMAlert _AlertViewModel = new VMAlert();
            try
            {
                string msg = string.Empty;

                var token = GenerateToken(CarrierId);
                var db = DBHelper.GetDatabase();
                var parameters = db.GetConfigParameter().ToDictionary(t => t.Name, t => t.Value);

                var _carrierGetOrderShipment = CarrierService.GeneralCarrierGetOrderShipment(ExternalOrderId, SupplyOrderId, ref msg, Int32.Parse(parameters["limitItems_99min"]), CarrierId);
                var _coverage = _carrierGetOrderShipment != null ? Coverage(CarrierId, _carrierGetOrderShipment) : null;

                if (_carrierGetOrderShipment != null && _coverage.data.hasCoverage != false)
                {
                    DataSet ds = Dbsp.getDataCarrierRequest(CarrierId.ToString());
                    string URLBase = ds.Tables[0].Rows[0]["Api_url"].ToString();
                    string endpoint = ds.Tables[0].Rows[0]["Endpoint_CreateGuide"].ToString();
                    decimal total_weigth = 0;

                    foreach (var package in _carrierGetOrderShipment.trip.packages)
                    {
                        total_weigth += Convert.ToDecimal(package.package_weigth);
                    }

                    if (total_weigth <= Int32.Parse(parameters["limitWeight_99min"]))
                    {
                        _carrierGetOrderShipment.trip.deliveryType = _coverage.data.deliveryTypes.Contains(WebConfigurationManager.AppSettings["deliveryType_99Minutos"].ToString()) == true ? WebConfigurationManager.AppSettings["deliveryType_99Minutos"].ToString() : "NXD";
                        //Llena json base 
                        var jsonRequest = CarrierService.FillJsonBase_CreateMultipleGuides(CarrierId, _carrierGetOrderShipment);

                        C99MinutosShipmentResponse c99MinutosShipmentResponse = new C99MinutosShipmentResponse();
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
                                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.token);

                                var contenidoRequest = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                                HttpResponseMessage Res = client.PostAsync(URLBase + endpoint, contenidoRequest).GetAwaiter().GetResult();

                                string d = Res.Content.ReadAsStringAsync().Result;

                                if (Res.IsSuccessStatusCode)
                                {
                                    var response = Res.Content.ReadAsStringAsync().Result;
                                    var guides_count = 0;
                                    var trackingIds = string.Empty;
                                    c99MinutosShipmentResponse = JsonConvert.DeserializeObject<C99MinutosShipmentResponse>(response);

                                    //Pasar resultado a respuesta general
                                    foreach (var item in c99MinutosShipmentResponse.data.shipments)
                                    {
                                        carrierShipmentResponse.traceId = c99MinutosShipmentResponse.traceId;
                                        carrierShipmentResponse.order_id = c99MinutosShipmentResponse.data.id;
                                        carrierShipmentResponse.shipment_id = c99MinutosShipmentResponse.data.shipments[guides_count].id;
                                        carrierShipmentResponse.internalKey = c99MinutosShipmentResponse.data.shipments[guides_count].internalKey;
                                        carrierShipmentResponse.trackingId = c99MinutosShipmentResponse.data.shipments[guides_count].trackingId;
                                        carrierShipmentResponse.deliveryType = c99MinutosShipmentResponse.data.shipments[guides_count].deliveryType;

                                        //datos de guia
                                        carrierGetDocGuideResponse = GenerateGuide(CarrierId, carrierShipmentResponse);

                                        if (carrierShipmentResponse.pdf != "not found")
                                        {
                                            bool saveShip = CarrierService.CarrierSaveNewShipmentTracking(carrierGetDocGuideResponse, RequestId, CarrierId);
                                            trackingIds = trackingIds + carrierGetDocGuideResponse.trackingId.ToString() + ", ";
                                            guides_count++;

                                        }
                                        else if (carrierGetDocGuideResponse.responseCode == 0)
                                        {
                                            _AlertViewModel.Message = d;
                                            _AlertViewModel.Type = "error";
                                            var saveJsonError = CarrierService.SaveErrorLogs(d, "ERROR 510 :Ocurrio error al generar guia: " + "no.Orden " + ExternalOrderId);
                                        }
                                        else
                                        {
                                            _AlertViewModel.Message = $"{carrierGetDocGuideResponse.responseCode} - {carrierGetDocGuideResponse.message}";
                                            _AlertViewModel.Type = "error";
                                           var saveJsonError = CarrierService.SaveErrorLogs(d, "ERROR 510 :Ocurrio error al generar guia: " + "no.Orden " + ExternalOrderId);
                                        }
                                    }

                                    if (guides_count == c99MinutosShipmentResponse.data.shipments.Count())
                                    {
                                        _AlertViewModel.Message = $"Guía generada exitosamente '{trackingIds.TrimEnd(',', ' ')}', ahora puedes realizar su impresion.";
                                        _AlertViewModel.Type = "success";
                                        _AlertViewModel.success = true;


                                        //lista de no. de guias generadas
                                        List<string> tracking_list = trackingIds.TrimEnd(',', ' ').Replace(" ", "").Split(',').ToList();
                                        int count = 0;


                                        foreach (var package in _carrierGetOrderShipment.trip.packages)
                                        {
                                            string size = package.package_standar99_size;

                                            //agregar costo de envio
                                            var _pricing = Pricing(size, CarrierId, carrierShipmentResponse);
                                            bool saveShip = CarrierService.SaveNewRate(carrierShipmentResponse, RequestId, CarrierId);

                                            //agregar detalle de guia
                                            bool saveShipDetail = CarrierService.SaveShipmentDetail(package, CarrierId, tracking_list[count]);
                                            count++;
                                        }
                                    }
                                    else
                                    {
                                        var saveJsonError = CarrierService.SaveErrorLogs(d, "ERROR 510: Ocurrio error al generar guia" + "no.Orden " + ExternalOrderId);
                                        _AlertViewModel.Message = "No fue posible generar la guia de 99 minutos.";
                                        _AlertViewModel.Type = "error";
                                    }

                                }
                                else
                                {
                                    _AlertViewModel.Message = "No fue posible generar la guia de 99 minutos";
                                    _AlertViewModel.Type = "error";
                                    _AlertViewModel.InnerMessage = d;
                                    var saveJsonError = CarrierService.SaveErrorLogs(d, "ERROR 510: Ocurrio error al generar guia:" + "no.Orden " + ExternalOrderId + ' ' + this.GetType().Name);
                                }

                                return _AlertViewModel;
                            //}
                            //else
                            //{
                            //    _AlertViewModel.Message = $"Guía generada exitosamente " + guia_generada.ShipmentIdentificationNumber + ", ahora puedes realizar su impresion.";
                            //    _AlertViewModel.Type = "success";
                            //    var saveJsonError = CarrierService.SaveErrorLogs("Intento de duplicación de guia, orden;" + jsonRequest, "INFO : Intento de generacion de guia doble, Orden: " + ExternalOrderId + ";" + this.GetType().Name);
                            //    return _AlertViewModel;
                            //}
                        }
                    }
                    else
                    {
                        _AlertViewModel.Message = $"Sin cobertura 99 minutos, excede limite de peso";
                        _AlertViewModel.Type = "error";
                        var saveJsonError = CarrierService.SaveErrorLogs("Sin cobertura", "ERROR 510 :No cubre limite de peso 99 minutos:" + "no.Orden " + ExternalOrderId);

                        return _AlertViewModel;
                    }
                }
                else if (_carrierGetOrderShipment == null)
                {

                    _AlertViewModel.Message = $"La información de los productos a enviar del Pedido no se encuentra disponible";
                    _AlertViewModel.Type = "info";
                    var saveJsonError = CarrierService.SaveErrorLogs("Sin cobertura", "ERROR 510 :Sin cobertura 99 minutos:" + "no.Orden " + ExternalOrderId);

                    return _AlertViewModel;
                }
                else if (_carrierGetOrderShipment.trip.hasCoverage == false)
                {
                    _AlertViewModel.Message = $" Sin cobertura 99 minutos ";
                    _AlertViewModel.Type = "error";
                    var saveJsonError = CarrierService.SaveErrorLogs("error", "ERROR 510 :Ocurrio error al generar guia: " + "no.Orden " + ExternalOrderId);

                    return _AlertViewModel;
                }
                else
                {
                    _AlertViewModel.Message = $"No fue posible generar la guia de envio 99 minutos";
                    _AlertViewModel.Type = "error";
                    var saveJsonError = CarrierService.SaveErrorLogs("error", "ERROR 510 :Ocurrio error al generar guia: " + "no.Orden " + ExternalOrderId);

                    return _AlertViewModel;
                }
            }
            catch (Exception ex)
            {
                _AlertViewModel.Message = $"No fue posible generar la guia de envio 99 minutos";
                _AlertViewModel.Type = "error";
                _AlertViewModel.InnerMessage = ex.Message;
                var saveJsonError = CarrierService.SaveErrorLogs(ex.Message, "ERROR 510: Ocurrio error al generar guia:" + "no.Orden " + ExternalOrderId + " " + this.GetType().Name);

                return _AlertViewModel;
            }
        }

        private C99MinutosCoverageResponse Coverage(int CarrierId, CarrierShipmentRequest CarrierShipmentRequest)
        {
            C99MinutosCoverageResponse coverageResponse = new C99MinutosCoverageResponse();
            try
            {
                var token = GenerateToken(CarrierId);
                bool hasCoverage = false;
                using (var db = DBHelper.GetDatabase())
                {
                    DataSet ds = Dbsp.getDataCarrierRequest(CarrierId.ToString());

                    //if (ds.Tables[0].Rows.Count != 0) { }
                    string jsonBase = ds.Tables[0].Rows[0]["BaseJson_Coverage"].ToString();
                    string URLBase = ds.Tables[0].Rows[0]["Api_url"].ToString();
                    string endpoint = ds.Tables[0].Rows[0]["Endpoint_Coverage"].ToString();

                    //Llena json base 
                    var jsonRequest = CarrierService.FillJsonBase_Coverage(CarrierId, CarrierShipmentRequest);



                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(URLBase);

                        client.DefaultRequestHeaders.Clear();

                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.token);

                        var contenidoRequest = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                        HttpResponseMessage Res = client.PostAsync(URLBase + endpoint, contenidoRequest).GetAwaiter().GetResult();

                        string d = Res.Content.ReadAsStringAsync().Result;
                        if (Res.IsSuccessStatusCode)
                        {
                            var response = Res.Content.ReadAsStringAsync().Result;
                            coverageResponse = JsonConvert.DeserializeObject<C99MinutosCoverageResponse>(response);
                            //hasCoverage = coverageResponse.data.hasCoverage;

                        }
                        else
                        {
                            var saveJsonError = CarrierService.SaveErrorLogs(d, "ERROR 510 : Ocurrio error al consultar cobertura:" + "Origen: " + CarrierShipmentRequest.trip.shipper_postalcode + " Destino: " + CarrierShipmentRequest.trip.recipient_postalcode);
                            coverageResponse.data.deliveryTypes = null;
                            coverageResponse.data.hasCoverage = false;
                        }
                    }

                    return coverageResponse;
                }
            }
            catch (Exception ex)
            {
                var saveJsonError = CarrierService.SaveErrorLogs(ex.Message, "Ocurrio error al consultar cobertura:" + this.GetType().Name);
                return coverageResponse;
            }
        }

        private CarrierShipmentResponse GenerateGuide(int CarrierId, CarrierShipmentResponse carrierShipmentResponse)
        {
            try
            {
                var token = GenerateToken(CarrierId);
                using (var db = DBHelper.GetDatabase())
                {
                    DataSet ds = Dbsp.getDataCarrierRequest(CarrierId.ToString());

                    string URLBase = ds.Tables[0].Rows[0]["Api_url"].ToString();
                    string endpoint = ds.Tables[0].Rows[0]["Endpoint_DocGuide"].ToString();

                    //Llena json base 
                    var jsonRequest = CarrierService.FillJsonBase_DocGuide(CarrierId, carrierShipmentResponse);

                    C99MinutosDocumentGuideResponse DocResponse = new C99MinutosDocumentGuideResponse();
                    //CarrierShipmentResponse carrierShipmentDocResponse = new CarrierShipmentResponse();

                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(URLBase);

                        client.DefaultRequestHeaders.Clear();

                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.token);

                        var contenidoRequest = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                        HttpResponseMessage Res = client.PostAsync(URLBase + endpoint, contenidoRequest).GetAwaiter().GetResult();

                        string d = Res.Content.ReadAsStringAsync().Result;
                        if (Res.IsSuccessStatusCode)
                        {
                            var response = Res.Content.ReadAsStringAsync().Result;
                            DocResponse = JsonConvert.DeserializeObject<C99MinutosDocumentGuideResponse>(response);

                            //Complementar respuesta CarrierShipment
                            carrierShipmentResponse.pdf = DocResponse.data[0].pdf;
                        }
                        else
                        {
                            var saveJsonError = CarrierService.SaveErrorLogs(d, "ERROR 530 :Ocurrio error al generar documento de guia:" + carrierShipmentResponse.trackingId.ToString());
                        }
                    }

                    if (String.IsNullOrEmpty(carrierShipmentResponse.pdf))
                    {
                        var saveJsonError = CarrierService.SaveErrorLogs("No encuentra documento" + DocResponse.data.Count, "INFO 530 :Ocurrio error al generar documento de guia:" + carrierShipmentResponse.trackingId.ToString());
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

        private CarrierShipmentResponse Pricing(string size, int carrierId, CarrierShipmentResponse carrierShipmentResponse)
        {
            try
            {
                var token = GenerateToken(carrierId);
                using (var db = DBHelper.GetDatabase())
                {
                    DataSet ds = Dbsp.getDataCarrierRequest(carrierId.ToString());

                    string URLBase = ds.Tables[0].Rows[0]["Api_url"].ToString();
                    string endpoint = ds.Tables[0].Rows[0]["Endpoint_Pricing"].ToString();

                    //Llena json base 
                    var jsonRequest = CarrierService.FillJsonBase_Pricing(size, carrierShipmentResponse.deliveryType, carrierId);

                    C99MinutosPricingResponse pricingResponse = new C99MinutosPricingResponse();

                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(URLBase);

                        client.DefaultRequestHeaders.Clear();

                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.token);

                        var contenidoRequest = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                        HttpResponseMessage Res = client.PostAsync(URLBase + endpoint, contenidoRequest).GetAwaiter().GetResult();

                        string d = Res.Content.ReadAsStringAsync().Result;
                        if (Res.IsSuccessStatusCode)
                        {
                            var response = Res.Content.ReadAsStringAsync().Result;
                            pricingResponse = JsonConvert.DeserializeObject<C99MinutosPricingResponse>(response);


                            carrierShipmentResponse.price = pricingResponse.data.price;

                        }
                        else
                        {
                            var saveJsonError = CarrierService.SaveErrorLogs(d, "ERROR 540 :Ocurrio error al obtener rate de envio:" + this.GetType().Name);
                        }

                    }

                    return carrierShipmentResponse;
                }
            }
            catch (Exception ex)
            {
                var saveJsonError = CarrierService.SaveErrorLogs(ex.Message, "ERROR 540: Ocurrio error al obtener costo de envio:" + this.GetType().Name);

                return carrierShipmentResponse;
            }

        }
    }
}