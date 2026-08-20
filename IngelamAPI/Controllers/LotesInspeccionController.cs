using IngelamAPI.Application.DTOs.LotesInspeccion;
using IngelamAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IngelamAPI.Controllers;

[ApiController]
[Route("api/recibos/{reciboId:int}/lote-inspeccion")]
public class LotesInspeccionController : ControllerBase
{
    private readonly ILoteInspeccionService _loteService;

    public LotesInspeccionController(
        ILoteInspeccionService loteService)
    {
        _loteService = loteService;
    }

    [HttpPost]
    public async Task<ActionResult<LoteInspeccionCreadoDto>> Create(int reciboId, CancellationToken cancellationToken)
    {
        var lote = await _loteService.CreateAsync(reciboId, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, lote);
    }
}