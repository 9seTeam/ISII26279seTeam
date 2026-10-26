using AppForSEII.API.Models;

namespace AppForSEII.API.DTOs.ReservaImpresoraDTOs;

public class ReservaImpresoraItemDTO
{
    public ReservaImpresoraItemDTO(int impresoraId, string nombre, string modelo, TipoImpresora tipo,
        string descripcion, TiempoReserva tiempoReserva, decimal precioKilovatioHora,
        decimal precioReserva, decimal precioSubtotal)
    {
        ImpresoraId = impresoraId;
        Nombre = nombre;
        Modelo = modelo;
        Tipo = tipo;
        Descripcion = descripcion;
        TiempoReserva = tiempoReserva;
        PrecioKilovatioHora = precioKilovatioHora;
        PrecioReserva = precioReserva;
        PrecioSubtotal = precioSubtotal;
    }

    public int ImpresoraId { get; set; }

    public string Nombre { get; set; }

    public string Modelo { get; set; }

    public TipoImpresora Tipo { get; set; }

    public string Descripcion { get; set; }

    public TiempoReserva TiempoReserva { get; set; }

    public decimal PrecioKilovatioHora { get; set; }

    public decimal PrecioReserva { get; set; }

    public decimal PrecioSubtotal { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is ReservaImpresoraItemDTO dto &&
               ImpresoraId == dto.ImpresoraId &&
               Nombre == dto.Nombre &&
               Modelo == dto.Modelo &&
               Tipo == dto.Tipo &&
               Descripcion == dto.Descripcion &&
               TiempoReserva == dto.TiempoReserva &&
               PrecioKilovatioHora == dto.PrecioKilovatioHora &&
               PrecioReserva == dto.PrecioReserva &&
               PrecioSubtotal == dto.PrecioSubtotal;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(ImpresoraId, Nombre, Modelo, Tipo, Descripcion, TiempoReserva,
            HashCode.Combine(PrecioKilovatioHora, PrecioReserva, PrecioSubtotal));
    }
}