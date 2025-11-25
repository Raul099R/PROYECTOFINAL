using RR.Models;
using RR.Services;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RR.Views
{
    public partial class VenderPage : ContentPage
    {
        private readonly DatabaseService _databaseService = new DatabaseService();
        private readonly List<VentaDetalle> carrito = new();

        public VenderPage()
        {
            InitializeComponent();
            CargarDatos();
        }

        private async void CargarDatos()
        {
            var clientes = await _databaseService.GetAllClientes();
            var productos = await _databaseService.GetAllProductos();

            pickerCliente.ItemsSource = clientes;
            pickerCliente.ItemDisplayBinding = new Binding("Nombre");

            pickerProducto.ItemsSource = productos;
            pickerProducto.ItemDisplayBinding = new Binding("Nombre");
        }

        private void OnAgregarClicked(object sender, EventArgs e)
        {
            if (pickerProducto.SelectedItem is Producto producto && int.TryParse(txtCantidad.Text, out int cantidad))
            {
                if (cantidad <= 0)
                {
                    DisplayAlert("Error", "La cantidad debe ser mayor a 0.", "OK");
                    return;
                }

                var detalle = new VentaDetalle
                {
                    Producto = producto,
                    ProductoId = producto.Id,
                    Cantidad = cantidad,
                    PrecioUnitario = producto.Precio
                };

                carrito.Add(detalle);
                carritoView.ItemsSource = null;
                carritoView.ItemsSource = carrito;

                ActualizarTotal();
            }
        }

        private void ActualizarTotal()
        {
            decimal total = carrito.Sum(d => d.Subtotal);
            lblTotal.Text = $"Total: {total:C}";
        }

        private async void OnFinalizarClicked(object sender, EventArgs e)
        {
            if (pickerCliente.SelectedItem is not Cliente cliente)
            {
                await DisplayAlert("Error", "Seleccione un cliente.", "OK");
                return;
            }

            if (carrito.Count == 0)
            {
                await DisplayAlert("Error", "Agregue al menos un producto.", "OK");
                return;
            }

            var venta = new Venta
            {
                ClienteId = cliente.Id,
                Fecha = DateTime.Now,
                Total = carrito.Sum(d => d.Subtotal)
            };

            await _databaseService.AddVenta(venta, carrito);

            foreach (var detalle in carrito)
            {
                detalle.Producto.Cantidad -= detalle.Cantidad;
                if (detalle.Producto.Cantidad < 0)
                    detalle.Producto.Cantidad = 0;

                await _databaseService.UpdateProducto(detalle.Producto);
            }

            await DisplayAlert("Éxito", "Venta registrada correctamente y stock actualizado.", "OK");

            // Enviar correo en segundo plano
            if (!string.IsNullOrWhiteSpace(cliente.Correo))
            {
                _ = Task.Run(async () =>
                {
                    bool enviado = await EmailService.EnviarFacturaAsync(cliente.Correo, venta, carrito);
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        if (enviado)
                            await DisplayAlert("Correo enviado", $"Factura enviada a {cliente.Correo}", "OK");
                        else
                            await DisplayAlert("Error", "No se pudo enviar la factura. Verifique la contraseña de aplicación o la conexión.", "OK");
                    });
                });
            }

            carrito.Clear();
            carritoView.ItemsSource = null;
            lblTotal.Text = "Total: $0.00";

            CargarDatos();
            await Navigation.PopAsync();
        }
    }
}
