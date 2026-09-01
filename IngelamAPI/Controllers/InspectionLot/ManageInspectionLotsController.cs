using IngelamAPI.Application.DTOs.InspectionLots.Responses;
using IngelamAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IngelamAPI.Controllers.InspectionLot;

[ApiController]
[Route("api/inspection-lots")]
public class ManageInspectionLotsController(IInspectionLotService loteService) : ControllerBase
{
    private readonly IInspectionLotService _lotService = loteService;

    [HttpPatch("{id:int}/approve")]
    public async Task<ActionResult<InspectionLotResponse>> Approve(int id, CancellationToken cancellationToken)
    {
        var result = await _lotService.ApproveAsync(id, cancellationToken);

        return Ok(result);
    }

    [HttpPatch("{id:int}/reject")]
    public async Task<ActionResult<InspectionLotResponse>> Reject(int id, CancellationToken cancellationToken)
    {
        var result = await _lotService.RejectAsync(id, cancellationToken);

        return Ok(result);
    }
}