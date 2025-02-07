using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using TorreControl.Models;
using System.Web;

namespace TorreControl.Services
{
    public class Pedido
    {
        public int SavePedido(Models.Orders orders, string xml)
        {
            try
            {
                using (iRouteEntities iRoute = new iRouteEntities())
                {
                    ExternalDestination externalDestination = new ExternalDestination()
                    {
                        address1 = orders.order.OrderShippingAddress1,
                        address2 = orders.order.OrderShippingAddress2,
                        apellido = orders.order.LastName,
                        ciudad = orders.order.OrderShippingCity,
                        codigo_postal = orders.order.OrderShippingZip.ToString(),
                        customer_external_id = (long)Convert.ToDouble(orders.order.OrderCustomer.CustomerExternalID),
                        email = orders.order.OrderCustomer.CustomerEmail,
                        estado = orders.order.OrderShippingStateProvince,
                        fecha_creacion = Convert.ToDateTime(orders.order.OrderDate),
                        latitud = 0,
                        longitud = 0,
                        nombre = orders.order.FirstName,
                        no_pedido = orders.order.OrderExternalOrderID,
                        pais = orders.order.OrderShippingCountry,
                        referencia = orders.order.CustomData2,
                        telefono = orders.order.OrderShippingPhone
                    };

                    iRoute.ExternalDestination.Add(externalDestination);

                    decimal totalAlto = 0;
                    decimal totalAncho = 0;
                    decimal totalProfuncidad = 0;
                    decimal totalPeso = 0;
                    int conteo = 0;

                    foreach (Models.Item product in orders.order.orderItems.item)
                    {
                        Producto productoSearch = iRoute.Producto.Where(x => x.sku == product.ItemProduct.ProductPartNo).FirstOrDefault();
                        totalAlto += productoSearch.height.Value;
                        totalAncho += productoSearch.width.Value;
                        totalProfuncidad += productoSearch.depth.Value;
                        totalPeso += productoSearch.weight.Value;
                        conteo += Convert.ToInt32(product.ItemQuantity);
                    }

                    PedidoHeader pedido = new PedidoHeader()
                    {
                        cantidad_articulos = conteo,
                        create_date = DateTime.Now,
                        file_xml = xml,
                        last_update = DateTime.Now,
                        no_pedido = orders.order.OrderExternalOrderID.ToString(),
                        total_alto = totalAlto,
                        total_ancho = totalAncho,
                        total_pedido = Convert.ToDecimal(orders.order.OrderAmountTotal),
                        total_peso = totalPeso,
                        total_profundidad = totalProfuncidad,
                        status_id = 1
                    };
                    iRoute.PedidoHeader.Add(pedido);

                    List<PedidoDetail> detallesP = new List<PedidoDetail>();

                    foreach (Models.Item product in orders.order.orderItems.item)
                    {
                        PedidoDetail detailPedido = new PedidoDetail()
                        {
                            cantidad = Convert.ToInt32(product.ItemQuantity),
                            impuesto = Convert.ToDecimal(product.ItemTax),
                            no_pedido = orders.order.OrderExternalOrderID.ToString(),
                            precio = Convert.ToDecimal(product.ItemPrice),
                            sku = product.ItemProduct.ProductPartNo
                        };
                        detallesP.Add(detailPedido);
                    }
                    iRoute.PedidoDetail.AddRange(detallesP);
                    iRoute.SaveChanges();

                    return 1;
                }
            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    Loggs.File_errors(String.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State), 4);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Loggs.File_errors(String.Format("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage), 5);
                    }
                }
                return 0;
            }
            catch (Exception e)
            {
                return 0;
            }
        }
    }
}