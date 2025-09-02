using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using TorreControl.Models;
using TorreControl.Models.DTO;

namespace TorreControl.Services
{
    public class InventarioService
    {
        private readonly iRouteEntities _context;

        public InventarioService(iRouteEntities irouteEntities)
        {
            _context = irouteEntities;
        }

        public async Task<ResponseDataFilterReportInventory> GetDataFilter()
        {
            try
            {
                // Lista de tiendas a excluir
                var excludedStores = new List<int> { 2379, 1158, 1, 1198, 2579, 2580 };

                var stores = await _context.Tienda
                    .Where(x => !excludedStores.Contains(x.store_code)) // Excluir tiendas específicas
                    .Select(x => new StoreFilter()
                    {
                        Id = x.store_code,
                        Name = x.store_code + " - " + x.description
                    })
                    .ToListAsync();

                var products = await _context.Producto
                    .Where(x => x.status == "Activo")
                    .Select(x => new ProductsFilter()
                    {
                        Id = x.sku,
                        Name = x.sku + " - " + x.description
                    })
                    .ToListAsync();

                return new ResponseDataFilterReportInventory()
                {
                    storeFilters = stores,
                    productsFilters = products
                };
            }
            catch (Exception ex)
            {
                var stores = new List<StoreFilter>();
                var products = new List<ProductsFilter>();
                return new ResponseDataFilterReportInventory()
                {
                    storeFilters = stores,
                    productsFilters = products
                };
            }
        }

        public async Task<List<ResponseSinInventario>> GetDataStoresWithInsufficientProducts(
    DateTime dateFrom,
    DateTime dateTo,
    FilterSelection storeFilter,
    FilterSelection productFilter,
    string no_pedido)
        {
            try
            {
                IQueryable<LogEstatusInventario> baseQuery = _context.LogEstatusInventario;

                // Si no_pedido tiene valor, solo buscar por no_pedido (lógica original)
                if (!string.IsNullOrEmpty(no_pedido))
                {
                    baseQuery = baseQuery.Where(inv => inv.no_pedido == no_pedido);
                }
                else
                {
                    // Aplicar filtros de fecha (siempre requeridos cuando no hay no_pedido)
                    baseQuery = baseQuery.Where(inv => inv.fecha >= dateFrom && inv.fecha <= dateTo);

                    // Aplicar filtro de tiendas
                    baseQuery = ApplyStoreFilter(baseQuery, storeFilter);

                    // Aplicar filtro de productos
                    baseQuery = ApplyProductFilter(baseQuery, productFilter);
                }

                // Ahora hacer el JOIN y proyección después de aplicar todos los filtros
                var data = await baseQuery
                    .Join(_context.Tienda,
                          inv => inv.store_no,
                          st => st.store_code,
                          (inv, st) => new ResponseSinInventario
                          {
                              no_pedido = inv.no_pedido,
                              no_store = inv.store_no.ToString(),
                              store = inv.store_no + " - " + st.description,
                              fecha = inv.fecha,
                              sku = inv.sku,
                              ordenado = inv.ordenado,
                              inventario_teorico = inv.inventario_teorico,
                              catalogo_activo = inv.catalogo_activo
                          })
                    .Join(_context.Producto,
                    prev => prev.sku,
                    prod => prod.sku,
                    (prev, prod) => new ResponseSinInventario
                    {
                        no_pedido = prev.no_pedido,
                        no_store = prev.no_store,
                        store = prev.store,
                        fecha = prev.fecha,
                        sku = prev.sku + " - " + prod.description,
                        ordenado = prev.ordenado,
                        inventario_teorico = prev.inventario_teorico,
                        catalogo_activo = prev.catalogo_activo
                    })
                    .OrderByDescending(x => x.fecha)
                    .ToListAsync();

                return data;
            }
            catch (Exception ex)
            {
                // Log del error específico para debugging
                System.Diagnostics.Debug.WriteLine($"Error en GetDataReport1: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");

                return new List<ResponseSinInventario>();
            }
        }

        private IQueryable<LogEstatusInventario> ApplyStoreFilter(IQueryable<LogEstatusInventario> query, FilterSelection storeFilter)
        {
            if (storeFilter == null) return query;

            // Si selectAll es true, no aplicar filtro (traer todas las tiendas)
            if (storeFilter.SelectAll)
            {
                return query;
            }

            // Si no hay IDs especificados, traer todas las tiendas
            if (storeFilter.Ids == null || !storeFilter.Ids.Any())
            {
                return query;
            }

            // Convertir los IDs de string a int
            var storeIdsInt = new List<int>();
            foreach (var storeId in storeFilter.Ids)
            {
                if (!string.IsNullOrEmpty(storeId) && int.TryParse(storeId, out int parsedId))
                {
                    storeIdsInt.Add(parsedId);
                }
            }

            if (!storeIdsInt.Any()) return query;

            // Aplicar filtro normal o invertido
            if (storeFilter.Inverted)
            {
                // Filtro invertido: excluir las tiendas especificadas
                return query.Where(inv => !storeIdsInt.Contains(inv.store_no));
            }
            else
            {
                // Filtro normal: incluir solo las tiendas especificadas
                return query.Where(inv => storeIdsInt.Contains(inv.store_no));
            }
        }

        private IQueryable<LogEstatusInventario> ApplyProductFilter(IQueryable<LogEstatusInventario> query, FilterSelection productFilter)
        {
            if (productFilter == null) return query;

            // Si selectAll es true, no aplicar filtro (traer todos los productos)
            if (productFilter.SelectAll)
            {
                return query;
            }

            // Si no hay IDs especificados, traer todos los productos
            if (productFilter.Ids == null || !productFilter.Ids.Any())
            {
                return query;
            }

            // Filtrar SKUs vacíos o nulos
            var validProductIds = productFilter.Ids.Where(p => !string.IsNullOrEmpty(p)).ToList();
            if (!validProductIds.Any()) return query;

            // Aplicar filtro normal o invertido
            if (productFilter.Inverted)
            {
                // Filtro invertido: excluir los productos especificados
                return query.Where(inv => !validProductIds.Contains(inv.sku));
            }
            else
            {
                // Filtro normal: incluir solo los productos especificados
                return query.Where(inv => validProductIds.Contains(inv.sku));
            }
        }
    }
}