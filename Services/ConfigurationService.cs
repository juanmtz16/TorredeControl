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
        public ConfigurationService(iRouteEntities i_RouteEntities, me_xpr_01Entities context_me)
        {
            _context_iRoute = i_RouteEntities;
            _context_me = context_me;
        }

        public async Task<List<LocationWithCarriersDTO>> GetDataCarrierByStore()
        {
            try
            {
                // 1. Obtener todos los Carrier_By_Store activos
                var carriers = await _context_iRoute.Carrier_By_Store
                    //.Where(c => c.active == 1)
                    .ToListAsync();

                // 2. Obtener todas las locations activas y que permiten recolección
                var locations = await _context_me.location
                    .Join(
                        _context_me.address,
                        l => l.location_id,
                        a => a.parent_id,
                        (l, a) => new { l, a }
                    )
                    .Join(
                        _context_me.contact,
                        x => x.l.location_id,
                        c => c.parent_id,
                        (x, c) => new { x.l, x.a, c }
                    )
                    .Where(x => x.l.active_flag == true
                        && x.l.allow_customer_shipment_flag == true
                        && x.a.address_type_id == 1
                        && x.a.parent_type == 2)
                    .Select(x => new
                    {
                        x.l.location_id,
                        x.l.location_code,
                        x.l.location_name,
                        x.l.allow_customer_shipment_flag,
                        email = x.a.address_email,
                        phone_number = x.c.contact_number,
                        address = String.Concat(x.a.address_line1, ", ", x.a.address_line2, ", ", x.a.address_city),
                        zip_code = x.a.address_zip_code,
                        x.l.latitude,
                        x.l.longitude,
                    })
                    .ToListAsync();

                // 3. Unir en memoria usando LINQ
                var result = locations
                    .GroupJoin(
                        carriers,
                        loc => loc.location_code,
                        cbs => cbs.storeId,
                        (loc, carrierGroup) => new LocationWithCarriersDTO
                        {
                            location_code = loc.location_code,
                            location_name = loc.location_name,
                            address = loc.address,
                            email = loc.email,
                            phone_number = loc.phone_number,
                            zip_code = loc.zip_code,
                            latitude = loc.latitude,
                            longitude = loc.longitude,
                            allow_customer_shipment_flag = loc.allow_customer_shipment_flag,
                            carriers = carrierGroup.Select(c => new ConfCarrierByStoreDTO
                            {
                                storeId = c.storeId,
                                carrierId = c.carrierId,
                                priority = c.priority,
                                active = c.active
                            }).ToList()
                        }
                    )
                    .Where(l => l.carriers.Any()) // Si solo quieres los que tienen al menos un carrier
                    .ToList();

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en getDataCarrierByStore: " + ex.ToString());
                throw new Exception(ex.Message);
                //return new List<ConfCarrierByStoreDTO>();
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

        public async Task<ConfResponseCreateCarrierByStore> CreateShippingStore(List<ConfCarrierByStoreDTO> data)
        {
            try
            {
                var storeIds = data.Select(e => e.storeId).ToList();

                var dataExist = await _context_iRoute.Carrier_By_Store
                    .Where(e => storeIds.Contains(e.storeId))
                    .ToListAsync();

                if (dataExist.Count > 0)
                    return new ConfResponseCreateCarrierByStore()
                    { error = true, message = "Los datos que intenta insertar ya existen en la base de datos." };

                var newEntities = data.Select(x => new Carrier_By_Store
                {
                    storeId = x.storeId,
                    carrierId = x.carrierId,
                    priority = x.priority,
                    active = 1
                }).ToList();

                _context_iRoute.Carrier_By_Store.AddRange(newEntities);
                await _context_iRoute.SaveChangesAsync();

                return new ConfResponseCreateCarrierByStore() { error = false, message = "Se registró correctamente." };
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en createShippingStore: " + ex.Message.ToString());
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