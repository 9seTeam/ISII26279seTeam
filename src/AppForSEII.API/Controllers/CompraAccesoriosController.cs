using AppForSEII.API.DTOs;

namespace AppForSEII.API.Controllers;
[Route("api/[controller]")]
[ApiController]
public class CompraAccesoriosController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CompraAccesoriosController> _logger;

    public CompraAccesoriosController(ApplicationDbContext context, ILogger<CompraAccesoriosController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    [Route("[action]")]
    [ProducesResponseType(typeof(CompraAccesoriosDetailDTO), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> GetCompraAccesorios(int id)
    {
        var compra = await _context.CompraAccesorioss
            .Where(c => c.Id == id)
            .Include(c => c.Lineas)                
                .ThenInclude(l => l.Accesorio)    
            .Select(c => new CompraAccesoriosDetailDTO(c.Id, c.FechaCompra,
                _context.ApplicationUsers.Where(u => u.Id == c.ClienteId)
                                         .Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                c.NombreCliente, c.ApellidosCliente, c.DireccionEnvio, c.NumeroTelefono, c.MetodoPago,
                c.Lineas
                    .Select(l => new CompraAccesoriosItemDTO(l.Accesorio.Id, l.Accesorio.Nombre,
                        l.Accesorio.Categoria, l.Accesorio.Compatibilidad,
                        l.Cantidad, l.PrecioUnidad))
                    .ToList<CompraAccesoriosItemDTO>()))
            .FirstOrDefaultAsync();

        if (compra == null)
        {
            _logger.LogError($"Error: CompraAccesorios with id {id} does not exist");
            return NotFound();
        }

        return Ok(compra);
    }
}