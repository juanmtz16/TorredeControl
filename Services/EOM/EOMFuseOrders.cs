using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Configuration;
using TorreControl.Models.EOM;
using TorreControl.Models;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Data.SqlClient;

namespace TorreControl.Services.EOM
{
    public class EOMOrders
    {
        public SqlConnection conn = null;
        private readonly iRouteEntities _contextiRoute;

        private string url_orders_status;
        private string api_eom_orders_shipping;
        private HttpClient _client;
        private HttpClient _clientAuth;
        public string Error;
        private string sso_eom_client_id;
        private string sso_eom_client_secret;
        private string sso_eom_url;
        private string sso_basic_user;
        private string sso_basic_pwd;

        public EOMOrders()
        {
            url_orders_status = ConfigurationManager.AppSettings["api_orders_status"].ToString();
            api_eom_orders_shipping = ConfigurationManager.AppSettings["api_eom_orders_shipping"].ToString();

            sso_basic_user = ConfigurationManager.AppSettings["sso_basic_user"].ToString();
            sso_basic_pwd = ConfigurationManager.AppSettings["sso_basic_pwd"].ToString();

            sso_eom_client_id = ConfigurationManager.AppSettings["sso_eom_client_id"].ToString(); 
            sso_eom_client_secret = ConfigurationManager.AppSettings["sso_eom_client_secret"].ToString();
            sso_eom_url = ConfigurationManager.AppSettings["sso_eom_url"].ToString(); 

            _client = new HttpClient();
            _client.DefaultRequestHeaders.Accept.Clear();
            _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            _clientAuth = new HttpClient();
            _clientAuth.DefaultRequestHeaders.Accept.Clear();
            _clientAuth.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<TokenResponse> GetTokenEOM()
        {
            TokenResponse tokenData = new TokenResponse();

            try
            {
                HttpContent content = new FormUrlEncodedContent(
                                                                new List<KeyValuePair<string, string>>
                                                                {
                                                                    new KeyValuePair<string, string>("grant_type", "client_credentials"),
                                                                    new KeyValuePair<string,string>("client_id", sso_eom_client_id),
                                                                    new KeyValuePair<string,string>("client_secret", sso_eom_client_secret)
                                                                });

                content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                content.Headers.ContentType.CharSet = "UTF-8";

                _clientAuth.DefaultRequestHeaders.ExpectContinue = false;

                HttpResponseMessage response = _clientAuth.PostAsync(new Uri(sso_eom_url), content).GetAwaiter().GetResult();

                tokenData = JsonConvert.DeserializeObject<TokenResponse>(response.Content.ReadAsStringAsync().Result);

                if (!string.IsNullOrEmpty(tokenData.error))
                {
                    tokenData.HasError = true;
                }

                tokenData.ExpiredTokenDate = DateTime.Now;

                return tokenData;
            }
            catch (Exception ex)
            {
                Error = ex.Message;

                return null;
            }
        }

        public async Task<string> GetSuperToken()
        {
            var Token = await GetTokenEOM();

            return Token.access_token;
        }

        public async Task<VMAlert> SendUpdateOrdersEOM(OutFileModel outFileModel)
        {
            VMAlert modelResponse = new VMAlert();

            _client.BaseAddress = new Uri(api_eom_orders_shipping);

            string jsonLoginSent = JsonConvert.SerializeObject(outFileModel);
            // string jsonLoginSent = "{\r\n    \"Description\": \"PEDIDO gnccliente@hotmail.com\",\r\n    \"InventorySource\": {\r\n        \"Id\": \"1178\",\r\n        \"Name\": \"ECOMMERCE\"\r\n    },\r\n    \"Destination\": {\r\n        \"Id\": 2,\r\n        \"Name\": \"Cliente final\"\r\n    },\r\n    \"SuppliedSheet\": {\r\n        \"Barcode\": \"\",\r\n        \"OrderDate\": \"2025-07-14T19:49:12\",\r\n        \"PayMethod\": \"Paypal\",\r\n        \"Subtotal\": 3589.70,\r\n        \"Discount\": 387.81,\r\n        \"ShippingCosts\": 0.00,\r\n        \"IVA\": 446.86,\r\n        \"Total\": 4036.56\r\n    },\r\n    \"Orders\": [\r\n        {\r\n            \"OrderType\": null,\r\n            \"GroupingReference\": \"ECOMMERCE\",\r\n            \"ExternalOrderId\": \"000498380\",\r\n            \"ExternalDestination\": {\r\n                \"Id\": \"gnccliente@hotmail.com\",\r\n                \"Name\": \"Marba Andrea Mendez Enriquez\",\r\n                \"Phone\": \"8120524931\",\r\n                \"State\": \"Nuevo Leon\",\r\n                \"City\": \"San Pedro Garza Garcia\",\r\n                \"Street\": \"vasconcelos 195\",\r\n                \"Suburb\": \"Santa Engracia\",\r\n                \"Number\": \"vasconcelos 195\",\r\n                \"PostalCode\": \"66220\",\r\n                \"AddressReference\": null\r\n            },\r\n            \"Products\": [\r\n                {\r\n                    \"Sku\": \"100107030\",\r\n                    \"ToSend\": 0,\r\n                    \"ToCancel\": 1,\r\n                    \"Price\": 0.00,\r\n                    \"ExternalItemId\": 11877,\r\n                    \"UnitDiscount\": 0.0,\r\n                    \"UnitIVA\": 108.5500,\r\n                    \"UnitVits\": 90.7400,\r\n                    \"TrackingNumber\": null,\r\n                    \"CarrierId\": null,\r\n                    \"CarrierName\": null,\r\n                    \"EndSuppliedDate\": \"2025-07-15T16:29:35\"\r\n                },\r\n                {\r\n                    \"Sku\": \"100107018\",\r\n                    \"ToSend\": 0,\r\n                    \"ToCancel\": 1,\r\n                    \"Price\": 0.00,\r\n                    \"ExternalItemId\": 11878,\r\n                    \"UnitDiscount\": 0.0,\r\n                    \"UnitIVA\": 142.9600,\r\n                    \"UnitVits\": 125.5300,\r\n                    \"TrackingNumber\": null,\r\n                    \"CarrierId\": null,\r\n                    \"CarrierName\": null,\r\n                    \"EndSuppliedDate\": \"2025-07-15T16:29:35\"\r\n                },\r\n                {\r\n                    \"Sku\": \"141603703\",\r\n                    \"ToSend\": 0,\r\n                    \"ToCancel\": 1,\r\n                    \"Price\": 0.00,\r\n                    \"ExternalItemId\": 11879,\r\n                    \"UnitDiscount\": 0.0,\r\n                    \"UnitIVA\": 16.9700,\r\n                    \"UnitVits\": 14.9000,\r\n                    \"TrackingNumber\": null,\r\n                    \"CarrierId\": null,\r\n                    \"CarrierName\": null,\r\n                    \"EndSuppliedDate\": \"2025-07-15T16:29:35\"\r\n                },\r\n                {\r\n                    \"Sku\": \"102106011\",\r\n                    \"ToSend\": 0,\r\n                    \"ToCancel\": 1,\r\n                    \"Price\": 0.00,\r\n                    \"ExternalItemId\": 11880,\r\n                    \"UnitDiscount\": 0.0,\r\n                    \"UnitIVA\": 178.3800,\r\n                    \"UnitVits\": 156.6400,\r\n                    \"TrackingNumber\": null,\r\n                    \"CarrierId\": null,\r\n                    \"CarrierName\": null,\r\n                    \"EndSuppliedDate\": \"2025-07-15T16:29:35\"\r\n                }\r\n            ],\r\n            \"TotalUnits\": 0\r\n        }\r\n    ],\r\n    \"Carrier\": null,\r\n    \"EndSuppliedDate\": \"2025-07-15T16:29:35\"\r\n}";

            try
            {
                
                string token = await GetSuperToken();
                _client.DefaultRequestHeaders.Add("token", token);

                _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(ASCIIEncoding.ASCII.GetBytes(string.Format("{0}:{1}", sso_basic_user, sso_basic_pwd))));

                var contenidoRequest = new StringContent(jsonLoginSent, Encoding.UTF8, "application/json");
                var response = _client.PostAsync(api_eom_orders_shipping, contenidoRequest).GetAwaiter().GetResult();
                var bodyResponse = response.Content.ReadAsStringAsync().Result;

                if (response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    modelResponse.success = false;
                    modelResponse.Message = bodyResponse;
                }
                else {
                    modelResponse.success = true;
                    modelResponse.Message = "La orden se actualizó correctamente, por favor espera unos minutos antes de validar la reasignacion de tienda";
                }

                return modelResponse;
            }
            catch (Exception ex)
            {
                modelResponse.success = false;
                modelResponse.Message = ex.Message;
        
                return modelResponse;
            }
        }

