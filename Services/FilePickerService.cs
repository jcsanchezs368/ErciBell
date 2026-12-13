using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;

namespace ErciBell.Services;

public class FilePickerService
{
    public async Task<IStorageFile> SeleccionaImagen()
    {
        var ventana = App.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes
            .IClassicDesktopStyleApplicationLifetime;
        var window = ventana?.MainWindow;
        if (window == null)
        {
            return null;
        }
        var archivos = await window.StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Seleccionar Imagen",
                AllowMultiple =  false,
                FileTypeFilter = [ new FilePickerFileType("Imágenes")
                {
                    Patterns = ["*.jpg", "*.jpeg", "*.png", "*.webp"]
                } ]
            });
        return archivos.FirstOrDefault();
    }
    
    public async Task<IReadOnlyList<IStorageFile>> SeleccionaImagenes()
    {
        var ventana = App.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes
            .IClassicDesktopStyleApplicationLifetime;
        var window = ventana?.MainWindow;

        if (window == null)
        {
            return [];
        }

        var archivos = await window.StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Seleccionar Imágenes",
                AllowMultiple = true,
                FileTypeFilter = [new FilePickerFileType("Imágenes")
                {
                    Patterns = ["*.jpg", "*.jpeg", "*.png", "*.webp"]
                }]
            });

        return archivos;
    }
}