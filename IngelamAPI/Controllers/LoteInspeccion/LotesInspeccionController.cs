using IngelamAPI.Application.DTOs.LotesInspeccion.Responses;
using IngelamAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IngelamAPI.Controllers.LoteInspeccion;

[ApiController]
[Route("api/recibos/{reciboId:int}/lote-inspeccion")]
public class LotesInspeccionController(ILoteInspeccionService loteService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<LoteInspeccionResponse>> Create(int reciboId, CancellationToken cancellationToken)
    {
        var lote = await loteService.CreateAsync(reciboId, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, lote);
    }
}