        public OutFileModel GetOutModelOrders(Orders orden_eom)
        {
            try
            {
                var outOrder = new List<Models.EOM.Order>();
                DateTime _EndSuppliedDate = DateTime.Now;
                var to_send = 0;
                int codigo_tienda_ruteo;
                //string descp_tienda_ruteo;

                //using (var db = new iRouteEntities())
                //{
                //    codigo_tienda_ruteo = Int32.Parse(db.ConfigRappi.Where(w => w.Campo == "tienda_default_ruteo").Select(s => s.Value).FirstOrDefault());

                //    descp_tienda_ruteo = db.Tienda.Where(w => w.store_code == codigo_tienda_ruteo).Select(s => s.description).FirstOrDefault();
                //}
                  
                var outProducts = new List<OrderProduct>();

                foreach (var product in orden_eom.order.orderItems.item)
                {
                    outProducts.Add(new OrderProduct()
                    {
                        Sku = product.ItemProduct.ProductPartNo,
                        Price = String.IsNullOrEmpty(product.ItemPrice) ? 0.00M: Decimal.Parse(product.ItemPrice),
                        ToSend = to_send,
                        ToCancel = Int32.Parse(product.ItemQuantity),
                        ExternalItemId = product.ItemID,
                        UnitDiscount = product.ItemDiscountDetails.itemDiscount.Where(w => w.ItemDiscName != "REWARDMIVI").Sum(s => Decimal.Parse(s.ItemDiscAmount)),
                        UnitIVA = Decimal.Parse(product.ItemTax),
                        UnitVits = product.ItemDiscountDetails.itemDiscount.Where(w=> w.ItemDiscName=="REWARDMIVI").Sum(s=> Decimal.Parse(s.ItemDiscAmount)),
                        EndSuppliedDate = _EndSuppliedDate,
                        CarrierId = new Nullable<int>(),
                        CarrierName = null,
                        TrackingNumber = null
                    });
                }

                outOrder.Add(new Models.EOM.Order()
                {
                    ExternalDestination = new Models.EOM.ExternalDestination()
                    {
                        Id = orden_eom.order.OrderCustomer.CustomerEmail,
                        City = orden_eom.order.OrderShippingCity,
                        Name = orden_eom.order.OrderContact,
                        Number = orden_eom.order.OrderShippingAddress1,
                        Phone = orden_eom.order.OrderShippingPhone,
                        PostalCode = orden_eom.order.OrderShippingZip.ToString(),
                        State = orden_eom.order.OrderShippingStateProvince,
                        Street = orden_eom.order.OrderShippingAddress1,
                        Suburb = orden_eom.order.OrderShippingAddress2
                    },
                    ExternalOrderId = orden_eom.order.OrderExternalOrderID,
                    GroupingReference = null,
                    Products = outProducts,
                    TotalUnits = outProducts.Sum(x => x.ToSend)
                    //Carrier = carrier == null ? null : new ShipCarrier() { Id = carrier.CarrierId, Name = carrier.CarriersCatalog.ShortName, TrackingNumber = carrier.ShipmentIdentificationNumber }
                });

                var outData = new OutFileModel()
                {
                    Description = "PEDIDO " + orden_eom.order.OrderCustomer.CustomerEmail,
                    Destination = new Destination()
                    {
                        Id = 2,
                        Name = "Cliente final"
                    },
                    //InventorySource = new Source()
                    //{
                    //    Id = codigo_tienda_ruteo.ToString(),
                    //    Name = descp_tienda_ruteo
                    //},
                    SuppliedSheet = new SuppliedSheets()
                    {
                        Barcode = string.Empty,
                        OrderDate = DateTime.Parse(orden_eom.order.OrderDate),
                        PayMethod = orden_eom.order.OrderPaymentType,
                        Discount = Decimal.Parse(orden_eom.order.OrderDiscountDetailsTotal),
                        IVA = Decimal.Parse(orden_eom.order.OrderAmountTax),
                        ShippingCosts = Decimal.Parse(orden_eom.order.OrderAmountShipping),
                        Subtotal = Decimal.Parse(orden_eom.order.OrderAmount),
                        Total = Decimal.Parse(orden_eom.order.OrderAmountTotal)
                    },
                    Orders = outOrder,
                    Carrier = null,
                    EndSuppliedDate = _EndSuppliedDate
                };

                return outData;
                
            }
            catch (Exception ex)
            {
                return null;
            }
        }


    }
}