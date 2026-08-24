using IngelamAPI.Application.DTOs.Muestreos;
using IngelamAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IngelamAPI.Controllers;

[ApiController]
[Route("api/lotes-inspeccion/{loteId:int}/muestreos")]
public class MuestreosController(IMuestreoService muestreoService) : ControllerBase
{
    private readonly IMuestreoService _muestreoService = muestreoService;

    [HttpPost]
    public async Task<ActionResult<MuestreoCreadoDto>> Create(int loteId, [FromBody] CreateMuestreoDto request, CancellationToken cancellationToken)
    {
        var muestreo = await _muestreoService.CreateAsync(
            loteId,
            request,
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, muestreo);
    }
}