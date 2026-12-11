using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Collections;
using Avalonia.Media.Imaging;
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
    
    private ObservableCollection<string> Categorias { get; } = new();
    private ObservableCollection<string> Menus { get; } = new();

    [ObservableProperty] private string? _categoriaSeleccionada;
    [ObservableProperty] private string? _menuSeleccionado;
    [ObservableProperty] private Bitmap? _imagenSeleccionada;

    [RelayCommand] private async Task SeleccionarImagen() { /* StorageProvider.OpenFilePickerAsync */ }
    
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