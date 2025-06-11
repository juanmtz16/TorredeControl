using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class VMLabels
    {
        public string label { get; set; }
        public DateTime? fecha { get; set; }
        public string carrier { get; set; }
        public string pdfbase { get; set; }
        public bool activa { get; set; }

    }
}