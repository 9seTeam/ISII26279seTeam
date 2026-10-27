namespace AppForSEII.API.DTOs;
public class CompraAccesoriosCreateDTO
{
    public CompraAccesoriosCreateDTO(string userNameCliente, string nombreCliente,
        string apellidosCliente, string direccionEnvio, string numeroTelefono,
        MetodoPago metodoPago, IList<CompraAccesoriosItemDTO> items)
    {
        UserNameCliente = userNameCliente ?? throw new ArgumentNullException(nameof(userNameCliente));
        NombreCliente = nombreCliente ?? throw new ArgumentNullException(nameof(nombreCliente));
        ApellidosCliente = apellidosCliente ?? throw new ArgumentNullException(nameof(apellidosCliente));
        DireccionEnvio = direccionEnvio ?? throw new ArgumentNullException(nameof(direccionEnvio));
        NumeroTelefono = numeroTelefono ?? throw new ArgumentNullException(nameof(numeroTelefono));
        MetodoPago = metodoPago;
        Items = items ?? throw new ArgumentNullException(nameof(items));
    }

    public CompraAccesoriosCreateDTO()
    {
        Items = new List<CompraAccesoriosItemDTO>();
    }

    [EmailAddress]
    [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your user name")]
    public string UserNameCliente { get; set; } = "peter@uclm.es";

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your name")]
    [StringLength(30, ErrorMessage = "Nombre cannot be longer than 30 characters.")]
    public string NombreCliente { get; set; } = "Peter";

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your surname")]
    [StringLength(30, ErrorMessage = "Apellidos cannot be longer than 30 characters.")]
    public string ApellidosCliente { get; set; } = "Jackson";

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your address for delivery")]
    [StringLength(50, ErrorMessage = "Direccion cannot be longer than 50 characters.")]
    public string DireccionEnvio { get; set; } = "Calle Mayor 12, Albacete";

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please, set your phone number")]
    [StringLength(10, MinimumLength = 9, ErrorMessage = "Telefono must have between 9 and 10 characters.")]
    public string NumeroTelefono { get; set; } = "611222333";

    [Required]
    public MetodoPago MetodoPago { get; set; } = MetodoPago.TarjetaCredito;

    public IList<CompraAccesoriosItemDTO> Items { get; set; } = new List<CompraAccesoriosItemDTO>();

    public decimal PrecioTotal
    {
        get
        {
            return Items.Sum(i => i.Subtotal);
        }
    }

    public override bool Equals(object? obj)
    {
        return obj is CompraAccesoriosCreateDTO dto &&
               UserNameCliente == dto.UserNameCliente &&
               NombreCliente == dto.NombreCliente &&
               ApellidosCliente == dto.ApellidosCliente &&
               DireccionEnvio == dto.DireccionEnvio &&
               NumeroTelefono == dto.NumeroTelefono &&
               MetodoPago == dto.MetodoPago &&
               Items.SequenceEqual(dto.Items) &&
               PrecioTotal == dto.PrecioTotal;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(UserNameCliente, NombreCliente, ApellidosCliente, DireccionEnvio, NumeroTelefono, MetodoPago);
    }
}