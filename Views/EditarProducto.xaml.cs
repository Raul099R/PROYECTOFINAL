using RR.Models;
using RR.Services;
using Microsoft.Maui.Controls;
using System;

namespace RR.Views;

public partial class EditarProducto : ContentPage
{
    private readonly Producto _producto;
    private readonly DatabaseService _databaseService;

    public EditarProducto(Producto producto)
    {
        InitializeComponent();
        _producto = producto;
        _databaseService = new DatabaseService();

        // Rellenar campos con datos existentes
        NombreEntry.Text = producto.Nombre;
        DescripcionEntry.Text = producto.Descripcion;
        CantidadEntry.Text = producto.Cantidad.ToString();
    }

    private async void BtnGuardar_Clicked(object sender, EventArgs e)
    {
        // Actualizar los valores del producto
        _producto.Nombre = NombreEntry.Text;
        _producto.Descripcion = DescripcionEntry.Text;
        _producto.Cantidad = int.TryParse(CantidadEntry.Text, out int cantidad) ? cantidad : 0;

        // Guardar en base de datos
        await _databaseService.UpdateProducto(_producto);

        await DisplayAlert("Éxito", "Producto actualizado", "OK");

        // Volver atrás en la navegación
        await Navigation.PopAsync();
    }
}
