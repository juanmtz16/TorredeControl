using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TorreControl.Models.DTO
{
    public class FilterSelection
    {
        public List<string> Ids { get; set; }
        public bool SelectAll { get; set; }
        public bool Inverted { get; set; }

        public FilterSelection()
        {
            Ids = new List<string>();
            SelectAll = false;
            Inverted = false;
        }
    }
    public class ReporteTiendasSinInventarioRequest
    {
        [Required]
        public string DateFrom { get; set; }

        [Required]
        public string DateTo { get; set; }

        public FilterSelection StoreFilter { get; set; }

        public FilterSelection ProductFilter { get; set; }

        public string NoOrden { get; set; }

        public ReporteTiendasSinInventarioRequest()
        {
            StoreFilter = new FilterSelection();
            ProductFilter = new FilterSelection();
        }

        // Método helper para validar fechas
        public bool IsValidDateRange()
        {
            if (DateTime.TryParseExact(DateFrom, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out DateTime from) &&
                DateTime.TryParseExact(DateTo, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out DateTime to))
            {
                return from <= to;
            }
            return false;
        }
    }
}