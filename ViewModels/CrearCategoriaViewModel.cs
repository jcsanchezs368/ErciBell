using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ControlAlmacen.Services;
using ErciBell.Models;
using ErciBell.Services;
using Material.Icons;

namespace ErciBell.ViewModels;

public partial class CrearCategoriaViewModel : ViewModelBase
{
    private NavigationService _navigationService;

    [ObservableProperty] private bool _correctoMostrar;
    [ObservableProperty] private bool _errorMostrar;
    [ObservableProperty] private string _errorMensaje = string.Empty;
    
    [ObservableProperty] private N8NService _n8nService;
    
    [ObservableProperty] private Categoria _nuevaCategoria = new();
    
    public CrearCategoriaViewModel(NavigationService navigationService)
    {
        Titulo = "Crear Categoria";
        Icono = MaterialIconKind.ClipboardList;
        _navigationService = navigationService;
        
        _n8nService = new N8NService();
        CorrectoMostrar = false;
        ErrorMostrar = false;
        _nuevaCategoria.Nombre = string.Empty;
    }

    [RelayCommand]
    public async void CrearCategoria()
    {
        if (NuevaCategoria.EsVegano != null && NuevaCategoria.TieneGluten != null &&
            NuevaCategoria.Nombre != string.Empty)
        {
            await N8nService.InsertarCategoría(NuevaCategoria);
            CorrectoMostrar = true;
            ErrorMostrar = false;
            ErrorMensaje = string.Empty;
            
        }
        else
        {
            ErrorMensaje = "ERROR. Faltan los campos: ";
            if (NuevaCategoria.Nombre == string.Empty)
            {
                ErrorMensaje += "Nombre |";
            }

            if (NuevaCategoria.TieneGluten == null)
            {
                ErrorMensaje += "TieneGluten |";
            }

            if (NuevaCategoria.EsVegano == null)
            {
                ErrorMensaje += "EsVegano |";
            }
            ErrorMostrar = true;
            CorrectoMostrar = false;
        }
        
    }
    
    [RelayCommand]
    private void NavegarInicio()
    {
        _navigationService.Navegar("Inicio");
    }
}