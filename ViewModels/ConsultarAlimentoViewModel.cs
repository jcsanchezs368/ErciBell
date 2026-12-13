using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Collections;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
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

    [ObservableProperty] private int _indiceImagenesSubir = 0;
    [ObservableProperty] private IReadOnlyList<IStorageFile> _listaArchivosSubir;
    [ObservableProperty] private AvaloniaList<Bitmap> _listaImagenesSubir = new();
    [ObservableProperty] private AvaloniaList<Bitmap> _listaImagenesAlimento = new();
    [ObservableProperty] private bool _mostrarIconoImagenesSubir = true;
    
    [ObservableProperty] private bool _correctoMostrar;
    [ObservableProperty] private bool _errorMostrar;
    [ObservableProperty] private string _errorMensaje = string.Empty;
    
    private FilePickerService _filePickerService = new();
    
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
            
            alimento.UrlImagenes = await _n8nService.ObtenerListaImagenes(alimento.Id);
            
        }

        await CargarImagenes();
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
    
    public async Task CargarImagenes()
    {
        var tareas = ListaAlimentos.Select(async alimento =>
        {
            alimento.Imagen = await _n8nService.ObtenerImagenDefault(alimento.Id);
        });

        await Task.WhenAll(tareas);
    }
    
    public async Task ObtenerImagenesAlimento(Guid uidalimento)
    {
        ListaImagenesAlimento = [];
        AlimentoSeleccionado.UrlImagenes = await _n8nService.ObtenerListaImagenes(AlimentoSeleccionado.Id);
        IndiceImagenesSubir = 0;
        IndiceImagen = 0;
        
        
        if (AlimentoSeleccionado.UrlImagenes == null || AlimentoSeleccionado.UrlImagenes.Count == 0)
        {
            return;
        }
        MostrarIconoImagenes = false;
        foreach (string url  in AlimentoSeleccionado.UrlImagenes)
        {
            ListaImagenesAlimento.Add(await _n8nService.ObtenerImagen(url, AlimentoSeleccionado.Id));
        }

        
    }
    
    
    [RelayCommand]
    public async Task AbrirEditarAlimentoDialog()
    {
        if (AlimentoSeleccionado == null)
        {
            return;
        }
        if (AlimentoSeleccionado.UrlImagenes != null && AlimentoSeleccionado.UrlImagenes.Count > 0)
        {
            MostrarIconoImagenes = false;
            await ObtenerImagenesAlimento(AlimentoSeleccionado.Id);
        }
        else
        {
            MostrarIconoImagenes = true;
        }
        DialogHost.Show(new EditarAlimentoDialog(), "EditarAlimentoDialog" );
    }

    [RelayCommand]
    public async Task CerrarEditarAlimentoDialog()
    {
        DialogHost.Close("EditarAlimentoDialog");
        AlimentoSeleccionado = null;
        ListaImagenesSubir = [];
        ListaArchivosSubir = [];
        ListaImagenesAlimento = [];
        MostrarIconoImagenes = true;
        MostrarIconoImagenesSubir = true;
        IndiceImagenesSubir = 0;
        IndiceImagen = 0;
        ErrorMensaje = string.Empty;
        CorrectoMostrar = false;
        await CargarAlimentos();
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
    private async Task EliminarImagen()
    {
        if (ListaImagenesAlimento == null || ListaImagenesAlimento.Count == 0)
        {
            return;
        }
        string urlImagen = AlimentoSeleccionado.UrlImagenes[IndiceImagen];

        var uri = new Uri(urlImagen);

        var parametros = uri.Query.TrimStart('?').Split('&');

        string nombre = Uri.UnescapeDataString(
            parametros.First(p => p.StartsWith("nombre=")).Split('=', 2)[1]
        );
        
        Console.WriteLine("SE ELIMINARÁ LA IMAGEN CON NOMBRE: " + nombre);
        await _n8nService.EliminarImagen(AlimentoSeleccionado.Id, nombre);
        ListaImagenesAlimento[IndiceImagen].Dispose();
        AlimentoSeleccionado.UrlImagenes.RemoveAt(IndiceImagen);
        ListaImagenesAlimento.RemoveAt(IndiceImagen);
        
        if (ListaImagenesAlimento == null || ListaImagenesAlimento.Count == 0)
        {
            MostrarIconoImagenes = true;
        }
        

    }
    
    [RelayCommand]
    private async Task EditarAlimento()
    {
        AlimentoSeleccionado.IdMenu = AlimentoSeleccionado.Menu.Id;
        AlimentoSeleccionado.IdCategoria = AlimentoSeleccionado.Categoria.Id;

        if (AlimentoSeleccionado.Nombre != string.Empty && AlimentoSeleccionado.Descripcion != string.Empty &&
            AlimentoSeleccionado.Precio > 0
            && AlimentoSeleccionado.Menu != null && AlimentoSeleccionado.Categoria != null)
        {
            
            await _n8nService.EditarAlimento(AlimentoSeleccionado);
            CorrectoMostrar = true;
            ErrorMostrar = false;
            ErrorMensaje = string.Empty;
        }else
        {
            ErrorMensaje = "ERROR. Campos incorrectos: ";
            if (AlimentoSeleccionado.Nombre == string.Empty)
            {
                ErrorMensaje += "Nombre |";
            }

            if (AlimentoSeleccionado.Descripcion == string.Empty)
            {
                ErrorMensaje += "Descripción |";
            }
            
            if (AlimentoSeleccionado.Precio <= 0)
            {
                ErrorMensaje += "Precio |";
            }
            
            if (AlimentoSeleccionado.Menu == null)
            {
                ErrorMensaje += "Menú |";
            }
            
            if (AlimentoSeleccionado.Categoria == null)
            {
                ErrorMensaje += "Categoría |";
            }
            
            ErrorMostrar = true;
            CorrectoMostrar = false;
        }
        
        
        
    }

    [RelayCommand]
    public async Task SubirImagenes()
    {
        if (ListaArchivosSubir == null || ListaArchivosSubir.Count == 0)
        {
            return;
        }
        Console.WriteLine("IMAGENES A SUBIR A DROPBOX: " + ListaArchivosSubir.Count);
        await _n8nService.EnviarImagenes(ListaArchivosSubir, AlimentoSeleccionado.Id);

        ListaArchivosSubir = [];
        ListaImagenesSubir = [];
        IndiceImagenesSubir = 0;
        IndiceImagen = 0;
        MostrarIconoImagenesSubir = true;
        await ObtenerImagenesAlimento(AlimentoSeleccionado.Id);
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
    private async Task EliminarAlimento()
    {
        await _n8nService.EliminarAlimento(AlimentoSeleccionado.Id);
        await CerrarEditarAlimentoDialog();
    }

    [RelayCommand]
    private void NavegarInicio()
    {
        _navigationService.Navegar("Inicio");
    }
    
}