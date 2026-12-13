using System;
using System.Text.Json.Serialization;
using Avalonia.Collections;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ErciBell.Models;

public partial class Alimento : ObservableObject
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    public string Nombre { get; set; }
    public string Descripcion { get; set; }
    public double Precio { get; set; }
    [JsonPropertyName("id_categoria")]
    public int IdCategoria { get; set; }
    [JsonPropertyName("id_menu")]
    public int IdMenu { get; set; }

    [ObservableProperty] public Categoria _categoria;
    [ObservableProperty] public Menu _menu;
    public AvaloniaList<string> UrlImagenes { get; set; }
    [ObservableProperty] public Bitmap _imagen;
    public Alimento()
    {
        
    }
    
}