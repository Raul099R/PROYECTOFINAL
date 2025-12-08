using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using System;

namespace RR.Models
{
    public class TokenRestablecimiento
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int UserId { get; set; }          // Id del usuario
        public string Token { get; set; }        // Código de restablecimiento
        public DateTime FechaExpiracion { get; set; } // Expira en 1 hora
    }
}
