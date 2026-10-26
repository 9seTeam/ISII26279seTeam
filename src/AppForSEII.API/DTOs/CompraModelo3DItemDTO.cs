namespace AppForSEII.API.DTOs;

public class CompraModelo3DItemDTO
{
    public CompraModelo3DItemDTO(int modeloId, string nombre, string categoria,
        FormatoModelo3D formato, decimal precioUnidad, int cantidadLicencias)
    {
        ModeloId = modeloId;
        Nombre = nombre;
        Categoria = categoria;
        Formato = formato;
        PrecioUnidad = precioUnidad;
        CantidadLicencias = cantidadLicencias;
    }

    public int ModeloId { get; set; }

    public string Nombre { get; set; }

    public string Categoria { get; set; }

    public FormatoModelo3D Formato { get; set; }

    public decimal PrecioUnidad { get; set; }

    public int CantidadLicencias { get; set; }

    public decimal Subtotal
    {
        get
        {
            return CantidadLicencias * PrecioUnidad;
        }
    }

    public override bool Equals(object? obj)
    {
        return obj is CompraModelo3DItemDTO dto &&
               ModeloId == dto.ModeloId &&
               Nombre == dto.Nombre &&
               Categoria == dto.Categoria &&
               Formato == dto.Formato &&
               PrecioUnidad == dto.PrecioUnidad &&
               CantidadLicencias == dto.CantidadLicencias;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(ModeloId, Nombre, Categoria, Formato, PrecioUnidad, CantidadLicencias);
    }
}