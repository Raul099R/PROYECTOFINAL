using RR.Views;
using RR.Services;

namespace RR.Views
{
    public partial class LoginView : ContentPage
    {
        private DatabaseService _databaseService;

        public LoginView()
        {
            InitializeComponent();
            _databaseService = App.Database;
        }

        private async void BtnIniciarSesion_Clicked(object sender, EventArgs e)
        {
            string correo = CorreoEntry.Text?.Trim();
            string clave = ClaveEntry.Text?.Trim();

            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(clave))
            {
                await DisplayAlert("Error", "Por favor completa ambos campos", "OK");
                return;
            }

            var usuario = await _databaseService.GetUserByEmailAndPassword(correo, clave);

            if (usuario != null)
            {
                await DisplayAlert("Bienvenido", $"Hola {usuario.Nombre}", "OK");
                await Navigation.PushAsync(new Principal());
            }
            else
            {
                await DisplayAlert("Error", "Usuario o contraseña incorrectos", "OK");
            }
        }
        private async void OnOlvideContrasenaTapped(object sender, EventArgs e)
        {
            string correo = await DisplayPromptAsync("Restablecer contraseña", "Ingrese su correo electrónico:");

            if (string.IsNullOrWhiteSpace(correo))
                return;

            var usuario = await _databaseService.GetUsuarioByCorreo(correo);

            if (usuario == null)
            {
                await DisplayAlert("Error", "No existe un usuario con ese correo.", "OK");
                return;
            }

            string token = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 8);
            await _databaseService.GuardarTokenRestablecimiento(usuario.Id, token);

            bool enviado = await EmailService.EnviarCorreoRestablecimientoAsync(usuario.Correo, token);


            if (enviado)
                await DisplayAlert("Éxito", "Se ha enviado un correo con instrucciones para restablecer su contraseña.", "OK");
            else
                await DisplayAlert("Error", "No se pudo enviar el correo. Verifique la conexión.", "OK");
        }


        private async void BtnRegistrarse_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Registro());
        }
    }
}
