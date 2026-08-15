using ABCPharmacy.Contracts;
using ABCPharmacy.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCPharmacy.Controllers;

[ApiController]
[Route("api/medicines")]
public sealed class MedicinesController : ControllerBase
{
    private readonly IPharmacyService _pharmacy;

    public MedicinesController(IPharmacyService pharmacy) => _pharmacy = pharmacy;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MedicineListItemDto>>> GetAll(
        [FromQuery] string? name,
        CancellationToken ct)
        => Ok(await _pharmacy.GetMedicinesAsync(name, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MedicineDetailDto>> GetById(Guid id, CancellationToken ct)
    {
        var medicine = await _pharmacy.GetMedicineAsync(id, ct);
        return medicine is null ? NotFound() : Ok(medicine);
    }

    [HttpPost]
    public async Task<ActionResult<MedicineDetailDto>> Create(
        [FromBody] CreateMedicineRequest request,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var created = await _pharmacy.AddMedicineAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
