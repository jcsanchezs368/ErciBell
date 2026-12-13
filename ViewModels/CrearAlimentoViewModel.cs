using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Collections;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ControlAlmacen.Services;
using ErciBell.Models;
using ErciBell.Services;
using Material.Icons;

namespace ErciBell.ViewModels;

public partial class CrearAlimentoViewModel : ViewModelBase
{
    private NavigationService _navigationService;
    
    [ObservableProperty] private Alimento _nuevoAlimento = new();
    
    [ObservableProperty] private N8NService _n8nService;
    [ObservableProperty] private bool _correctoMostrar;
    [ObservableProperty] private bool _errorMostrar;
    [ObservableProperty] private string _errorMensaje = string.Empty;
    
    [ObservableProperty] private AvaloniaList<Categoria> _listaCategorias = new();
    [ObservableProperty] private AvaloniaList<Menu> _listaMenus = new();
    
    
    private FilePickerService _filePickerService = new();
    [ObservableProperty] private int _indiceImagenesSubir = 0;
    [ObservableProperty] private IReadOnlyList<IStorageFile> _listaArchivosSubir;
    [ObservableProperty] private AvaloniaList<Bitmap> _listaImagenesSubir = new();
    [ObservableProperty] private bool _mostrarIconoImagenesSubir = true;
    
    
    [ObservableProperty] private Bitmap _imagenSeleccionada;

    [RelayCommand] private async Task SeleccionarImagen() { /* StorageProvider.OpenFilePickerAsync */ }
    
    public CrearAlimentoViewModel(NavigationService navigationService)
    {
        Titulo = "Crear Alimento";
        Icono = MaterialIconKind.FoodTakeoutBox;
        _navigationService = navigationService;
        
        _n8nService  = new N8NService();
        CorrectoMostrar = false;
        ErrorMostrar = false;
        NuevoAlimento.Nombre = string.Empty;
        NuevoAlimento.Descripcion = string.Empty;
    }

    [RelayCommand]
    private async Task ObtenerCombobox()
    {
        ListaCategorias = await N8nService.ObtenerCategorias();
        ListaMenus = await N8nService.ObtenerMenus();
    }

    [RelayCommand]
    public async void CrearAlimento()
    {
        if (NuevoAlimento.Nombre != string.Empty && NuevoAlimento.Descripcion != string.Empty && NuevoAlimento.Precio > 0
            && NuevoAlimento.Menu != null && NuevoAlimento.Categoria != null)
        {
            NuevoAlimento.IdMenu = NuevoAlimento.Menu.Id;
            NuevoAlimento.IdCategoria = NuevoAlimento.Categoria.Id;
            Guid uidalimento = await N8nService.InsertarAlimento(NuevoAlimento);
            
            if (uidalimento != null && ListaArchivosSubir != null && ListaArchivosSubir.Count > 0)
            {
                _n8nService.EnviarImagenes(ListaArchivosSubir, uidalimento);
                CorrectoMostrar = true;
                ErrorMostrar = false;
                ErrorMensaje = string.Empty;
            }
            

            
        }
        else
        {
            ErrorMensaje = "ERROR. Campos incorrectos: ";
            if (NuevoAlimento.Nombre == string.Empty)
            {
                ErrorMensaje += "Nombre |";
            }

            if (NuevoAlimento.Descripcion == string.Empty)
            {
                ErrorMensaje += "Descripción |";
            }
            
            if (NuevoAlimento.Precio <= 0)
            {
                ErrorMensaje += "Precio |";
            }
            
            if (NuevoAlimento.Menu == null)
            {
                ErrorMensaje += "Menú |";
            }
            
            if (NuevoAlimento.Categoria == null)
            {
                ErrorMensaje += "Categoría |";
            }
            
            

            ErrorMostrar = true;
            CorrectoMostrar = false;
        }
    }
    
    
    
    [RelayCommand]
    private async Task SeleccionarImagenes()
    {
        ListaArchivosSubir = [];
        ListaImagenesSubir = [];
        IndiceImagenesSubir = 0;
        var archivos = await _filePickerService.SeleccionaImagenes();
        ListaArchivosSubir = archivos;
        Console.WriteLine("Número de archivos: " + archivos.Count);
        foreach (var archivo in archivos)
        {
            await using var stream = await archivo.OpenReadAsync();
            ListaImagenesSubir.Add(new Bitmap(stream));
        }
        
        if (ListaImagenesSubir != null && ListaImagenesSubir.Count > 0)
        {
            MostrarIconoImagenesSubir = false;
        }
        
    }
    
    [RelayCommand]
    private void SiguienteImagenSubir()
    {
        if (ListaImagenesSubir != null && IndiceImagenesSubir < ListaImagenesSubir.Count -1)
            IndiceImagenesSubir++;
    }

    [RelayCommand]
    private void ImagenAnteriorSubir()
    {
        if (ListaImagenesSubir != null && IndiceImagenesSubir > 0)
            IndiceImagenesSubir--;
    }
    
    [RelayCommand]
    private void NavegarInicio()
    {
        _navigationService.Navegar("Inicio");
    }
}