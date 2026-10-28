namespace AppForSEII.API.DTOs;
public class CompraModelo3DDetailDTO : CompraModelo3DCreateDTO
{
    public CompraModelo3DDetailDTO(int id, DateTime fechaCompra, string nombreCliente,
        string apellidosCliente, string correoElectronico, string direccionFacturacion,
        string? descripcion, MetodoPago metodoPago, IList<CompraModelo3DItemDTO> items)
        : base(nombreCliente,
               apellidosCliente,
               correoElectronico,
               direccionFacturacion,
               descripcion,
               metodoPago,
               items)
    {
        Id = id;
        FechaCompra = fechaCompra;
    }

    public int Id { get; set; }

    public DateTime FechaCompra { get; set; }

    // la base de datos puede redondear la fecha, por eso se compara con 1 minuto de margen
    private static bool CompararFecha(DateTime f1, DateTime f2)
    {
        return Math.Abs((f1 - f2).TotalMinutes) < 1;
    }

    public override bool Equals(object? obj)
    {
        return obj is CompraModelo3DDetailDTO dto &&
               base.Equals(obj) &&
               Id == dto.Id &&
               CompararFecha(FechaCompra, dto.FechaCompra);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), Id, FechaCompra);
    }
}