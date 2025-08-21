using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models.DTO
{
    public class StoreFilter
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class ProductsFilter
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    public class ResponseDataFilterReportInventory
    {
        public List<StoreFilter> storeFilters { get; set; }
        public List<ProductsFilter> productsFilters { get; set; }
    }
}