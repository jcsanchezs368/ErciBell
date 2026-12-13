using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ControlAlmacen.Services;
using ErciBell.Models;
using ErciBell.Services;
using Material.Icons;

namespace ErciBell.ViewModels;

public partial class CrearMenuViewModel : ViewModelBase
{
    private NavigationService _navigationService;
    
    [ObservableProperty] private bool _correctoMostrar;
    [ObservableProperty] private bool _errorMostrar;
    [ObservableProperty] private string _errorMensaje = string.Empty;
    
    [ObservableProperty] private N8NService _n8nService;

    [ObservableProperty] private Menu _nuevoMenu = new();
    
    public CrearMenuViewModel(NavigationService navigationService)
    {
        Titulo = "Crear Menu";
        Icono = MaterialIconKind.Book;
        _navigationService = navigationService;
        
        _n8nService = new N8NService();
        CorrectoMostrar = false;
        ErrorMostrar = false;
        NuevoMenu.Nombre = string.Empty;
    }

    [RelayCommand]
    public async void CrearMenu()
    {
        if (NuevoMenu.Disponible != null && NuevoMenu.Nombre != string.Empty)
        {
            await N8nService.InsertarMenu(NuevoMenu);
            CorrectoMostrar = true;
            ErrorMostrar = false;
            ErrorMensaje = string.Empty;
            
        }
        else
        {
            ErrorMensaje = "ERROR. Faltan los campos: ";
            if (NuevoMenu.Nombre == string.Empty)
            {
                ErrorMensaje += "Nombre |";
            }

            if (NuevoMenu.Disponible == null)
            {
                ErrorMensaje += "Disponible |";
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