using IngelamAPI.Application.DTOs.LotesInspeccion.Responses;
using IngelamAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IngelamAPI.Controllers;

[ApiController]
[Route("api/lotes-inspeccion")]
public class GestionLotesInspeccionController(ILoteInspeccionService loteService) : ControllerBase
{
    private readonly ILoteInspeccionService _loteService = loteService;

    [HttpPatch("{id:int}/aprobar")]
    public async Task<ActionResult<LoteInspeccionResponse>> Approve(int id, CancellationToken cancellationToken)
    {
        var resultado = await _loteService.ApproveAsync(id, cancellationToken);

        return Ok(resultado);
    }

    [HttpPatch("{id:int}/rechazar")]
    public async Task<ActionResult<LoteInspeccionResponse>> Reject(int id, CancellationToken cancellationToken)
    {
        var resultado = await _loteService.RejectAsync(id, cancellationToken);

        return Ok(resultado);
    }
}