namespace AppForSEII.API.Models;

public class LineaEncargo
{
    public LineaEncargo()
    {
        EncargoImpresion = null!;
        Pieza = null!;
        MaterialSeleccionado = null!;
    }

    public LineaEncargo(int cantidad, decimal precioUnidad, decimal subtotal) : this()
    {
        Cantidad = cantidad;
        PrecioUnidad = precioUnidad;
        Subtotal = subtotal;
    }
    [Key]
    public int Id { get; set; }
    public int Cantidad { get; set; }
    [Precision(8, 2)]
    public decimal PrecioUnidad { get; set; }
    [Precision(8, 2)]
    public decimal Subtotal { get; set; }

     public int EncargoImpresionId { get; set; }
    public EncargoImpresion EncargoImpresion { get; set; }

    public int PiezaId { get; set; }
    public Pieza3D Pieza { get; set; }
    
    public int MaterialSeleccionadoId { get; set; }
    public Material MaterialSeleccionado { get; set; }
}