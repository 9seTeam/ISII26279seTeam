namespace AppForSEII.API.Models;

public class CompraModelo3D
{
    public CompraModelo3D()
    {
        NombreCliente = string.Empty;
        ApellidosCliente = string.Empty;
        CorreoElectronico = string.Empty;
        DireccionFacturacion = string.Empty;
        Descripcion = string.Empty;
        ClienteId = "-1";
        Cliente = new Cliente();
    }

    public CompraModelo3D(string nombreCliente, string apellidosCliente, string correoElectronico,
        string direccionFacturacion, string? descripcion, MetodoPago metodoPago, Cliente cliente) : this()
    {
        FechaCompra = DateTime.Now;
        NombreCliente = nombreCliente;
        ApellidosCliente = apellidosCliente;
        CorreoElectronico = correoElectronico;
        DireccionFacturacion = direccionFacturacion;
        Descripcion = descripcion;
        MetodoPago = metodoPago;
        Cliente = cliente;
        ClienteId = cliente.Id;
    }

    [Key]
    public int Id { get; set; }
    public DateTime FechaCompra { get; set; }

    [Required][MaxLength(30)]
    public string NombreCliente { get; set; }

    [Required][MaxLength(30)]
    public string ApellidosCliente { get; set; }

    [MaxLength(30)]
    public string CorreoElectronico { get; set; }

    [Required][MaxLength(30)]
    public string DireccionFacturacion { get; set; }

    [MaxLength(50)]
    public string? Descripcion { get; set; }
    [Precision(8, 2)]
    public decimal PrecioTotal { get; set; }

    [Required]
    public MetodoPago MetodoPago { get; set; }

    public string ClienteId { get; set; }
    [ForeignKey("ClienteId")]
    public Cliente Cliente { get; set; }

     public List<LineaCompraModelo> Lineas { get; set; } = new();
}