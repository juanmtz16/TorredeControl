using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TorreControl.Models.DTO
{
    public class SaveListConfCarrierByStoreDTO
    {
        [JsonProperty("storeId")]
        [JsonRequired]
        [Required(ErrorMessage = "storeId es requerido")]
        public string storeId { get; set; }

        [JsonProperty("data")]
        public List<ConfCarrierByStoreDTO> data { get; set; }

        public SaveListConfCarrierByStoreDTO()
        {
            data = new List<ConfCarrierByStoreDTO>();
        }
    }


    //public class ConfReceivedCarrierByStoreDTO
    //{
    //    public string storeId { get; set; }
    //    public int carrierId { get; set; }
    //    public int priority { get; set; }
    //}
}