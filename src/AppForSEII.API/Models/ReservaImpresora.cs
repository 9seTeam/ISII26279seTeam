namespace AppForSEII.API.Models;

public class ReservaImpresora
{
    public ReservaImpresora()
    {
        NombreCliente = string.Empty;
        ApellidosCliente = string.Empty;
        DireccionFacturacion = string.Empty;
        ClienteId = "-1";
        Cliente = new Cliente();
    }

    public ReservaImpresora(DateTime fechaReserva, string nombreCliente, string apellidosCliente, string direccionFacturacion,
        decimal precioTotal,MetodoPago metodoPago,Cliente cliente) : this()
    {
        FechaReserva = fechaReserva;
        NombreCliente = nombreCliente;
        ApellidosCliente = apellidosCliente;
        DireccionFacturacion = direccionFacturacion;
        PrecioTotal = precioTotal;
        Metodo = metodoPago;
        Cliente = cliente;
        ClienteId = cliente.Id;
    }

    [Key]
    public int Id { get; set; }
    public DateTime FechaReserva { get; set; }
    [Required, MaxLength(20)]
    public string NombreCliente { get; set; }
    [Required, MaxLength(50)]
    public string ApellidosCliente { get; set; } 
    [Required, MaxLength(100)]
    public string DireccionFacturacion { get; set; } 
    [Precision(8, 2)]
    public decimal PrecioTotal { get; set; }
    [Required]
    public MetodoPago Metodo { get; set; }

    public string ClienteId { get; set; }
    [ForeignKey("ClienteId")]
    public Cliente Cliente { get; set; }

    public List<LineaReserva> Lineas { get; set; } = new();
   
}