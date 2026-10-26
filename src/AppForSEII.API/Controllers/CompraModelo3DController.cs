using AppForSEII.API.DTOs;

namespace AppForSEII.API.Controllers;
[Route("api/[controller]")]
[ApiController]
public class CompraModelo3DController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CompraModelo3DController> _logger;

    public CompraModelo3DController(ApplicationDbContext context, ILogger<CompraModelo3DController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    [Route("[action]")]
    [ProducesResponseType(typeof(CompraModelo3DDetailDTO), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> GetCompraModelo3D(int id)
    {
        var compra = await _context.CompraModelo3Ds
            .Where(c => c.Id == id)
            .Include(c => c.Lineas)                
                .ThenInclude(l => l.Modelo3D)      
            .Select(c => new CompraModelo3DDetailDTO(c.Id, c.FechaCompra, c.NombreCliente,
                c.ApellidosCliente, c.CorreoElectronico, c.DireccionFacturacion,
                c.Descripcion, c.MetodoPago,
                c.Lineas
                    .Select(l => new CompraModelo3DItemDTO(l.Modelo3D.Id, l.Modelo3D.Nombre,
                        l.Modelo3D.Categoria, l.Modelo3D.Formato,
                        l.PrecioUnidad, l.CantidadLicencias))
                    .ToList<CompraModelo3DItemDTO>()))
            .FirstOrDefaultAsync();

        if (compra == null)
        {
            _logger.LogError($"Error: CompraModelo3D with id {id} does not exist");
            return NotFound();
        }

        return Ok(compra);
    }
}