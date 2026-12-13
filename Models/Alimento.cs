using System;
using System.Text.Json.Serialization;
using Avalonia.Collections;

namespace ErciBell.Models;

public class Alimento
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
    public Categoria Categoria { get; set; }
    public Menu Menu { get; set; }
    public AvaloniaList<string> UrlImagenes { get; set; }

    public Alimento()
    {
        
    }
    
    public Alimento(Guid id, string nombre, string descripcion, double precio, Categoria categoria, Menu menu, AvaloniaList<string> urlImagenes)
    {
        Id = id;
        Nombre = nombre;
        Descripcion = descripcion;
        Precio = precio;
        Categoria = categoria;
        Menu = menu;
        UrlImagenes = urlImagenes;
    }
    
    public Alimento(string nombre, string descripcion, double precio, Categoria categoria, Menu menu, AvaloniaList<string> urlImagenes)
    {
        Nombre = nombre;
        Descripcion = descripcion;
        Precio = precio;
        Categoria = categoria;
        Menu = menu;
        UrlImagenes = urlImagenes;
    }

    public override string ToString()
    {
        return Nombre;
    }
}