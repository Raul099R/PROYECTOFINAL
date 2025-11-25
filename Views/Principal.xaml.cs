using RR.Models;
using RR.Services;
using Microsoft.Maui.Media;
using System;
using System.IO;
using Microsoft.Maui.Controls;

namespace RR.Views
{
    public partial class Principal : ContentPage
    {
        private DatabaseService _databaseService;
        private string _photoPath;

        public Principal()
        {
            InitializeComponent();
            _databaseService = new DatabaseService();
        }

        // Tomar foto
        private async void OnTakePhotoClicked(object sender, EventArgs e)
        {
            try
            {
                var photo = await MediaPicker.CapturePhotoAsync();
                if (photo == null)
                    return;

                var newFile = Path.Combine(FileSystem.AppDataDirectory, photo.FileName);

                using (var stream = await photo.OpenReadAsync())
                using (var newStream = File.OpenWrite(newFile))
                    await stream.CopyToAsync(newStream);

                _photoPath = newFile;
                ProductoImage.Source = ImageSource.FromFile(_photoPath);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudo tomar la foto: {ex.Message}", "OK");
            }
        }

        // Guardar producto
        private async void OnSaveProductoClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NombreEntry.Text) ||
                string.IsNullOrWhiteSpace(DescripcionEntry.Text) ||
                string.IsNullOrEmpty(_photoPath) ||
                string.IsNullOrWhiteSpace(PrecioEntry.Text) ||
                string.IsNullOrWhiteSpace(CantidadEntry.Text))
            {
                await DisplayAlert("Error", "Por favor completa todos los campos y toma una foto.", "OK");
                return;
            }

            // Validar precio
            if (!decimal.TryParse(PrecioEntry.Text, out decimal precio))
            {
                await DisplayAlert("Error", "Ingresa un precio válido.", "OK");
                return;
            }

            // Validar cantidad
            if (!int.TryParse(CantidadEntry.Text, out int cantidad) || cantidad < 0)
            {
                await DisplayAlert("Error", "Ingresa una cantidad válida.", "OK");
                return;
            }

            var producto = new Producto
            {
                Nombre = NombreEntry.Text.Trim(),
                Descripcion = DescripcionEntry.Text.Trim(),
                FotoPath = _photoPath,
                Precio = precio,
                Cantidad = cantidad
            };

            await _databaseService.AddProducto(producto);
            await DisplayAlert("Éxito", "Producto guardado correctamente.", "OK");

            // Limpiar campos
            NombreEntry.Text = "";
            DescripcionEntry.Text = "";
            PrecioEntry.Text = "";
            CantidadEntry.Text = "";
            ProductoImage.Source = null;
            _photoPath = null;
        }

        // Ver lista de productos
        private async void BtnVerProductos_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Productos());
        }

        // Registrar venta
        private async void OnRegistrarVentaClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new VenderPage());
        }

        // Agregar cliente
        private async void BtnAgregarCliente_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AgregarClientePage());
        }
    }
}
