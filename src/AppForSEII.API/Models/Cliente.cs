namespace AppForSEII.API.Models;
public class Cliente : ApplicationUser
{
    public Cliente()
    {
        
    }
    public Cliente (string id, string nombre, string apellidos, string nombreUsuario, string direccionFac):base(id, nombre, apellidos, nombreUsuario)
    {
        DireccionFacturacion = direccionFac;
    }

    public string? DireccionFacturacion {get;set;}
}