using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ControlAlmacen.Services;
using ErciBell.Models;
using Material.Icons;

namespace ErciBell.ViewModels;

public partial class CrearCategoriaViewModel : ViewModelBase
{
    private NavigationService _navigationService;
    
    [ObservableProperty] private Categoria _nuevaCategoria;
    
    public CrearCategoriaViewModel(NavigationService navigationService)
    {
        Titulo = "Crear Categoria";
        Icono = MaterialIconKind.ClipboardList;
        _navigationService = navigationService;
    }

    [RelayCommand]
    public void CrearCategoria()
    {
        // n8nService.crearCategoria(NuevaCategoria);
    }
}