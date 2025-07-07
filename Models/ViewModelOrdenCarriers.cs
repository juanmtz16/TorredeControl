using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ViewModelOrdenCarriers
    {
        public string Description { get; set; }
        public string Logo { get; set; }
        public int CarrierId { get; set; }
        public string Code { get; set; }
        public string SourceId { get; set; }
        public Nullable<int> Priority { get; set; }
    }
}