using AppForSEII.API.Models;

namespace AppForSEII.API.DTOs.ReservaImpresoraDTOs;

public class ReservaImpresoraDetailDTO
{
    public ReservaImpresoraDetailDTO(int id, DateTime fechaReserva, string nombreCliente,
        string apellidosCliente, string direccionFacturacion, MetodoPago metodoPago,
        IList<ReservaImpresoraItemDTO> items)
    {
        Id = id;
        FechaReserva = fechaReserva;
        NombreCliente = nombreCliente ?? throw new ArgumentNullException(nameof(nombreCliente));
        ApellidosCliente = apellidosCliente ?? throw new ArgumentNullException(nameof(apellidosCliente));
        DireccionFacturacion = direccionFacturacion ?? throw new ArgumentNullException(nameof(direccionFacturacion));
        MetodoPago = metodoPago;
        Items = items ?? throw new ArgumentNullException(nameof(items));
    }

    public int Id { get; set; }

    public DateTime FechaReserva { get; set; }

    public string NombreCliente { get; set; }

    public string ApellidosCliente { get; set; }

    public string DireccionFacturacion { get; set; }

    public MetodoPago MetodoPago { get; set; }

    public IList<ReservaImpresoraItemDTO> Items { get; set; }

    public decimal PrecioTotal
    {
        get
        {
            return Items.Sum(i => i.PrecioSubtotal);
        }
    }

    // la base de datos puede redondear la fecha, por eso se compara con 1 minuto de margen
    private static bool CompararFecha(DateTime f1, DateTime f2)
    {
        return Math.Abs((f1 - f2).TotalMinutes) < 1;
    }

    public override bool Equals(object? obj)
    {
        return obj is ReservaImpresoraDetailDTO dto &&
               Id == dto.Id &&
               CompararFecha(FechaReserva, dto.FechaReserva) &&
               NombreCliente == dto.NombreCliente &&
               ApellidosCliente == dto.ApellidosCliente &&
               DireccionFacturacion == dto.DireccionFacturacion &&
               MetodoPago == dto.MetodoPago &&
               Items.SequenceEqual(dto.Items) &&
               PrecioTotal == dto.PrecioTotal;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, NombreCliente, ApellidosCliente, DireccionFacturacion, MetodoPago);
    }
}