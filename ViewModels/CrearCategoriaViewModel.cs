using ControlAlmacen.Services;
using ErciBell.Services;
using Material.Icons;

namespace ErciBell.ViewModels;

public class CrearCategoriaViewModel : ViewModelBase
{
    private NavigationService _navigationService;
    private N8NService _n8nService;
    
    public CrearCategoriaViewModel(NavigationService navigationService, N8NService n8nService)
    {
        Titulo = "Crear Categoria";
        Icono = MaterialIconKind.ClipboardList;
        _navigationService = navigationService;
        _n8nService = n8nService;
    }
}