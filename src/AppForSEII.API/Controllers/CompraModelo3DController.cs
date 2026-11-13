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

    [HttpPost]
    [Route("[action]")]
    [ProducesResponseType(typeof(CompraModelo3DDetailDTO), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.Conflict)]
    public async Task<ActionResult> CreateCompraModelo3D(CompraModelo3DCreateDTO compraCreate)
    {

        if (compraCreate.Items.Count == 0)
            ModelState.AddModelError("Items", "Error! You must include at least one modelo 3D to be bought");

        if (compraCreate.Items.GroupBy(i => i.ModeloId).Any(g => g.Count() > 1))
            ModelState.AddModelError("Items", "Error! A modelo 3D cannot appear more than once, change its number of licenses instead");

        if (compraCreate.NombreCliente != null && compraCreate.NombreCliente.Equals("Cliente"))
            ModelState.AddModelError("NombreCliente", "¡Error! " + compraCreate.NombreCliente + " no es un nombre válido");

        // el cliente se busca en Clientes porque el constructor de CompraModelo3D necesita un Cliente
        var user = await _context.Clientes.FirstOrDefaultAsync(u => u.UserName == compraCreate.CorreoElectronico);
        if (user == null)
            ModelState.AddModelError("CorreoElectronico", "Error! The email is not registered");

        if (ModelState.ErrorCount > 0)
            return BadRequest(new ValidationProblemDetails(ModelState));

        var ids = compraCreate.Items.Select(i => i.ModeloId).ToList();
        var modelos = await _context.Modelos3Ds
            .Include(m => m.Licencia)
            .Where(m => ids.Contains(m.Id))
            .ToListAsync();

        CompraModelo3D compra = new CompraModelo3D(compraCreate.NombreCliente, compraCreate.ApellidosCliente,
            compraCreate.CorreoElectronico, compraCreate.DireccionFacturacion,
            compraCreate.Descripcion, compraCreate.MetodoPago, user!);

        foreach (var item in compraCreate.Items)
        {
            var modelo = modelos.FirstOrDefault(m => m.Id == item.ModeloId);

            if (modelo == null)
            {
                ModelState.AddModelError("Items", $"Error! Modelo 3D with id {item.ModeloId} does not exist");
            }
            else if (item.CantidadLicencias <= 0)
            {
                ModelState.AddModelError("Items", $"Error! The number of licenses of '{modelo.Nombre}' must be at least 1");
            }
            else if (modelo.Licencia.FechaExpiracion < DateTime.Now)
            {
                ModelState.AddModelError("Items", $"Error! The license of '{modelo.Nombre}' has expired");
            }
            else
            {
                compra.Lineas.Add(new LineaCompraModelo(item.CantidadLicencias, modelo.Precio,
                    item.CantidadLicencias * modelo.Precio, modelo, compra));
            }
        }

        if (ModelState.ErrorCount > 0)
            return BadRequest(new ValidationProblemDetails(ModelState));

        compra.PrecioTotal = compra.Lineas.Sum(l => l.Subtotal);

        _context.Add(compra);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return Conflict("Error: " + ex.Message);
        }

        var items = compra.Lineas
            .Select(l => new CompraModelo3DItemDTO(l.Modelo3D.Id, l.Modelo3D.Nombre,
                l.Modelo3D.Categoria, l.Modelo3D.Formato, l.PrecioUnidad, l.CantidadLicencias))
            .ToList<CompraModelo3DItemDTO>();

        var compraDetail = new CompraModelo3DDetailDTO(compra.Id, compra.FechaCompra,
            compra.NombreCliente, compra.ApellidosCliente, compra.CorreoElectronico,
            compra.DireccionFacturacion, compra.Descripcion, compra.MetodoPago, items);

        return CreatedAtAction("GetCompraModelo3D", new { id = compra.Id }, compraDetail);
    }

}