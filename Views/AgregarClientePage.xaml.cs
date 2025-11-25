    using RR.Models;
    namespace RR.Views;

    public partial class AgregarClientePage : ContentPage
    {
        public AgregarClientePage()
        {
            InitializeComponent();
        }

    private async void OnGuardarClienteClicked(object sender, EventArgs e)
    {
        var cliente = new Cliente
        {
            Nombre = txtNombre.Text,
            Correo = txtCorreo.Text,
            Telefono = txtTelefono.Text
        };

        // Guardar usando AddCliente
        await App.Database.AddCliente(cliente);

        await DisplayAlert("Éxito", "Cliente guardado correctamente", "OK");
        await Navigation.PopAsync(); // Regresa a la página anterior
    }

}