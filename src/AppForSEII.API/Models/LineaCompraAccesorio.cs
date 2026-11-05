namespace AppForSEII.API.Models;

public class LineaCompraAccesorio
{
    public LineaCompraAccesorio()
    {
        Accesorio = new Accesorio();
        CompraAccesorios = new CompraAccesorios();
        AccesorioId = -1;
        CompraAccesoriosId = -1;
    }

    public LineaCompraAccesorio(int cantidad, decimal precioUnidad, decimal subtotal, Accesorio accesorio, CompraAccesorios compraAccesorios) : this()
    {
        Cantidad = cantidad;
        PrecioUnidad = precioUnidad;
        Subtotal = subtotal;
        Accesorio = accesorio;
        CompraAccesorios = compraAccesorios;
        AccesorioId = accesorio.Id;
        CompraAccesoriosId = compraAccesorios.Id;
    }
    [Key]
    public int Id { get; set; }
    public int Cantidad { get; set; }
    [Precision(8, 2)]
    public decimal PrecioUnidad { get; set; }
    [Precision(8, 2)]
    public decimal Subtotal { get; set; }

    public int CompraAccesoriosId { get; set; }
    [ForeignKey("CompraAccesoriosId")]
    public CompraAccesorios CompraAccesorios { get; set; }

    public int AccesorioId { get; set; }
    [ForeignKey("AccesorioId")]
    public Accesorio Accesorio { get; set; }
}