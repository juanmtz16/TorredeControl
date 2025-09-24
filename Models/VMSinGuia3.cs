using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class VMSinGuia3
    {
        public string NumeroOrden { get; set; }               // ph.no_pedido
        public DateTime? FechaCreacion { get; set; }           // ph.create_date
        public DateTime? FechaFinal { get; set; }              // ph.last_update
        public string MetodoCompra { get; set; }                // label del catálogo del "canal de venta" según la tienda de origen
        public string TiendaVende { get; set; }               // Se actualizo para indicar cual es la tienda de origen
        public int? TiendaSurte { get; set; }                  // ph.id_tienda_origen
        public string Carrier { get; set; }                   // lm.description
        public string Tipo_Servicio { get; set; }             // 'Entrega Express' (constante)
        public string Correo { get; set; }                    // ed.email
        public string Calle { get; set; }                     // ed.address1
        public string Colonia { get; set; }                   // ed.address2
        public string Ciudad { get; set; }                    // ed.ciudad
        public string Estado { get; set; }                    // ed.estado
        public string CodigoPostal { get; set; }              // ed.codigo_postal
        public string Referencia { get; set; }                // ed.referencia
        public decimal? Total { get; set; }                    // ph.total_pedido
        public string Estatus { get; set; }                   // ep.descripcion
        public bool? DiaSiguiente { get; set; }                // ph.iConvert_auto
    }
}