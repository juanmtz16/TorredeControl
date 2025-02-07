using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class ViewModelIndexCuadricular
    {
        public string Fecha { get; set; }
        public int PorAsignar { get; set; }
        public int ReasignadosOmni { get; set; }
        public int PorAceptar { get; set; }
        public int Preparacion { get; set; }
        public int RetrasoRecoleccion { get; set; }
        public int CanceladasPrePickup { get; set; }
        public int Transito { get; set; }
        public int RetrasoEntrega { get; set; }
        public int Entregados { get; set; }
        public int CanceladasPostPickup { get; set; }
    }
}