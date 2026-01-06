using DocumentFormat.OpenXml.Vml.Office;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI.WebControls;
using TorreControl.Models.DTO;

namespace TorreControl.Services
{
    public class ConfigurationService
    {
        private readonly iRouteEntities _context_iRoute;
        private readonly me_xpr_01Entities _context_me;
        private readonly iPickEntities _context_iPick;
        public ConfigurationService(iRouteEntities i_RouteEntities, me_xpr_01Entities context_me, iPickEntities context_iPick)
        {
            _context_iRoute = i_RouteEntities;
            _context_me = context_me;
            _context_iPick = context_iPick;
        }

        public async Task<ConfListStoreWithCarriersAndListCarriers> GetDataCarrierByStore()
        {
            try
            {
                // Obtener Carrier_By_Store activos y su catálogo
                var carriersByStore = await _context_iRoute.Carrier_By_Store.ToListAsync();
                var carriersCatalog = await _context_iPick.CarriersCatalog
                    .Where(x => x.IsActive == true)
                    .ToListAsync();

                var excludedLocationCodes = new List<string>
                    {
                        "9101", "9102", "9103", "9104", "9105", "9106", "9107",
                        "9109", "9110", "9111", "9112", "9113", "9999",
                        "0001", "0002", "1158", "1905", "2379", "2579", "2580",
                        "2874"
                    };


                // Mapear información combinada de carrier + catálogo
                var carriers = carriersByStore
                    .Join(carriersCatalog,
                          cs => cs.carrierId,
                          cc => cc.Id,
                          (cs, cc) => new
                          {
                              cs.storeId,
                              cs.carrierId,
                              cs.priority,
                              cs.active,
                              carrierName = cc.ShortName
                          })
                    .ToList();

                // Obtener locations activas y con allow_customer_shipment_flag == true
                var locations = await (
                    from loc in _context_me.location
                    join addr in _context_me.address
                        on loc.location_id equals addr.parent_id
                    join cont in _context_me.contact
                        on loc.location_id equals cont.parent_id
                    where loc.active_flag == true
                          //&& loc.allow_customer_shipment_flag == true
                          && addr.address_type_id == 1
                          && addr.parent_type == 2
                          && loc.closed_date == null
                          && !loc.location_name.ToLower().Contains("cerrada")
                          && !excludedLocationCodes.Contains(loc.location_code)
                    select new
                    {
                        loc.location_code,
                        loc.location_name,
                        loc.allow_customer_shipment_flag,
                        loc.es_allow_customer_pickup_order_flag,
                        address = addr.address_line1 + ", " + addr.address_line2 + ", " + addr.address_city,
                        zip_code = addr.address_zip_code,
                        email = addr.address_email,
                        phone_number = cont.contact_number,
                        loc.latitude,
                        loc.longitude
                    }
                ).ToListAsync();

                // 1. Mapear storeShippingAndPickup
                var storeShippingAndPickup = locations
                    .Select(loc =>
                    {
                        var types = new List<string>();
                        if (loc.allow_customer_shipment_flag == true)
                        {
                            types.Add("Shipping");
                        }
                        if (loc.es_allow_customer_pickup_order_flag == true)
                        {
                            types.Add("Pickup");
                        }
                        return new LocationWithCarriersDTO
                        {
                            location_code = loc.location_code,
                            location_name = loc.location_name,
                            address = loc.address,
                            zip_code = loc.zip_code,
                            email = loc.email,
                            phone_number = loc.phone_number,
                            latitude = loc.latitude,
                            longitude = loc.longitude,
                            //allow_customer_shipment_flag = loc.allow_customer_shipment_flag,
                            collection_point_type = types,
                            carriers = carriers
                                .Where(c => c.storeId == loc.location_code)
                                .Select(c => new ConfCarrierByStoreDTO
                                {
                                    storeId = c.storeId,
                                    carrierId = c.carrierId,
                                    carrierName = c.carrierName,
                                    priority = c.priority,
                                    active = c.active
                                })
                                .ToList()
                        };
                    })
                    .OrderBy(x => x.carriers.Any())
                    //.Where(l => l.carriers.Any()) // Si se desea solo los que tienen al menos un carrier
                    .ToList();

                var queryStoreExpress = await _context_iRoute.Tienda.Where(x => x.rappi_store_status == true).ToArrayAsync();

                // 2. Mapear StoreExpress
                var StoreExpress = queryStoreExpress
                    .Select(ti => new LocationWithCarriersDTO
                    {
                        location_code = ti.store_code.ToString("D4"),
                        location_name = ti.description,
                        address = ti.address1 + ", " + ti.address2 + ", " + ti.city,
                        zip_code = ti.zipcode.ToString(),
                        email = ti.email,
                        phone_number = ti.phone,
                        longitude = (decimal?)ti.longitude,
                        latitude = (decimal?)ti.longitude,
                        collection_point_type = new List<string> { "Express" },
                        carriers = carriers
                            .Where(c => c.storeId == ti.store_code.ToString("D4"))
                            .Select(c => new ConfCarrierByStoreDTO
                            {
                                storeId = c.storeId,
                                carrierId = c.carrierId,
                                carrierName = c.carrierName,
                                priority = c.priority,
                                active = c.active
                            })
                            .ToList()
                    }).ToList();

                var allLocations = storeShippingAndPickup.Concat(StoreExpress);

                var groupedLocations = allLocations
                    .GroupBy(loc => loc.location_code)
                    .Select(group =>
                    {
                        var firstLocation = group.First();

                        return new LocationWithCarriersDTO
                        {
                            location_code = firstLocation.location_code, // Usar la clave del grupo
                            location_name = firstLocation.location_name,
                            address = firstLocation.address,
                            zip_code = firstLocation.zip_code,
                            email = firstLocation.email,
                            phone_number = firstLocation.phone_number,
                            latitude = firstLocation.latitude,
                            longitude = firstLocation.longitude,
                            //allow_customer_shipment_flag = firstLocation.allow_customer_shipment_flag,

                            // COMBINAR TIPOS DE RECOLECCIÓN
                            collection_point_type = group
                                .SelectMany(l => l.collection_point_type ?? new List<string>()) // Selecciona y aplana todas las listas de tipos
                                .Distinct()
                                .ToList(),

                            // COMBINAR TODOS LOS CARRIERS ÚNICOS DEL GRUPO
                            carriers = group
                                .SelectMany(l => l.carriers ?? new List<ConfCarrierByStoreDTO>()) // Asegura que la lista de carriers no sea null
                                .GroupBy(c => new { c.storeId, c.carrierId }) // Agrupar por ID de tienda y Carrier para desduplicar
                                .Select(g => g.First()) // Tomar la primera instancia de cada carrier único
                                .ToList()
                        };
                    })
                    .OrderBy(or => or.location_code)
                    .ToList();

                var result = groupedLocations;

                var carriersListData = carriersCatalog.Select(x => new ConfCarrierDTO
                {
                    Id = x.Id,
                    ShortName = x.ShortName,
                }).ToList();

                return new ConfListStoreWithCarriersAndListCarriers { data = result, dataCarriers = carriersListData };
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en GetDataCarrierByStore: " + ex.ToString());
                throw;
            }
        }

