using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TorreControl.Models.Carrier
{
    public class TeikerCoverageResponse
    {
        public int TipoTarifa { get; set; }
        public int IdPrecios { get; set; }
        public string Precio { get; set; }
        public int TipoEnvio { get; set; }
        public string Descripcion { get; set; }
        public string Cobertura { get; set; }
        public string Dias { get; set; }

    }

}