using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Collections;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using ErciBell.Models;

namespace ErciBell.Services;

public class N8NService
{
    //private HttpClient cliente = new ();
    private string url = "http://192.168.29.12:11086/webhook";

    public async Task<AvaloniaList<Alimento>> ObtenerAlimentos()
    {
        using HttpClient cliente = new();
        return await cliente.GetFromJsonAsync<AvaloniaList<Alimento>>(url + "/alimento/consultar");
    }
    
    public async Task<AvaloniaList<Categoria>> ObtenerCategorias()
    {
        using HttpClient cliente = new();
        return await cliente.GetFromJsonAsync<AvaloniaList<Categoria>>(url + "/categoria/consultar");
    }
    
    public async Task<AvaloniaList<Menu>> ObtenerMenus()
    {
        using HttpClient cliente = new();
        return await cliente.GetFromJsonAsync<AvaloniaList<Menu>>(url + "/menu/consultar");
    }
    
    public async Task EditarAlimento(Alimento alimento)
    {
        using HttpClient cliente = new();
        var respuesta = await cliente.PatchAsJsonAsync(url+"/alimento/editar", alimento);
        respuesta.EnsureSuccessStatusCode();
        var json = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
       
    }
    
    public async Task EliminarAlimento(Guid uidalimento)
    {
        using HttpClient cliente = new();
        var respuesta = await cliente.DeleteAsync(url+"/alimento/eliminar?uidalimento=" + uidalimento);
    }

    public async Task EditarAlimento(Guid uidalimento)
    {
        using HttpClient cliente = new();
        var respuesta = await cliente.DeleteAsync(url+"/alimento/editar?uidalimento=" + uidalimento);
        
       
    }
    
    public async Task<Guid> InsertarAlimento(Alimento alimento)
    {
        using HttpClient cliente = new();
        var respuesta = await cliente.PostAsJsonAsync(url+"/alimento/insertar", alimento);
        respuesta.EnsureSuccessStatusCode();
        var json = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        string uidproducto = json.GetProperty("id").GetString();
        return Guid.Parse(uidproducto);
    }
    
    public async Task InsertarCategoría(Categoria categoria)
    {
        using HttpClient cliente = new();
        var respuesta = await cliente.PostAsJsonAsync(url+"/categoria/insertar", categoria);
        respuesta.EnsureSuccessStatusCode();
        var json = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
    }
    
    public async Task InsertarMenu(Menu menu)
    {
        using HttpClient cliente = new();
        var respuesta = await cliente.PostAsJsonAsync(url+"/menu/insertar", menu);
        respuesta.EnsureSuccessStatusCode();
        var json = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
    }
    
    public async Task EnviarImagen(IStorageFile imagen, Guid uidalimento)
    {
        using HttpClient cliente = new();
        using var contenido = new MultipartFormDataContent();
        await using var stream = await imagen.OpenReadAsync();
        var archivo  = new StreamContent(stream);
        archivo.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        contenido.Add(archivo, "imagen", imagen.Name);
        await cliente.PostAsync(url+"/imagen/insertar?uidalimento="+uidalimento, contenido);
    }
    
    public async Task EliminarImagen(Guid uidalimento, string nombre)
    {
        using HttpClient cliente = new();
        var respuesta = await cliente.DeleteAsync(url+"/imagen/eliminar?uidalimento=" + uidalimento + "&nombre="+nombre);

    }
    

    public async Task EnviarImagenes(IReadOnlyList<IStorageFile> imagenes, Guid uidalimento)
    {
        foreach (IStorageFile imagen in imagenes)
        {
            await EnviarImagen(imagen, uidalimento);
        }
    }

    public async Task<Bitmap> ObtenerImagen(string urlImagen, Guid uidalimento)
    {
        using HttpClient cliente = new();

        byte[] datos = await cliente.GetByteArrayAsync(urlImagen);

        using MemoryStream stream = new(datos);
        stream.Position = 0;

        return new Bitmap(stream);
        
    }

    public async Task<AvaloniaList<string>> ObtenerListaImagenes(Guid uidalimento)
    {
        using HttpClient cliente = new();
        try
        {
            var listJson = await cliente.GetFromJsonAsync<JsonElement>(url+"/imagen/listar/?uidalimento="+uidalimento);
            var elementos = listJson.EnumerateArray().ToArray();
            AvaloniaList<string> listaUrlImagenes = new();
            foreach (var elemento in elementos)
            {
                string urlImagen = url + "/imagen/descargar?uidalimento="+uidalimento +"&nombre="+elemento.GetProperty("name").GetString();
                listaUrlImagenes.Add(urlImagen);
            }
            return  listaUrlImagenes;
        }
        catch (Exception e)
        {
            Console.WriteLine("El alimento con uid: " + uidalimento + " no tiene imágenes");

        }
        return null;
    }
    
    public async Task<Bitmap> ObtenerImagenDefault(Guid uidalimento)
    {
        using HttpClient cliente = new();

        string urlImagen = url + "/imagen/default?uidalimento=" + uidalimento;

        byte[] datos = await cliente.GetByteArrayAsync(urlImagen);

        using MemoryStream stream = new(datos);
        stream.Position = 0;

        return new Bitmap(stream);
    }
    
}