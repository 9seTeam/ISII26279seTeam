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
}