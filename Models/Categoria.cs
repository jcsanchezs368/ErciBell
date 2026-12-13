using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ErciBell.Models;

public class Categoria
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    [JsonPropertyName("tiene_gluten")]
    public bool TieneGluten { get; set; }
    [JsonPropertyName("es_vegano")]
    public bool EsVegano { get; set; }

    public Categoria()
    {
        
    }

    public override string ToString()
    {
        return Nombre;
    }
}