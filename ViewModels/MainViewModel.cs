using CommunityToolkit.Mvvm.ComponentModel;
using ControlAlmacen.Services;
using ErciBell.Services;

namespace ErciBell.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public NavigationService NavigationService { get; set; } = new NavigationService();
    public N8NService N8NService { get; set; } = new N8NService();

    public MainViewModel()
    {
        NavigationService.ListaVistas.Add(new BienvenidaViewModel(NavigationService));
        NavigationService.ListaVistas.Add(new ConsultarAlimentoViewModel(NavigationService, N8NService));
        NavigationService.ListaVistas.Add(new CrearCategoriaViewModel(NavigationService));
        NavigationService.ListaVistas.Add(new CrearMenuViewModel(NavigationService));
        NavigationService.ListaVistas.Add(new CrearAlimentoViewModel(NavigationService));
        NavigationService.Navegar("Inicio");
    }
}