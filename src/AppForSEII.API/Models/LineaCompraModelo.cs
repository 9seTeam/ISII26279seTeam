namespace AppForSEII.API.Models;

public class LineaCompraModelo
{
    public LineaCompraModelo()
    {
        Modelo3D = new Modelo3D();
        CompraModelo3D = new CompraModelo3D();
        Modelo3DId = -1;
        CompraModelo3DId = -1;
    }

    public LineaCompraModelo(int cantidadLicencias, decimal precioUnidad, decimal subtotal, Modelo3D modelo3D, CompraModelo3D compraModelo3D) : this()
    {
        CantidadLicencias = cantidadLicencias;
        PrecioUnidad = precioUnidad;
        Subtotal = subtotal;
        Modelo3D = modelo3D;
        CompraModelo3D = compraModelo3D;
        Modelo3DId = modelo3D.Id;
        CompraModelo3DId = compraModelo3D.Id;
        
    }

    [Key]
    public int Id { get; set; }
    public int CantidadLicencias { get; set; }
    [Precision(8, 2)]
    public decimal PrecioUnidad { get; set; }
    [Precision(8, 2)]
    public decimal Subtotal { get; set; }

     public int CompraModelo3DId { get; set; }
     [ForeignKey("CompraModelo3DId")]
    public CompraModelo3D CompraModelo3D { get; set; }

    public int Modelo3DId { get; set; }
    [ForeignKey("Modelo3DId")]
    public Modelo3D Modelo3D { get; set; }
}