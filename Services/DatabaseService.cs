using SQLite;
using RR.Models;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace RR.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        // 🔹 Inicializa la base de datos
        public async Task Init()
        {
            if (_database != null)
                return;

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "app.db");
            _database = new SQLiteAsyncConnection(dbPath);

            // Crear tablas si no existen
            await _database.CreateTableAsync<TokenRestablecimiento>();
            await _database.CreateTableAsync<User>();
            await _database.CreateTableAsync<Producto>();
            await _database.CreateTableAsync<Cliente>();
            await _database.CreateTableAsync<Venta>();
            await _database.CreateTableAsync<VentaDetalle>();
        }

        // ==========================
        // 🔸 MÉTODOS PARA USUARIOS
        // ==========================
        public async Task<int> AddUser(User user)
        {
            await Init();
            return await _database.InsertAsync(user);
        }

        public async Task<User> GetUserByEmailAndPassword(string correo, string contraseña)
        {
            await Init();
            return await _database.Table<User>()
                                  .Where(u => u.Correo == correo && u.Contraseña == contraseña)
                                  .FirstOrDefaultAsync();
        }

        public async Task<User> GetUsuarioByCorreo(string correo)
        {
            await Init();
            return await _database.Table<User>()
                                  .Where(u => u.Correo.ToLower() == correo.ToLower())
                                  .FirstOrDefaultAsync();
        }

        public async Task<List<User>> GetAllUsers()
        {
            await Init();
            return await _database.Table<User>().ToListAsync();
        }

        // Guardar token de restablecimiento
        public async Task<int> GuardarTokenRestablecimiento(int userId, string token)
        {
            await Init();
            var tokenRest = new TokenRestablecimiento
            {
                UserId = userId,
                Token = token,
                FechaExpiracion = DateTime.Now.AddHours(1)
            };
            return await _database.InsertAsync(tokenRest);
        }

        // Validar token
        public async Task<TokenRestablecimiento> ValidarToken(string token)
        {
            await Init();
            return await _database.Table<TokenRestablecimiento>()
                                  .Where(t => t.Token == token && t.FechaExpiracion > DateTime.Now)
                                  .FirstOrDefaultAsync();
        }

        // Cambiar contraseña
        public async Task<int> CambiarClave(int userId, string nuevaClave)
        {
            await Init();
            var usuario = await _database.Table<User>()
                                         .Where(u => u.Id == userId)
                                         .FirstOrDefaultAsync();

            if (usuario != null)
            {
                usuario.Contraseña = nuevaClave;
                return await _database.UpdateAsync(usuario);
            }
            return 0;
        }

        // ==========================
        // 🔸 MÉTODOS PARA PRODUCTOS
        // ==========================
        public async Task<int> AddProducto(Producto producto)
        {
            await Init();
            return await _database.InsertAsync(producto);
        }

        public async Task<List<Producto>> GetAllProductos()
        {
            await Init();
            return await _database.Table<Producto>().ToListAsync();
        }

        public async Task<int> UpdateProducto(Producto producto)
        {
            await Init();
            return await _database.UpdateAsync(producto);
        }

        public async Task<int> DeleteProducto(Producto producto)
        {
            await Init();
            return await _database.DeleteAsync(producto);
        }

        // ==========================
        // 🔸 MÉTODOS PARA CLIENTES
        // ==========================
        public async Task<int> AddCliente(Cliente cliente)
        {
            await Init();
            return await _database.InsertAsync(cliente);
        }

        public async Task<List<Cliente>> GetAllClientes()
        {
            await Init();
            return await _database.Table<Cliente>().ToListAsync();
        }

        public async Task<int> UpdateCliente(Cliente cliente)
        {
            await Init();
            return await _database.UpdateAsync(cliente);
        }

        public async Task<int> DeleteCliente(Cliente cliente)
        {
            await Init();
            return await _database.DeleteAsync(cliente);
        }

        // ==========================
        // 🔸 MÉTODOS PARA VENTAS
        // ==========================
        public async Task<int> AddVenta(Venta venta, List<VentaDetalle> detalles)
        {
            await Init();
            await _database.InsertAsync(venta);

            foreach (var d in detalles)
            {
                d.VentaId = venta.Id;
                await _database.InsertAsync(d);
            }

            return venta.Id;
        }

        public async Task<List<Venta>> GetAllVentas()
        {
            await Init();
            return await _database.Table<Venta>().ToListAsync();
        }
    }
}
