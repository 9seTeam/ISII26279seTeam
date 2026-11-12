using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppForSEII.API.Data;
using AppForSEII.API.DTOs.ReservaImpresoraDTOs;

namespace AppForSEII.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReservaImpresorasController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ReservaImpresorasController> _logger;

    public ReservaImpresorasController(ApplicationDbContext context, ILogger<ReservaImpresorasController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    [Route("[action]")]
    [ProducesResponseType(typeof(ReservaImpresoraDetailDTO), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    public async Task<ActionResult> GetReservaImpresora(int id)
    {
        var reserva = await _context.ReservaImpresoras
            .Where(r => r.Id == id)
            .Include(r => r.Lineas)                // join con LineaReserva
                .ThenInclude(l => l.Impresora)     // y luego con Impresora3D
            .Select(r => new ReservaImpresoraDetailDTO(r.Id, r.FechaReserva,
                // el UserName del cliente se busca por ClienteId
                _context.ApplicationUsers.Where(u => u.Id == r.ClienteId)
                                         .Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                r.NombreCliente, r.ApellidosCliente, r.DireccionFacturacion, r.Metodo,
                r.Lineas
                    .Select(l => new ReservaImpresoraItemDTO(l.Impresora.Id, l.Impresora.Nombre,
                        l.Impresora.Modelo, l.Impresora.Tipo, l.Impresora.Descripcion,
                        l.TiempoReserva, l.Impresora.PrecioKilovatioHora,
                        l.Impresora.PrecioReserva, l.PrecioSubtotal))
                    .ToList<ReservaImpresoraItemDTO>()))
            .FirstOrDefaultAsync();

        if (reserva == null)
        {
            _logger.LogError($"Error: ReservaImpresora with id {id} does not exist");
            return NotFound();
        }

        return Ok(reserva);
    }

    [HttpPost]
    [Route("[action]")]
    [ProducesResponseType(typeof(ReservaImpresoraDetailDTO), (int)HttpStatusCode.Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.Conflict)]
    public async Task<ActionResult> CreateReservaImpresora(ReservaImpresorasCreateDTO reservaParaCrear)
    {
        // las validaciones definidas en el DTO de creación se comprueban antes de ejecutar el método

        if (reservaParaCrear.Items.Count == 0)
            ModelState.AddModelError("Items", "Error! You must include at least one impresora to be reserved");

        if (reservaParaCrear.Items.GroupBy(i => i.ImpresoraId).Any(g => g.Count() > 1))
            ModelState.AddModelError("Items", "Error! An impresora cannot appear more than once, change its reservation time instead");

        if (reservaParaCrear.NombreCliente.Length < 3)
            ModelState.AddModelError("NombreCliente", "¡Error! El nombre debe tener al menos 3 caracteres");

        // el cliente se busca en Clientes porque el constructor de ReservaImpresora necesita un Cliente
        var user = await _context.Clientes.FirstOrDefaultAsync(u => u.UserName == reservaParaCrear.UserNameCliente);
        if (user == null)
            ModelState.AddModelError("UserNameCliente", "Error! UserName is not registered");

        if (ModelState.ErrorCount > 0)
            return BadRequest(new ValidationProblemDetails(ModelState));

        // se cargan de la base de datos las impresoras pedidas
        var ids = reservaParaCrear.Items.Select(i => i.ImpresoraId).ToList();
        var impresoras = await _context.Impresoras3Ds.Where(i => ids.Contains(i.Id)).ToListAsync();

        ReservaImpresora reserva = new ReservaImpresora(DateTime.Now, reservaParaCrear.NombreCliente,
            reservaParaCrear.ApellidosCliente, reservaParaCrear.DireccionFacturacion, 0m,
            reservaParaCrear.MetodoPago, user!);

        foreach (var item in reservaParaCrear.Items)
        {
            var impresora = impresoras.FirstOrDefault(i => i.Id == item.ImpresoraId);

            if (impresora == null)
            {
                // flujo alternativo 7.4: falta alguna de las impresoras reservadas
                ModelState.AddModelError("Items", $"Error! Impresora with id {item.ImpresoraId} does not exist");
            }
            else if (!Enum.IsDefined(typeof(TiempoReserva), item.TiempoReserva))
            {
                ModelState.AddModelError("Items", $"Error! The reservation time of '{impresora.Nombre}' is not valid");
            }
            else
            {
                // el precio sale de la base de datos, no de lo que envíe el cliente
                decimal subtotal = HorasDeReserva(item.TiempoReserva) * impresora.PrecioReserva;

                // la reserva todavía no existe en la base de datos y no tiene un Id válido,
                // así que la línea se relaciona con el objeto reserva
                reserva.Lineas.Add(new LineaReserva(item.TiempoReserva, subtotal, reserva, impresora));
            }
        }

        // si hay algún problema con las impresoras no se guarda nada
        if (ModelState.ErrorCount > 0)
            return BadRequest(new ValidationProblemDetails(ModelState));

        reserva.PrecioTotal = reserva.Lineas.Sum(l => l.PrecioSubtotal);

        _context.Add(reserva);

        try
        {
            // se guardan en la base de datos la reserva y sus líneas
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return Conflict("Error: " + ex.Message);
        }

        // se devuelve el detalle de la reserva con los datos reales de la base de datos
        var items = reserva.Lineas
            .Select(l => new ReservaImpresoraItemDTO(l.Impresora.Id, l.Impresora.Nombre,
                l.Impresora.Modelo, l.Impresora.Tipo, l.Impresora.Descripcion,
                l.TiempoReserva, l.Impresora.PrecioKilovatioHora,
                l.Impresora.PrecioReserva, l.PrecioSubtotal))
            .ToList<ReservaImpresoraItemDTO>();

        var reservaDetail = new ReservaImpresoraDetailDTO(reserva.Id, reserva.FechaReserva,
            reservaParaCrear.UserNameCliente, reserva.NombreCliente, reserva.ApellidosCliente,
            reserva.DireccionFacturacion, reserva.Metodo, items);

        return CreatedAtAction("GetReservaImpresora", new { id = reserva.Id }, reservaDetail);
    }

    // horas que dura cada tiempo de reserva (un día = 24 horas)
    private static int HorasDeReserva(TiempoReserva tiempo)
    {
        return tiempo switch
        {
            TiempoReserva.UnaHora => 1,
            TiempoReserva.DosHoras => 2,
            TiempoReserva.TresHoras => 3,
            TiempoReserva.CuatroHoras => 4,
            TiempoReserva.CincoHoras => 5,
            TiempoReserva.UnDia => 24,
            TiempoReserva.DosDias => 48,
            _ => throw new ArgumentOutOfRangeException(nameof(tiempo))
        };
    }

}