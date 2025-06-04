using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TorreControl.Models
{
    public class PostalCodeAndStoreViewModel
    {
        public int intento { get; set; }
        public string Code { get; set; }
        public string SourceId { get; set; }
        public int CarrierId { get; set; }
        public Nullable<int> Priority { get; set; }
    }
}