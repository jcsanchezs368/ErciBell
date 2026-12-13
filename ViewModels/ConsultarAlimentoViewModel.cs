using System;
using System.Threading.Tasks;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ControlAlmacen.Services;
using DialogHostAvalonia;
using ErciBell.Dialogs;
using ErciBell.Models;
using ErciBell.Services;
using Material.Icons;

namespace ErciBell.ViewModels;

public partial class ConsultarAlimentoViewModel : ViewModelBase
{
    [ObservableProperty] private Alimento _alimentoSeleccionado;
    [ObservableProperty] private string _imagenSeleccionada;
    private NavigationService _navigationService;
    [ObservableProperty] private AvaloniaList<Alimento> _listaAlimentos = new();
    [ObservableProperty] private AvaloniaList<Categoria> _listaCategorias = new();
    [ObservableProperty] private AvaloniaList<Menu> _listaMenus = new();
    [ObservableProperty] private int _indiceImagen = 0;
    [ObservableProperty] private bool _mostrarIconoImagenes = true;
    private N8NService _n8nService;

    public ConsultarAlimentoViewModel(NavigationService navigationService, N8NService n8nService)
    {
        Titulo = "Consultar Alimentos";
        Icono = MaterialIconKind.Food;
        _navigationService = navigationService;
        _n8nService = n8nService;
    }

    [RelayCommand]
    public async Task CargarAlimentos()
    {
        ListaAlimentos = await _n8nService.ObtenerAlimentos();

        await CargarCategorias();
        await CargarMenus();

        foreach (Alimento alimento in ListaAlimentos)
        {
            foreach (Categoria categoria in ListaCategorias)
            {
                if (alimento.IdCategoria == categoria.Id)
                {
                    alimento.Categoria = categoria;
                    break;
                }
            }

            foreach (Menu menu in ListaMenus)
            {
                if (alimento.IdMenu == menu.Id)
                {
                    alimento.Menu = menu;
                    break;
                }
            }
        }
    }
    
    [RelayCommand]
    public async Task CargarCategorias()
    {
        ListaCategorias = await _n8nService.ObtenerCategorias();
    }
    
    [RelayCommand]
    public async Task CargarMenus()
    {
        ListaMenus = await _n8nService.ObtenerMenus();
    }
    
    
    [RelayCommand]
    public void AbrirEditarAlimentoDialog()
    {
        if (AlimentoSeleccionado == null)
        {
            return;
        }
        if (AlimentoSeleccionado.UrlImagenes != null && AlimentoSeleccionado.UrlImagenes.Count > 0)
        {
            MostrarIconoImagenes = false;
        }
        else
        {
            MostrarIconoImagenes = true;
        }
        DialogHost.Show(new EditarAlimentoDialog(), "EditarAlimentoDialog" );
    }
    
    [RelayCommand]
    private void SiguienteImagen()
    {
        if (AlimentoSeleccionado.UrlImagenes != null && IndiceImagen < AlimentoSeleccionado.UrlImagenes.Count - 1)
            IndiceImagen++;
    }

    [RelayCommand]
    private void ImagenAnterior()
    {
        if (AlimentoSeleccionado.UrlImagenes != null && IndiceImagen > 0)
            IndiceImagen--;
    }

    [RelayCommand]
    private async void EditarAlimento()
    {
        AlimentoSeleccionado.IdMenu = AlimentoSeleccionado.Menu.Id;
        AlimentoSeleccionado.IdCategoria = AlimentoSeleccionado.Categoria.Id;
        await _n8nService.EditarAlimento(AlimentoSeleccionado);
    }
}