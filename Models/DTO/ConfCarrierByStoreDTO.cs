using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models.DTO
{
    public class ConfCarrierByStoreDTO
    {
        public string storeId { get; set; }
        public int carrierId { get; set; }
        public int priority { get; set; }
        public int active { get; set; }

    }
}