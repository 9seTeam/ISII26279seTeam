namespace AppForSEII.API.DTOs.ReservaImpresoraDTOs;

public class ReservaImpresorasCreateDTO
{
    public ReservaImpresorasCreateDTO(string userNameCliente, string nombreCliente,
        string apellidosCliente, string direccionFacturacion, MetodoPago metodoPago,
        IList<ReservaImpresoraItemDTO> items)
    {
        UserNameCliente = userNameCliente ?? throw new ArgumentNullException(nameof(userNameCliente));
        NombreCliente = nombreCliente ?? throw new ArgumentNullException(nameof(nombreCliente));
        ApellidosCliente = apellidosCliente ?? throw new ArgumentNullException(nameof(apellidosCliente));
        DireccionFacturacion = direccionFacturacion ?? throw new ArgumentNullException(nameof(direccionFacturacion));
        MetodoPago = metodoPago;
        Items = items ?? throw new ArgumentNullException(nameof(items));
    }

    public ReservaImpresorasCreateDTO()
    {
        Items = new List<ReservaImpresoraItemDTO>();
    }

    [EmailAddress]
    [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your user name")]
    public string UserNameCliente { get; set; } = "peter@uclm.es";

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your name")]
    [StringLength(20, ErrorMessage = "Nombre cannot be longer than 20 characters.")]
    public string NombreCliente { get; set; } = "Peter";

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your surname")]
    [StringLength(50, ErrorMessage = "Apellidos cannot be longer than 50 characters.")]
    public string ApellidosCliente { get; set; } = "Jackson";

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your billing address")]
    [StringLength(100, ErrorMessage = "Direccion cannot be longer than 100 characters.")]
    public string DireccionFacturacion { get; set; } = "Calle Mayor 12, Albacete";

    [Required]
    public MetodoPago MetodoPago { get; set; } = MetodoPago.TarjetaCredito;

    public IList<ReservaImpresoraItemDTO> Items { get; set; } = new List<ReservaImpresoraItemDTO>();

    public decimal PrecioTotal
    {
        get
        {
            return Items.Sum(i => i.PrecioSubtotal);
        }
    }

    public override bool Equals(object? obj)
    {
        return obj is ReservaImpresorasCreateDTO dto &&
               UserNameCliente == dto.UserNameCliente &&
               NombreCliente == dto.NombreCliente &&
               ApellidosCliente == dto.ApellidosCliente &&
               DireccionFacturacion == dto.DireccionFacturacion &&
               MetodoPago == dto.MetodoPago &&
               Items.SequenceEqual(dto.Items) &&
               PrecioTotal == dto.PrecioTotal;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(UserNameCliente, NombreCliente, ApellidosCliente, DireccionFacturacion, MetodoPago);
    }
}