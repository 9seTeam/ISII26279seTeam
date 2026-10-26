namespace AppForSEII.API.DTOs;

public class CompraModelo3DDetailDTO
{
    public CompraModelo3DDetailDTO(int id, DateTime fechaCompra, string nombreCliente,
        string apellidosCliente, string correoElectronico, string direccionFacturacion,
        string? descripcion, MetodoPago metodoPago, IList<CompraModelo3DItemDTO> items)
    {
        Id = id;
        FechaCompra = fechaCompra;
        NombreCliente = nombreCliente ?? throw new ArgumentNullException(nameof(nombreCliente));
        ApellidosCliente = apellidosCliente ?? throw new ArgumentNullException(nameof(apellidosCliente));
        CorreoElectronico = correoElectronico ?? throw new ArgumentNullException(nameof(correoElectronico));
        DireccionFacturacion = direccionFacturacion ?? throw new ArgumentNullException(nameof(direccionFacturacion));
        Descripcion = descripcion;
        MetodoPago = metodoPago;
        Items = items ?? throw new ArgumentNullException(nameof(items));
    }

    public int Id { get; set; }

    public DateTime FechaCompra { get; set; }

    public string NombreCliente { get; set; }

    public string ApellidosCliente { get; set; }

    public string CorreoElectronico { get; set; }

    public string DireccionFacturacion { get; set; }

    public string? Descripcion { get; set; }

    public MetodoPago MetodoPago { get; set; }

    public IList<CompraModelo3DItemDTO> Items { get; set; }

    public decimal PrecioTotal
    {
        get
        {
            return Items.Sum(i => i.Subtotal);
        }
    }

    private static bool CompararFecha(DateTime f1, DateTime f2)
    {
        return Math.Abs((f1 - f2).TotalMinutes) < 1;
    }

    public override bool Equals(object? obj)
    {
        return obj is CompraModelo3DDetailDTO dto &&
               Id == dto.Id &&
               CompararFecha(FechaCompra, dto.FechaCompra) &&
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
        return HashCode.Combine(Id, NombreCliente, ApellidosCliente, CorreoElectronico, DireccionFacturacion, MetodoPago);
    }
}