using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TorreControl.Models.DTO
{
    public class ConfCarrierByStoreDTO
    {
        [JsonProperty("storeId")]
        [JsonRequired]
        [Required(ErrorMessage = "storeId es requerido")]
        public string storeId { get; set; }

        [JsonProperty("carrierId")]
        [JsonRequired]
        [Required(ErrorMessage = "carrierId es requerido")]
        public int carrierId { get; set; }
        public string carrierName { get; set; }

        [JsonProperty("priority")]
        [JsonRequired]
        [Required(ErrorMessage = "priority es requerido")]
        public int priority { get; set; }
        public int active { get; set; }

    }
}