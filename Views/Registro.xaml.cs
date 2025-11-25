using RR.Models;
using RR.Services;

namespace RR.Views
{
    public partial class Registro : ContentPage
    {
        private DatabaseService _databaseService;

        public Registro()
        {
            InitializeComponent();
            _databaseService = new DatabaseService();
        }

        private async void OnRegistrarClicked(object sender, EventArgs e)
        {
            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(NombreEntry.Text) ||
                string.IsNullOrWhiteSpace(CorreoEntry.Text) ||
                string.IsNullOrWhiteSpace(ContraseñaEntry.Text))
            {
                await DisplayAlert("Error", "Por favor completa todos los campos", "OK");
                return;
            }

            // Crear usuario nuevo
            var nuevoUsuario = new User
            {
                Nombre = NombreEntry.Text.Trim(),
                Correo = CorreoEntry.Text.Trim(),
                Contraseña = ContraseñaEntry.Text.Trim()
            };

            // Guardar en SQLite
            await _databaseService.AddUser(nuevoUsuario);

            await DisplayAlert("Éxito", "Usuario registrado correctamente", "OK");

            // Limpiar campos
            NombreEntry.Text = "";
            CorreoEntry.Text = "";
            ContraseñaEntry.Text = "";

            // Regresar a pantalla anterior (login)
            await Navigation.PopAsync();
        }
    }
}
