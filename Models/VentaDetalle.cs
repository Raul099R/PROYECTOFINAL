using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace RR.Models
{
    public class VentaDetalle
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int VentaId { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        // Calculado automáticamente
        public decimal Subtotal => Cantidad * PrecioUnitario;

        [Ignore] // No se guarda directamente en la tabla
        public Producto Producto { get; set; }

        // IVA 15%
        [Ignore]
        public decimal IVA => Subtotal * 0.15m;

        // Total = Subtotal + IVA
        [Ignore]
        public decimal Total => Subtotal + IVA;
    }
}
