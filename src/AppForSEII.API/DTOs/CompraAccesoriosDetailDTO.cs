namespace AppForSEII.API.DTOs;
public class CompraAccesoriosDetailDTO : CompraAccesoriosCreateDTO
{
     public CompraAccesoriosDetailDTO(int id, DateTime fechaCompra, string userNameCliente,
        string nombreCliente, string apellidosCliente, string direccionEnvio, string numeroTelefono,
        MetodoPago metodoPago, IList<CompraAccesoriosItemDTO> items)
        : base(userNameCliente,
               nombreCliente,
               apellidosCliente,
               direccionEnvio,
               numeroTelefono,
               metodoPago,
               items)
    {
        Id = id;
        FechaCompra = fechaCompra;
    }


     public int Id { get; set; }

    public DateTime FechaCompra { get; set; }

    private static bool CompararFecha(DateTime f1, DateTime f2)
    {
        return Math.Abs((f1 - f2).TotalMinutes) < 1;
    }

    public override bool Equals(object? obj)
    {
        return obj is CompraAccesoriosDetailDTO dto &&
               base.Equals(obj) &&
               Id == dto.Id &&
               CompararFecha(FechaCompra, dto.FechaCompra);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), Id, FechaCompra);
    }
}