using RR.Models;
using RR.Services;
using Microsoft.Maui.Controls;

namespace RR.Views;

public partial class Productos : ContentPage
{
    private readonly DatabaseService _databaseService;
    private Producto productoSeleccionado;

    public Productos()
    {
        InitializeComponent();
        _databaseService = new DatabaseService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var productos = await _databaseService.GetAllProductos();
        ProductosCollectionView.ItemsSource = productos;

        BotonesAccionLayout.IsVisible = false;
        productoSeleccionado = null;
        ProductosCollectionView.SelectedItem = null;
    }

    private void OnProductoSeleccionado(object sender, SelectionChangedEventArgs e)
    {
        productoSeleccionado = e.CurrentSelection.FirstOrDefault() as Producto;
        BotonesAccionLayout.IsVisible = productoSeleccionado != null;
    }

    private async void BtnEditar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (productoSeleccionado == null)
                return;

            await Navigation.PushAsync(new EditarProducto(productoSeleccionado));
            LimpiarSeleccion();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Ocurrió un error: {ex.Message}", "OK");
            System.Diagnostics.Debug.WriteLine($"Error al editar producto: {ex}");
        }
    }

    private async void BtnBorrar_Clicked(object sender, EventArgs e)
    {
        if (productoSeleccionado == null)
            return;

        bool confirm = await DisplayAlert("Confirmar", $"¿Eliminar producto {productoSeleccionado.Nombre}?", "Sí", "No");
        if (confirm)
        {
            await _databaseService.DeleteProducto(productoSeleccionado);
            var productos = await _databaseService.GetAllProductos();
            ProductosCollectionView.ItemsSource = productos;
            await DisplayAlert("Éxito", "Producto eliminado.", "OK");
        }
        LimpiarSeleccion();
    }

    private void BtnCancelar_Clicked(object sender, EventArgs e)
    {
        LimpiarSeleccion();
    }

    private void LimpiarSeleccion()
    {
        productoSeleccionado = null;
        ProductosCollectionView.SelectedItem = null;
        BotonesAccionLayout.IsVisible = false;
    }
}
