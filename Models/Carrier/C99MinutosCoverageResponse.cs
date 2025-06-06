using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TorreControl.Models.Carrier
{
    public class C99MinutosCoverageResponse
    {
        public int responseCode { get; set; }
        public string message { get; set; }
        public DataCoverageResponse data { get; set; }

    }

    public class DataCoverageResponse
    {
        public bool hasCoverage { get; set; }
        public List<string> deliveryTypes { get; set; }
    }
}