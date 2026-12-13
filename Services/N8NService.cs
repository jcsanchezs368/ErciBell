using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Collections;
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
    
    public async Task<Guid> InsertarCategoría(Categoria categoria)
    {
        using HttpClient cliente = new();
        var respuesta = await cliente.PostAsJsonAsync(url+"/categoria/insertar", categoria);
        respuesta.EnsureSuccessStatusCode();
        var json = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        string uidproducto = json.GetProperty("id").GetString();
        return Guid.Parse(uidproducto);
    }
    
    public async Task<Guid> InsertarMenu(Menu menu)
    {
        using HttpClient cliente = new();
        var respuesta = await cliente.PostAsJsonAsync(url+"/menu/insertar", menu);
        respuesta.EnsureSuccessStatusCode();
        var json = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        string uidproducto = json.GetProperty("id").GetString();
        return Guid.Parse(uidproducto);
    }
    
    public async Task EnviarImagen(IStorageFile imagen, Guid uidalimento)
    {
        using HttpClient cliente = new();
        using var contenido = new MultipartFormDataContent();
        await using var stream = await imagen.OpenReadAsync();
        var archivo  = new StreamContent(stream);
        archivo.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        contenido.Add(archivo, "imagen", imagen.Name);
        await cliente.PostAsync(url+"/imagenes/?uidalimento="+uidalimento, contenido);
    }

    public async Task EnviarImagenes(IReadOnlyList<IStorageFile> imagenes, Guid uidalimento)
    {
        foreach (IStorageFile imagen in imagenes)
        {
            await EnviarImagen(imagen, uidalimento);
        }
    }

    public async Task<AvaloniaList<string>> ObtenerListaImagenes(Guid uidalimento)
    {
        using HttpClient cliente = new();
        var listJson = await cliente.GetFromJsonAsync<JsonElement>(url+"/imagen/lista/?uidproducto="+uidalimento);
        var elementos = listJson.EnumerateArray().ToArray();
        AvaloniaList<string> listaUrlImagenes = new();
        foreach (var elemento in elementos)
        {
            string urlImagen = url + "/imagen?uidalimento="+uidalimento +"&nombre="+  elemento.GetProperty("name").GetString();
            listaUrlImagenes.Add(urlImagen);
        }
        return listaUrlImagenes;
    }
    
}