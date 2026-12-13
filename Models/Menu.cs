namespace ErciBell.Models;

public class Menu
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public bool Disponible { get; set; }

    public Menu()
    {
        
    }

    override public string ToString()
    {
        return Nombre;
    }
}