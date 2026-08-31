using IngelamAPI.Application.DTOs.Samplings.Requests;
using IngelamAPI.Application.DTOs.Samplings.Responses;
using IngelamAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IngelamAPI.Controllers.Sampling;

[ApiController]
[Route("api/inspection-lots/{lotId:int}/samplings")]
public class SamplingsController(ISamplingService samplingService) : ControllerBase
{
    private readonly ISamplingService _samplingService = samplingService;

    [HttpPost]
    public async Task<ActionResult<SamplingResponse>> Create(int lotId, [FromBody] CreateSamplingRequest request, CancellationToken cancellationToken)
    {
        var sampling = await _samplingService.CreateAsync(lotId, request, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, sampling);
    }
}