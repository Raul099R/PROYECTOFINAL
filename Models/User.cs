using SQLite;

namespace RR.Models
{
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Nombre { get; set; }

        [MaxLength(100)]
        public string Correo { get; set; }

        [MaxLength(100)]
        public string Contraseña { get; set; }
    }
}
