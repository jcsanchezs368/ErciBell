using ControlAlmacen.Services;
using ErciBell.Services;
using Material.Icons;

namespace ErciBell.ViewModels;

public class CrearMenuViewModel : ViewModelBase
{
    private NavigationService _navigationService;
    private N8NService _n8nService;
    
    public CrearMenuViewModel(NavigationService navigationService, N8NService n8nService)
    {
        Titulo = "Crear Menu";
        Icono = MaterialIconKind.Book;
        _navigationService = navigationService;
        _n8nService = n8nService;
    }
}