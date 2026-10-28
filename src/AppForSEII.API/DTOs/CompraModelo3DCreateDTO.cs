namespace AppForSEII.API.DTOs;
public class CompraModelo3DCreateDTO
{
    public CompraModelo3DCreateDTO(string nombreCliente, string apellidosCliente, string correoElectronico,
        string direccionFacturacion, string? descripcion, MetodoPago metodoPago,
        IList<CompraModelo3DItemDTO> items)
    {
        NombreCliente = nombreCliente ?? throw new ArgumentNullException(nameof(nombreCliente));
        ApellidosCliente = apellidosCliente ?? throw new ArgumentNullException(nameof(apellidosCliente));
        CorreoElectronico = correoElectronico ?? throw new ArgumentNullException(nameof(correoElectronico));
        DireccionFacturacion = direccionFacturacion ?? throw new ArgumentNullException(nameof(direccionFacturacion));
        Descripcion = descripcion;
        MetodoPago = metodoPago;
        Items = items ?? throw new ArgumentNullException(nameof(items));
    }

    public CompraModelo3DCreateDTO()
    {
        Items = new List<CompraModelo3DItemDTO>();
    }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your name")]
    [StringLength(30, ErrorMessage = "Nombre cannot be longer than 30 characters.")]
    public string NombreCliente { get; set; } = "Peter";

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your surname")]
    [StringLength(30, ErrorMessage = "Apellidos cannot be longer than 30 characters.")]
    public string ApellidosCliente { get; set; } = "Jackson";

    [EmailAddress]
    [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your email")]
    [StringLength(30, ErrorMessage = "Correo cannot be longer than 30 characters.")]
    public string CorreoElectronico { get; set; } = "peter@uclm.es";

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your billing address")]
    [StringLength(30, ErrorMessage = "Direccion cannot be longer than 30 characters.")]
    public string DireccionFacturacion { get; set; } = "Calle Mayor 12, Albacete";

    [StringLength(50, ErrorMessage = "Descripcion cannot be longer than 50 characters.")]
    public string? Descripcion { get; set; }

    [Required]
    public MetodoPago MetodoPago { get; set; } = MetodoPago.TarjetaCredito;

    public IList<CompraModelo3DItemDTO> Items { get; set; } = new List<CompraModelo3DItemDTO>();

    public decimal PrecioTotal
    {
        get
        {
            return Items.Sum(i => i.Subtotal);
        }
    }

    public override bool Equals(object? obj)
    {
        return obj is CompraModelo3DCreateDTO dto &&
               NombreCliente == dto.NombreCliente &&
               ApellidosCliente == dto.ApellidosCliente &&
               CorreoElectronico == dto.CorreoElectronico &&
               DireccionFacturacion == dto.DireccionFacturacion &&
               Descripcion == dto.Descripcion &&
               MetodoPago == dto.MetodoPago &&
               Items.SequenceEqual(dto.Items) &&
               PrecioTotal == dto.PrecioTotal;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(NombreCliente, ApellidosCliente, CorreoElectronico, DireccionFacturacion, Descripcion, MetodoPago);
    }
}