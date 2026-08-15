using ABCPharmacy.Contracts;
using ABCPharmacy.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCPharmacy.Controllers;

[ApiController]
[Route("api/sales")]
public sealed class SalesController : ControllerBase
{
    private readonly IPharmacyService _pharmacy;

    public SalesController(IPharmacyService pharmacy) => _pharmacy = pharmacy;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SaleDto>>> GetAll(CancellationToken ct)
        => Ok(await _pharmacy.GetSalesAsync(ct));

    [HttpPost]
    public async Task<ActionResult<SaleDto>> Create([FromBody] CreateSaleRequest request, CancellationToken ct)
    {
        try
        {
            var sale = await _pharmacy.RecordSaleAsync(request, ct);
            return Created($"/api/sales/{sale.Id}", sale);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
