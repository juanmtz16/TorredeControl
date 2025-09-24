using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TorreControl.Models
{
    public class DashboardTransitoViewModel
    {
        public string NumeroOrden { get; set; }
        public int? SupplyOrder_RequestId { get; set; }
        public string CarrierSLA_carrier_name { get; set; }
        public string SupplyOrderStatusCatalog_Status { get; set; }
        public string StatusGNC_estatus_gnc { get; set; }
        public string MetodoCompra { get; set; }
        public string Request_TiendaVende { get; set; }
        public string Request_TiendaSurte { get; set; }
        public DateTime? SupplyOrder_FechaCreacion { get; set; }
        public DateTime? SupplyOrder_FechaSurtido { get; set; }
        public DateTime? ShipmentTracking_FechaGuia { get; set; }
        public string CarrierRates_TipoServicio { get; set; }
        public string ShipmentTracking_ShipmentIdentificationNumber { get; set; }
        public int? ShipmentTracking_Id { get; set; }
        public int? TrackShipmentCarrier_Id { get; set; }
        public DateTime? TrackShipment_FechaEvento { get; set; }
        public DateTime? TrackShipment_CreatedDate { get; set; }
        public string TrackShipment_EventCode { get; set; }
        public string RelEventCode_EventCodeIPick { get; set; }
        public string TrackShipment_Event_Description { get; set; }
    }
}