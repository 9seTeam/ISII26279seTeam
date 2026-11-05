namespace AppForSEII.API.Models;


public class LineaReserva
{
    public LineaReserva()
    {
        Impresora = new Impresora3D();
        ReservaImpresora = new ReservaImpresora();
        ImpresoraId = -1;
        ReservaImpresoraId = -1;
    }

    public LineaReserva(TiempoReserva tiempoReserva, decimal precioSubtotal, ReservaImpresora reservaImpresora, Impresora3D impresora) : this()
    {
        TiempoReserva = tiempoReserva;  
        PrecioSubtotal = precioSubtotal;
        ReservaImpresora = reservaImpresora;
        Impresora = impresora;
        ReservaImpresoraId = reservaImpresora.Id;
        ImpresoraId = impresora.Id;
    }

    [Key]
    public int Id { get; set; }
    public TiempoReserva TiempoReserva { get; set; }
    [Precision(8, 2)]
    public decimal PrecioSubtotal { get; set; }

    public int ReservaImpresoraId { get; set; }
    [ForeignKey("ReservaImpresoraId")]
    public ReservaImpresora ReservaImpresora { get; set; }

    public int ImpresoraId { get; set; }
    [ForeignKey("ImpresoraId")]
    public Impresora3D Impresora { get; set; }  
   
}