        public async Task<ConfResponseCreateCarrierByStore> SaveChangesShippingStore(SaveListConfCarrierByStoreDTO dataReceived)
        {
            try
            {
                // Validaciones iniciales
                if (dataReceived == null)
                {
                    throw new ArgumentNullException(nameof(dataReceived), "Los datos recibidos no pueden ser nulos");
                }

                if (string.IsNullOrEmpty(dataReceived.storeId))
                {
                    throw new ArgumentException("storeId es requerido", nameof(dataReceived.storeId));
                }

                // CORRECCIÓN: Comparar correctamente con el storeId individual
                var registrosExistentes = await _context_iRoute.Carrier_By_Store
                    .Where(e => e.storeId == dataReceived.storeId) // Cambio aquí: comparación directa
                    .ToListAsync();

                if (registrosExistentes.Any())
                {
                    _context_iRoute.Carrier_By_Store.RemoveRange(registrosExistentes);
                    await _context_iRoute.SaveChangesAsync(); // Confirmar eliminación antes de insertar
                }

                // Si no hay datos nuevos, solo eliminar los existentes
                if (dataReceived.data == null || !dataReceived.data.Any())
                {
                    return new ConfResponseCreateCarrierByStore
                    {
                        error = false,
                        message = "Se registró correctamente (sin datos nuevos)."
                    };
                }

                // Preparar los nuevos registros
                var nuevosRegistros = dataReceived.data.Select(x => new Carrier_By_Store
                {
                    storeId = x.storeId,
                    carrierId = x.carrierId,
                    priority = x.priority,
                    active = 1
                }).ToList();

                _context_iRoute.Carrier_By_Store.AddRange(nuevosRegistros);
                await _context_iRoute.SaveChangesAsync();

                return new ConfResponseCreateCarrierByStore
                {
                    error = false,
                    message = "Se registró correctamente."
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en SaveChangesShippingStore: " + ex.Message);
                throw new Exception("Error al crear los registros de Carrier_By_Store.", ex);
            }
        }

        public async Task<List<ConfLocationDTO>> GetShippingStore()
        {
            try
            {
                var storeIds = await _context_iRoute.Carrier_By_Store
                    .Where(e => e.active == 1)
                    .Select(e => e.storeId)
                    .ToListAsync();

                var data = await _context_me.location
                    .Where(e => e.active_flag == true && e.allow_customer_shipment_flag == true &&
                       !storeIds.Contains(e.location_code))
                    .Select(e => new ConfLocationDTO
                    {
                        location_code = e.location_code,
                        location_name = e.location_name,
                    })
                    .ToListAsync();

                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en getShippingStore: " + ex.ToString());
                throw new Exception(ex.Message);
                //return new List<ConfLocationDTO>();
            }
        }

        public async Task<ConfResponseCreateCarrierByStore> ActiveOrDeactivateStoreShipping(ConfCarrierByStoreDTO data)
        {
            try
            {
                var entity = await _context_iRoute.Carrier_By_Store
                    .FirstOrDefaultAsync(e => e.storeId == data.storeId && e.carrierId == data.carrierId);

                if (entity == null)
                {
                    var maxPriority = await _context_iRoute.Carrier_By_Store
                        .Where(e => e.storeId == data.storeId)
                        .MaxAsync(e => (int?)e.priority) ?? 0;

                    var newPriority = maxPriority + 1;
                    // Si no existe, crear nuevo registro
                    var newEntity = new Carrier_By_Store
                    {
                        storeId = data.storeId,
                        carrierId = data.carrierId,
                        priority = newPriority, // Usar priority del DTO o 1 por defecto
                        active = 1
                    };

                    _context_iRoute.Carrier_By_Store.Add(newEntity);
                    await _context_iRoute.SaveChangesAsync();

                    return new ConfResponseCreateCarrierByStore()
                    { error = false, message = "Registro creado correctamente." };
                }
                else
                {
                    // Si existe, eliminarlo
                    _context_iRoute.Carrier_By_Store.Remove(entity);

                    // Obtener todos los registros restantes del mismo storeId ordenados por prioridad
                    var remainingRecords = await _context_iRoute.Carrier_By_Store
                        .Where(e => e.storeId == data.storeId && e.carrierId != data.carrierId)
                        .OrderBy(e => e.priority)
                        .ToListAsync();

                    // Reorganizar las prioridades desde 1 hacia arriba
                    for (int i = 0; i < remainingRecords.Count; i++)
                    {
                        remainingRecords[i].priority = i + 1;
                    }

                    await _context_iRoute.SaveChangesAsync();

                    return new ConfResponseCreateCarrierByStore()
                    { error = false, message = "Registro eliminado correctamente." };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en deactivateStoreShipping: " + ex.Message.ToString());
                throw new Exception(ex.Message);
            }
        }

        public async Task<ConfResponseCreateCarrierByStore> UpdateStoreShippingPriorities(List<ConfCarrierByStoreDTO> data)
        {
            try
            {
                if (data == null || data.Count == 0)
                    return new ConfResponseCreateCarrierByStore()
                    { error = true, message = "No se recibieron datos para actualizar." };

                // Obtener todos los registros que necesitan ser actualizados
                var storeIds = data.Select(d => d.storeId).Distinct().ToList();
                var carrierIds = data.Select(d => d.carrierId).Distinct().ToList();

                var existingEntities = await _context_iRoute.Carrier_By_Store
                    .Where(e => storeIds.Contains(e.storeId) && carrierIds.Contains(e.carrierId))
                    .ToListAsync();

                if (existingEntities.Count != data.Count)
                {
                    return new ConfResponseCreateCarrierByStore()
                    {
                        error = true,
                        message = $"Algunos registros no existen en la base de datos."
                    };
                }

                // Actualizar las prioridades
                foreach (var item in data)
                {
                    var entity = existingEntities.FirstOrDefault(e => e.storeId == item.storeId && e.carrierId == item.carrierId);
                    if (entity != null)
                    {
                        entity.priority = item.priority;
                    }
                }

                await _context_iRoute.SaveChangesAsync();

                return new ConfResponseCreateCarrierByStore()
                { error = false, message = $"Se actualizaron {data.Count} registros correctamente." };
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en updateStoreShippingPriorities: " + ex.Message.ToString());
                throw new Exception(ex.Message);
            }
        }
    }
}