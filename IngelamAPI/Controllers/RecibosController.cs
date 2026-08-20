using IngelamAPI.Application.DTOs.Recibos;
using IngelamAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IngelamAPI.Controllers;

[ApiController]
[Route("api/recibos")]
public class RecibosController : ControllerBase
{
    private readonly IReciboService _reciboService;

    public RecibosController(IReciboService reciboService)
    {
        _reciboService = reciboService;
    }

    [HttpPost]
    public async Task<ActionResult<ReciboDto>> Create([FromBody] CreateReciboDto request, CancellationToken cancellationToken)
    {
        var recibo = await _reciboService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = recibo.Id }, recibo);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReciboDetalleDto>> GetById(
    int id,
    CancellationToken cancellationToken)
    {
        var recibo = await _reciboService.GetByIdAsync(id, cancellationToken);

        if (recibo is null) return NotFound();

        return Ok(recibo);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReciboDto>>> GetAll(CancellationToken cancellationToken)
    {
        var recibos = await _reciboService.GetAllAsync(cancellationToken);

        return Ok(recibos);
    }
}