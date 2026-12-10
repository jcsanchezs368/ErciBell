using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ControlAlmacen.Services;
using ErciBell.Models;
using Material.Icons;

namespace ErciBell.ViewModels;

public partial class CrearAlimentoViewModel : ViewModelBase
{
    private NavigationService _navigationService;
    [ObservableProperty] private Alimento _nuevoAlimento;
    
    public CrearAlimentoViewModel(NavigationService navigationService)
    {
        Titulo = "Crear Alimento";
        Icono = MaterialIconKind.FoodTakeoutBox;
        _navigationService = navigationService;
    }

    [RelayCommand]
    public void CrearAlimento()
    {
        //n8nService.crearAlimento(NuevoAlimento)
    }
}