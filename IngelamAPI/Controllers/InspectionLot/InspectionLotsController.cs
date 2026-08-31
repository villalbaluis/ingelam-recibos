using IngelamAPI.Application.DTOs.InspectionLots.Responses;
using IngelamAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IngelamAPI.Controllers.InspectionLot;

[ApiController]
[Route("api/receipts/{receiptId:int}/inspection-lot")]
public class InspectionLotsController(IInspectionLotService lotService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<InspectionLotResponse>> Create(int receiptId, CancellationToken cancellationToken)
    {
        var lot = await lotService.CreateAsync(receiptId, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, lot);
    }
}