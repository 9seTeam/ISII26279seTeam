using AppForSEII.API.Models;

namespace AppForSEII.API.DTOs.ReservaImpresoraDTOs;

public class ReservaImpresoraDetailDTO : ReservaImpresorasCreateDTO
{
    public ReservaImpresoraDetailDTO(int id, DateTime fechaReserva, string userNameCliente,
        string nombreCliente, string apellidosCliente, string direccionFacturacion,
        MetodoPago metodoPago, IList<ReservaImpresoraItemDTO> items)
        : base(userNameCliente,
               nombreCliente,
               apellidosCliente,
               direccionFacturacion,
               metodoPago,
               items)
    {
        Id = id;
        FechaReserva = fechaReserva;
    }

    public int Id { get; set; }

    public DateTime FechaReserva { get; set; }

    // la base de datos puede redondear la fecha, por eso se compara con 1 minuto de margen
    private static bool CompararFecha(DateTime f1, DateTime f2)
    {
        return Math.Abs((f1 - f2).TotalMinutes) < 1;
    }

    public override bool Equals(object? obj)
    {
        return obj is ReservaImpresoraDetailDTO dto &&
               base.Equals(obj) &&
               Id == dto.Id &&
               CompararFecha(FechaReserva, dto.FechaReserva);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(base.GetHashCode(), Id, FechaReserva);
    }
}