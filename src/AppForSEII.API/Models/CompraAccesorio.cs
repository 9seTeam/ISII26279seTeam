namespace AppForSEII.API.Models;

public class CompraAccesorios
{
    public CompraAccesorios()
    {
        NombreCliente = string.Empty;
        ApellidosCliente = string.Empty;
        DireccionEnvio = string.Empty;
        NumeroTelefono = string.Empty;
        ClienteId = "-1";
        Cliente = new Cliente();
    }

    public CompraAccesorios(string nombreCliente, string apellidosCliente, string direccionEnvio,
        string numeroTelefono, MetodoPago metodoPago, Cliente cliente) : this()
    {
        FechaCompra = DateTime.Now;
        NombreCliente = nombreCliente;
        ApellidosCliente = apellidosCliente;
        DireccionEnvio = direccionEnvio;
        NumeroTelefono = numeroTelefono;
        MetodoPago = metodoPago;
        Cliente = cliente;
        ClienteId = cliente.Id;
    }
    [Key]
    public int Id { get; set; }
    public DateTime FechaCompra { get; set; }
    [MaxLength(30)] [Required]
    public string NombreCliente { get; set; } 
    [MaxLength(30)] [Required]
    public string ApellidosCliente { get; set; } 
    [MaxLength(50)] [Required]
    public string DireccionEnvio { get; set; } 
    [MaxLength(10)] [Required]
    public string NumeroTelefono { get; set; } 
    [Precision(8, 2)]
    public decimal PrecioTotal { get; set; }
    [Required]
    public MetodoPago MetodoPago { get; set; }

    
    public string ClienteId { get; set; }
    [ForeignKey("ClienteId")]
    public Cliente Cliente { get; set; }

    public List<LineaCompraAccesorio> Lineas { get; set; } = new();
   
}
