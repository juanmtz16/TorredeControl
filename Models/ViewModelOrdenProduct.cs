using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ViewModelOrdenProduct
    {
        public string sku { get; set; }
        public string descripcion { get; set; }
        public int? qttyOrdered { get; set; }
        public int? qttySupply { get; set; }
        public int? inventario_disponible { get; set; }

        public string es_UTF { get; set; }

        public Decimal item_price { get; set; }
        public Decimal item_total { get; set; }
        public string item_status { get; set; }
    }
}