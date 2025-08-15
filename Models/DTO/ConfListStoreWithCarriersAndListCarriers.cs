using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models.DTO
{
    public class ConfListStoreWithCarriersAndListCarriers
    {
        public List<LocationWithCarriersDTO> data {  get; set; }
        public List<ConfCarrierDTO> dataCarriers { get; set; }
    }
}