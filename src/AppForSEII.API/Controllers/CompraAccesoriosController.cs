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

    [HttpPost]
    [Route("[action]")]
    [ProducesResponseType(typeof(CompraAccesoriosDetailDTO), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.Conflict)]
    public async Task<ActionResult> CreateCompraAccesorios(CompraAccesoriosCreateDTO compraParaCrear)
    {
        if (compraParaCrear.Items.Count == 0)
            ModelState.AddModelError("Items", "Error! You must include at least one accesorio to be bought");

        if (compraParaCrear.Items.GroupBy(i => i.AccesorioId).Any(g => g.Count() > 1))
            ModelState.AddModelError("Items", "Error! An accesorio cannot appear more than once, change its quantity instead");

        if (compraParaCrear.DireccionEnvio.Contains("Apartado"))
            ModelState.AddModelError("DireccionEnvio", "¡Error! No se realizan envíos a apartados de correos");

        // el cliente se busca en Clientes porque el constructor de CompraAccesorios necesita un Cliente
        var user = await _context.Clientes.FirstOrDefaultAsync(u => u.UserName == compraParaCrear.UserNameCliente);
        if (user == null)
            ModelState.AddModelError("UserNameCliente", "Error! UserName is not registered");

        if (ModelState.ErrorCount > 0)
            return BadRequest(new ValidationProblemDetails(ModelState));

        // se cargan de la base de datos los accesorios pedidos
        var ids = compraParaCrear.Items.Select(i => i.AccesorioId).ToList();
        var accesorios = await _context.Accesorios.Where(a => ids.Contains(a.Id)).ToListAsync();

        CompraAccesorios compra = new CompraAccesorios(compraParaCrear.NombreCliente,
            compraParaCrear.ApellidosCliente, compraParaCrear.DireccionEnvio,
            compraParaCrear.NumeroTelefono, compraParaCrear.MetodoPago, user!);

        foreach (var item in compraParaCrear.Items)
        {
            var accesorio = accesorios.FirstOrDefault(a => a.Id == item.AccesorioId);

            if (accesorio == null)
            {
                ModelState.AddModelError("Items", $"Error! Accesorio with id {item.AccesorioId} does not exist");
            }
            else if (item.Cantidad <= 0)
            {
                ModelState.AddModelError("Items", $"Error! The quantity of '{accesorio.Nombre}' must be at least 1");
            }
            else if (item.Cantidad > accesorio.CantidadDisponible)
            {
                // se comprueba que hay stock suficiente en la base de datos
                ModelState.AddModelError("Items", $"Error! Only {accesorio.CantidadDisponible} units of '{accesorio.Nombre}' are available");
            }
            else
            {
                // la compra todavía no existe en la base de datos y no tiene un Id válido,
                // así que la línea se relaciona con el objeto compra
                compra.Lineas.Add(new LineaCompraAccesorio(item.Cantidad, accesorio.Precio,
                    item.Cantidad * accesorio.Precio, accesorio, compra));
                accesorio.CantidadDisponible -= item.Cantidad;
            }
        }

        // si hay algún problema de existencia o de stock no se guarda nada
        if (ModelState.ErrorCount > 0)
            return BadRequest(new ValidationProblemDetails(ModelState));

        compra.PrecioTotal = compra.Lineas.Sum(l => l.Subtotal);

        _context.Add(compra);

        try
        {
            // se guardan en la base de datos la compra, sus líneas y el nuevo stock
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return Conflict("Error: " + ex.Message);
        }

        // se devuelve el detalle de la compra con los datos reales de la base de datos
        var items = compra.Lineas
            .Select(l => new CompraAccesoriosItemDTO(l.Accesorio.Id, l.Accesorio.Nombre,
                l.Accesorio.Categoria, l.Accesorio.Compatibilidad, l.Cantidad, l.PrecioUnidad))
            .ToList<CompraAccesoriosItemDTO>();

        var compraDetail = new CompraAccesoriosDetailDTO(compra.Id, compra.FechaCompra,
            compraParaCrear.UserNameCliente, compra.NombreCliente, compra.ApellidosCliente,
            compra.DireccionEnvio, compra.NumeroTelefono, compra.MetodoPago, items);

        return CreatedAtAction("GetCompraAccesorios", new { id = compra.Id }, compraDetail);
    }
}