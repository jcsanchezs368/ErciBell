using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ControlAlmacen.Services;
using Material.Icons;

namespace ErciBell.ViewModels;

public partial class BienvenidaViewModel : ViewModelBase
{
    [ObservableProperty] private NavigationService _navigationService;
    
    public BienvenidaViewModel(NavigationService navigationService)
    {
        Titulo = "Inicio";
        Icono = MaterialIconKind.Home;
        _navigationService = navigationService;
    }

    [RelayCommand]
    public void Navegar(string pagina)
    {
        NavigationService.Navegar(pagina);
    }
}