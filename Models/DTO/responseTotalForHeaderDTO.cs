using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models.DTO
{
    public class responseTotalForHeaderDTO
    {
        public string totalOrders {  get; set; }
        public string totalCompleteOrders { get; set; }
        public string totalCanceledOrders { get; set; }
    }
}