using System;
using System.Collections.Generic;
using SQLite;

namespace RR.Models
{
    public class Venta
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int ClienteId { get; set; }
        public DateTime Fecha { get; set; }

        // Totales de la venta
        public decimal Subtotal { get; set; }
        public decimal IVA { get; set; }
        public decimal Total { get; set; }

        // Lista de detalles (no se guarda en SQLite directamente)
        [Ignore]
        public List<VentaDetalle> Detalles { get; set; }
    }
}
