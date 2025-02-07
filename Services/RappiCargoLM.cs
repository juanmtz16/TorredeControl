using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Web;
using TorreControl.Models;
using System.Threading;

namespace TorreControl.Services
{
    public class RappiCargoLM
    {
        public bool OrderCancel(OrderShip orden)
        {
            string message;
            try
            {
                RappiCargoOrderCancelResponse orderResponse = new RappiCargoOrderCancelResponse();
                GetConfiguration conf = new GetConfiguration();

                var vehicle_type = conf.GetVehileType();
                var preparation_time = conf.GetPreparationTime();

                bool successful_save = false;

                using (var db = new iRouteEntities())
                {
                    int id_lastmiller = 1;
                    var info_carrier = db.LastMiller.Where(x => x.id == id_lastmiller).FirstOrDefault();
                    string URLBase = info_carrier.url_base;
                    string endpoint = info_carrier.endpoint_cancel;
                    string token = info_carrier.token;
                    string jsonRequest;

                    //agregar datos de coordenadas a request general
                    RappiCargoOrderCancel request = new RappiCargoOrderCancel()
                    {
                        external_order_id = orden.pedido.no_pedido,
                        rappi_order_id = orden.pedido.rappi_order_id,
                        cargo_order_id = vehicle_type,
                        partner_cancelation_reason = "CANCELADO POR GNC",
                        partner_cancelation_reason_other = "No se requiere recolección del pedido"
                    };

                    jsonRequest = Newtonsoft.Json.JsonConvert.SerializeObject(request);

                    using (var client = new HttpClient())
                    {
                        StringContent contenidoRequest;
                        HttpResponseMessage Res;
                        string result;
                        int attempts = 10;

                        client.BaseAddress = new Uri(URLBase);

                        client.DefaultRequestHeaders.Clear();

                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        client.DefaultRequestHeaders.Add("user-token", token.ToString());

                        try
                        {
                            contenidoRequest = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                            Res = client.PostAsync(URLBase + endpoint, contenidoRequest).GetAwaiter().GetResult();
                            result = Res.Content.ReadAsStringAsync().Result;
                            if (Res.IsSuccessStatusCode)
                            {
                                var response = Res.Content.ReadAsStringAsync().Result;
                                orderResponse = JsonConvert.DeserializeObject<RappiCargoOrderCancelResponse>(response);

                                if (orderResponse.successfull != true)
                                {
                                    successful_save = true;
                                }
                                else
                                {
                                    message = String.Format("Cancelación del pedido \"{0}\", obtuvo la respuesta \"{1}\" ", orden.pedido.no_pedido, Res.IsSuccessStatusCode + ": " + result);
                                    Loggs.File_errors(message, 6);
                                    successful_save = false;

                                    LogEventosRappi log = new LogEventosRappi();
                                    log.service_id = 2;
                                    log.execution_date = DateTime.Now;
                                    log.service_is_error = true;
                                    log.error_description = Res.StatusCode + '-' + Res.Content.ToString() + '-' + jsonRequest;
                                    log.service_response = result;
                                    SaveData.SaveLogRappi(log);

                                }
                            }
                            else
                            {
                                message = String.Format("La cancelación del pedido \"{0}\", obtuvo la respuesta \"{1}\" ", orden.pedido.no_pedido, Res.IsSuccessStatusCode + ": " + result);
                                Loggs.File_errors(message, 6);
                                successful_save = false;

                                LogEventosRappi log = new LogEventosRappi();
                                log.service_id = 2;
                                log.execution_date = DateTime.Now;
                                log.service_is_error = true;
                                log.error_description = Res.StatusCode + '-' + Res.Content.ToString() + '-' + jsonRequest;
                                log.service_response = result;
                                SaveData.SaveLogRappi(log);
                            }
                        }
                        catch (Exception ex)
                        {
                            message = String.Format("Error al obtener respuesta rappi cargo en el pedido  \"{0}\": \"{1}\" ", orden.pedido.no_pedido, ex.Message.ToString() + ' ' + ex.InnerException.ToString());
                            Loggs.File_errors(message, 6);
                        }
                    }

                    return successful_save;
                }
            }
            catch (Exception ex)
            {
                message = String.Format("La información del pedido  \"{0}\" no se encuentra disponible: \"{1}\" ", orden.pedido.no_pedido, ex.Message.ToString() + ' ' + ex.InnerException.ToString());
                Loggs.File_errors(message, 6);

                return false;
            }
        }
        public bool OrderCreate(OrderShip orden)
        {
            string message;
            try
            {
                bool existe_orden_eom = true;//GetOrderEOM(orden.pedido.no_pedido);
                bool successful_save = false;

                if (existe_orden_eom == true)
                {
                    RappiCargoOrderCreateResponse orderResponse = new RappiCargoOrderCreateResponse();
                    GetConfiguration conf = new GetConfiguration();

                    var vehicle_type = conf.GetVehileType();
                    var preparation_time = conf.GetPreparationTime();

                    using (var db = new iRouteEntities())
                    {
                        int id_lastmiller = 1;
                        var info_carrier = db.LastMiller.Where(x => x.id == id_lastmiller).FirstOrDefault();
                        string URLBase = info_carrier.url_base;
                        string endpoint = info_carrier.endpoint_create;
                        string token = info_carrier.token;
                        string jsonRequest;

                        //agregar datos de coordenadas a request general
                        RappiCargoOrderCreate request = new RappiCargoOrderCreate()
                        {
                            total_value = (double)orden.precio_total,
                            user_tip = 0,
                            vehicle_type = vehicle_type,
                            payment_method = "ONLINE",
                            preparation_time = 30,
                            client_info = new ClientInfo()
                            {
                                email = orden.externalDestination.email,
                                phone = orden.externalDestination.telefono,
                                first_name = orden.externalDestination.nombre,
                                last_name = orden.externalDestination.apellido,
                                address = orden.externalDestination.address1 + ' ' + orden.externalDestination.address2,
                                lat = orden.externalDestination.latitud.ToString(),
                                lng = orden.externalDestination.longitud.ToString(),
                                city = orden.externalDestination.ciudad,
                                zip_code = orden.externalDestination.codigo_postal.ToString()
                            },
                            order_id = orden.pedido.no_pedido
                        };

                        request.action_points = new List<ActionPoint>
                    {
                        new ActionPoint()
                    {
                            external_picking_point_id = orden.pedido.id_tienda_origen.ToString(),
                            action_type = "PICK_UP",
                            location_type = "STORE"
                    },
                        new ActionPoint(){
                            action_type = "DROP_OFF",
                            location_type = "CLIENT"
                        }
                    };

                        foreach (var action_point in request.action_points)
                        {
                            if (action_point.action_type == "PICK_UP")
                            {
                                action_point.products = new List<Product>();

                                foreach (var prod in orden.products)
                                {
                                    action_point.products.Add(new Product()
                                    {
                                        product_id = prod.SKU,
                                        name = prod.Descripcion,
                                        units = prod.QttyOrdered,
                                        ean = prod.upc,
                                        unit_price = (int)prod.Precio,

                                    });
                                }
                            }
                            else
                            {
                                action_point.products = new List<Product>();
                            }
                        }

                        jsonRequest = Newtonsoft.Json.JsonConvert.SerializeObject(request);

                        using (var client = new HttpClient())
                        {
                            StringContent contenidoRequest;
                            HttpResponseMessage Res;
                            string result;
                            int attempts = 10;

                            client.BaseAddress = new Uri(URLBase);

                            client.DefaultRequestHeaders.Clear();

                            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                            client.DefaultRequestHeaders.Add("user-token", token.ToString());
                            //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                            // Validar si ya se generó la orden Pickup a EOM . . . [LISTO]
                            // Intentar 10 veces, cada intento con espera de 15 segundos . . . [LISTO]
                            // Alerta por correo cuando no funcione el servicio de rappi . . . [LISTO]
                            // Despues de 10 intentos actualizar estatus ERROR por error de servicio de rappi . . . [LISTO]

                            try
                            {
                                for (int i = 1; i <= attempts; i++)
                                {
                                    contenidoRequest = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                                    Res = client.PostAsync(URLBase + endpoint, contenidoRequest).GetAwaiter().GetResult();
                                    result = Res.Content.ReadAsStringAsync().Result;
                                    if (Res.IsSuccessStatusCode)
                                    {
                                        var response = Res.Content.ReadAsStringAsync().Result;
                                        orderResponse = JsonConvert.DeserializeObject<RappiCargoOrderCreateResponse>(response);

                                        if (orderResponse.cargo_order_id != 0 && String.IsNullOrEmpty(orderResponse.tracking_url) == false)
                                        {
                                            // Mapear informacion de rappi a pedidoHeader
                                            orden.pedido.rappi_order_id = orderResponse.rappi_order_id.ToString();
                                            orden.pedido.tracking_url = orderResponse.tracking_url;
                                            orden.pedido.cargo_order_id = orderResponse.cargo_order_id.ToString();

                                            SaveData.UpdatePedidoHeader(orden);
                                            successful_save = true;
                                            break;
                                        }
                                        else
                                        {
                                            message = String.Format("No Válido - El pedido \"{0}\", obtuvo la respuesta \"{1}\" ", orden.pedido.no_pedido, Res.IsSuccessStatusCode + ": " + result);
                                            Loggs.File_errors(message, 6);
                                            successful_save = false;
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        message = String.Format("No Válido - El pedido \"{0}\", obtuvo la respuesta \"{1}\" ", orden.pedido.no_pedido, Res.IsSuccessStatusCode + ": " + result);
                                        Loggs.File_errors(message, 6);
                                        Console.WriteLine("Espera 15 segundos" + " | intento " + attempts.ToString());

                                        Thread.Sleep(1000 * 15);
                                        successful_save = false;

                                    }

                                    if (i == 10 && successful_save == false)
                                    {
                                        LogEventosRappi log = new LogEventosRappi();
                                        log.service_id = 2;
                                        log.execution_date = DateTime.Now;
                                        log.service_is_error = true;
                                        log.error_description = Res.StatusCode + '-' + Res.Content.ToString() + '-' + jsonRequest;
                                        log.service_response = result;
                                        SaveData.SaveLogRappi(log);
                                        SaveData.UpdateStatusOrder(orden.pedido.no_pedido, 11);

                                        //EmailService email = new EmailService();
                                        //_ = email.SendErrorLogNotification(email.ErrorLogNotificationTemplate(orden.pedido.no_pedido, "Error al crear orden Rappi Cargi", message));
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                message = String.Format("Error al obtener respuesta rappi cargo en el pedido  \"{0}\": \"{1}\" ", orden.pedido.no_pedido, ex.Message.ToString() + ' ' + ex.InnerException.ToString());
                                Loggs.File_errors(message, 6);
                            }
                        }
                    }
                }
                else
                {
                    successful_save = false;
                }
                return successful_save;

            }
            catch (Exception ex)
            {
                message = String.Format("La información del pedido  \"{0}\" no se encuentra disponible: \"{1}\" ", orden.pedido.no_pedido, ex.Message.ToString() + ' ' + ex.InnerException.ToString());
                Loggs.File_errors(message, 6);
                //var saveJsonError = BAlert.SaveErrorLogs(ex.Message, "ERROR 510 : Ocurrio error al consultar cobertura:" + "Origen: " + CarrierShipmentRequest.trip.shipper_postalcode + " Destino: " + CarrierShipmentRequest.trip.recipient_postalcode + " " + this.GetType().Name);
                return false;
            }
        }
    }
}