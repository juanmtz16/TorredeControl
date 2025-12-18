using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TorreControl;
using TorreControl.Models;

public class UtfOrdersService
{
    public async Task<List<ViewModelOrdenes>> ObtenerPedidosUTF(
        DateTime fechaIni,
        DateTime fechaFin,
        string orden,
        string estatus)
    {
        var dbIroute = new iRouteEntities();
        var pedidos = new List<ViewModelOrdenes>();
        List<ViewModelOrdenes> lista_pickup = new List<ViewModelOrdenes>();

        var fechaIniDate = fechaIni;
        var fechaFinDate = fechaFin.AddDays(1);

        /* 17/09/2025
         Si la fecha final incluye el dia actual se le debe de restar un dia.
         La recuperación de pedidos UTF solo aplica para ordenes con fecha de orden anterior a la fecha actual.
         De esta forma se asegura que se haya ejecutado la actualizacion de inventario en EOM.
        */
        if (fechaFinDate >= DateTime.Now)
        {
            fechaFinDate = DateTime.Now.AddDays(-1);
        }
        using (var db = new EOMNotifyEntities())
        {
            try
            {
                var relCanalVentaTienda = dbIroute.Rel_CanalVentaTienda.ToList();
                var CanalVentaCatalogo = dbIroute.CanalVentaCatalogo.ToList();
                // PASO 1: Obtener los headers únicos por orden (último registro)
                var headersQuery = db.EOMNotification_Header
                    .Where(header => header.order_date.HasValue &&
                                   (
                                   (!string.IsNullOrEmpty(orden) && header.orden_number == orden)
                                    ||
                                   (string.IsNullOrEmpty(orden) &&
                                   header.order_date >= fechaIniDate &&
                                   header.order_date <= fechaFinDate)) &&
                                   header.OrderStatus == "Ordered")
                    .AsEnumerable() // Traer a memoria para hacer el GroupBy
                    .GroupBy(header => header.orden_number)
                    .Select(g => g.OrderByDescending(h => h.fecha_creacion)
                               .FirstOrDefault())
                    .Where(h => h != null)
                    .ToList();

                // PASO 2: Obtener los números de orden que queremos procesar
                var ordenesNumeros = headersQuery.Select(h => h.orden_number).ToList();

                // PASO 3: Filtrar por detalles que cumplen las condiciones
                var detallesValidos = db.EOMNotification_Detail
                    .Where(d => ordenesNumeros.Contains(d.order_number) &&
                            d.item_status_id == "40" &&
                            (
                            (!string.IsNullOrEmpty(orden) && d.order_number == orden)
                            ||
                            (string.IsNullOrEmpty(orden) &&
                                d.fecha_creacion.HasValue &&
                                d.fecha_creacion >= fechaIniDate &&
                                d.fecha_creacion <= fechaFinDate)
                        ))
                    .ToList();

                // Filtrar headers que tienen detalles válidos
                var ordenesConDetalles = detallesValidos.Select(d => d.order_number).Distinct().ToList();
                var headersFinales = headersQuery.Where(h => ordenesConDetalles.Contains(h.orden_number)).ToList();

                // PASO 4: Para cada header, obtener el detalle más reciente
                var resultadosBase = new List<dynamic>();

                foreach (var header in headersFinales)
                {
                    // Obtener el último detalle para esta orden
                    var ultimoDetalle = detallesValidos
                        .Where(d => d.order_number == header.orden_number)
                        .OrderByDescending(d => d.fecha_creacion)
                        .FirstOrDefault();

                    // Calcular total de piezas para esta orden
                    var totalPiezas = db.EOMNotification_Detail
                        .Where(o => o.order_number == header.orden_number)
                        .ToList() // Traer a memoria para hacer el GroupBy
                        .GroupBy(o => o.sku)
                        .Sum(g => g.Sum(x => x.quantity));

                    resultadosBase.Add(new
                    {
                        t1 = header,
                        t2 = ultimoDetalle,
                        totalPiezas = totalPiezas
                    });
                }

                // PASO 5: Ordenar por fecha de orden
                var resultadosOrdenados = resultadosBase
                    .OrderByDescending(x => x.t1.order_date)
                    .ToList();

                // PASO 6: Crear los ViewModels
                lista_pickup = resultadosOrdenados.Select(x =>
                {
                    float? horasTotal = null;
                    if (x.t1.order_date != null)
                    {
                        TimeSpan diferencia = x.t2.fecha_creacion - x.t1.order_date;
                        horasTotal = (float)diferencia.TotalHours;
                    }

                    var canalVentaId = relCanalVentaTienda
                    .Where(w => w.tienda_id == Convert.ToInt32(x.t1.affiliate_externalid))
                    .Select(w => (int?)w.canal_venta_id) // lo hago nullable para manejar FirstOrDefault
                    .FirstOrDefault() ?? 4;
                    var canalVenta = CanalVentaCatalogo
                        .Where(w => w.id == canalVentaId)
                        .Select(w => w.nombreCanal)
                        .FirstOrDefault();

                    var esRecuperado = x.t1.orden_number.ToString().StartsWith("9");

                    return new ViewModelOrdenes
                    {
                        orden = x.t1.orden_number,
                        fecha_orden = x.t1.order_date ?? fechaIniDate,
                        metodo_compra = canalVenta,
                        ciudad_compra = "",
                        tienda_origen = x.t1.affiliate_externalid,
                        tienda_surtido = "",
                        cliente_direccion = "",
                        id_tienda_surtido = x.t2?.supplier_name,
                        cliente_nombre = x.t1.customer_firstname + " " + x.t1.customer_lastname,
                        cliente_telefono = null,
                        cliente_correo = x.t1.customer_email,
                        metodo_pago = null,
                        metodo_entrega = null,
                        piezas = x.totalPiezas,
                        estatus_id = x.t2?.item_status_id,
                        estatus = (
                            x.t2?.item_status_id == "4" ? "Pendiente" :
                            x.t2?.item_status_id == "15" ? "Surtida" :
                            x.t2?.item_status_id == "17" ? "Entregada" :
                            x.t2?.item_status_id == "29" ? "Cancelada" :
                            x.t2?.item_status_description
                        ),
                        tiempo_preparacion = 0f,
                        tiempo_recoleccion = 0f,
                        tiempo_transito = 0f,
                        tiempo_total = 0f,
                        total_orden = (decimal?)x.t1.order_total,
                        recuperado = esRecuperado
                    };
                }).ToList();

                if (lista_pickup != null)
                {
                    pedidos.AddRange(lista_pickup);
                }
            }
            catch (Exception ex)
            {
                // Log del error para debugging
                System.Diagnostics.Debug.WriteLine($"Error en ObtenerPedidosUTF: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                throw; // Re-throw para mantener el comportamiento original
            }
        }

        return pedidos;
    }
}
