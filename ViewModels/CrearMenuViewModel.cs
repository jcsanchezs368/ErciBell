using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ControlAlmacen.Services;
using ErciBell.Models;
using Material.Icons;

namespace ErciBell.ViewModels;

public partial class CrearMenuViewModel : ViewModelBase
{
    private NavigationService _navigationService;

    [ObservableProperty] private Menu _menuCreado = new();
    
    public CrearMenuViewModel(NavigationService navigationService)
    {
        Titulo = "Crear Menu";
        Icono = MaterialIconKind.Book;
        _navigationService = navigationService;
    }

    [RelayCommand]
    public void CrearMenu()
    {
        //n8nService.insertarMenu(MenuCreado);
    }
}