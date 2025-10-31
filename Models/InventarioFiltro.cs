using System.Collections.Generic;

namespace TorreControl.Models
{
    public class InventarioFiltro
    {
        public List<int> Tiendas { get; set; }
        public bool TodasLasTiendas { get; set; }
        public List<string> Tipos { get; set; }
        public List<string> Zonas { get; set; }
        public List<string> Regiones { get; set; }
        public List<string> Categorias { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10000;
        public string FechaDesde { get; set; }
        public string FechaHasta { get; set; }
    }
}