using IngelamAPI.Application.DTOs.LotesInspeccion;
using IngelamAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IngelamAPI.Controllers;

[ApiController]
[Route("api/recibos/{reciboId:int}/lote-inspeccion")]
public class LotesInspeccionController(ILoteInspeccionService loteService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<LoteInspeccionCreadoDto>> Create(int reciboId, CancellationToken cancellationToken)
    {
        var lote = await loteService.CreateAsync(reciboId, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, lote);
    }
}