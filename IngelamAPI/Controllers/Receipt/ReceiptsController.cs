using IngelamAPI.Application.DTOs.Receipts.Requests;
using IngelamAPI.Application.DTOs.Receipts.Responses;
using IngelamAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IngelamAPI.Controllers.Receipt;

[ApiController]
[Route("api/receipts")]
public class ReceiptsController(IReceiptService receiptService) : ControllerBase
{
    private readonly IReceiptService _receiptService = receiptService;

    [HttpPost]
    public async Task<ActionResult<ReceiptResponse>> Create([FromBody] CreateReceiptRequest request, CancellationToken cancellationToken)
    {
        var receipt = await _receiptService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = receipt.Id }, receipt);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReceiptDetailResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var receipt = await _receiptService.GetByIdAsync(id, cancellationToken);

        if (receipt is null) return NotFound();

        return Ok(receipt);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReceiptResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var receipts = await _receiptService.GetAllAsync(cancellationToken);

        return Ok(receipts);
    }
}