using ABCPharmacy.Contracts;
using ABCPharmacy.Data;
using ABCPharmacy.Mapping;
using ABCPharmacy.Models;

namespace ABCPharmacy.Services;

public sealed class PharmacyService : IPharmacyService
{
    private readonly JsonPharmacyStore _store;

    public PharmacyService(JsonPharmacyStore store) => _store = store;

    public async Task<IReadOnlyList<MedicineListItemDto>> GetMedicinesAsync(string? name, CancellationToken ct = default)
    {
        var state = await _store.ReadAsync(ct);
        IEnumerable<Medicine> query = state.Medicines;

        if (!string.IsNullOrWhiteSpace(name))
        {
            var term = name.Trim();
            query = query.Where(m => m.FullName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return query
            .OrderBy(m => m.FullName)
            .Select(m => m.ToListItem())
            .ToList();
    }

    public async Task<MedicineDetailDto?> GetMedicineAsync(Guid id, CancellationToken ct = default)
    {
        var state = await _store.ReadAsync(ct);
        var medicine = state.Medicines.FirstOrDefault(m => m.Id == id);
        return medicine?.ToDetail();
    }

    public Task<MedicineDetailDto> AddMedicineAsync(CreateMedicineRequest request, CancellationToken ct = default)
    {
        return _store.UpdateAsync(state =>
        {
            var medicine = request.ToEntity();
            state.Medicines.Add(medicine);
            return medicine.ToDetail();
        }, ct);
    }

    public async Task<IReadOnlyList<SaleDto>> GetSalesAsync(CancellationToken ct = default)
    {
        var state = await _store.ReadAsync(ct);
        return state.Sales
            .OrderByDescending(s => s.SoldAt)
            .Select(s => s.ToDto())
            .ToList();
    }

    public Task<SaleDto> RecordSaleAsync(CreateSaleRequest request, CancellationToken ct = default)
    {
        return _store.UpdateAsync(state =>
        {
            var medicine = state.Medicines.FirstOrDefault(m => m.Id == request.MedicineId)
                ?? throw new KeyNotFoundException("Medicine was not found.");

            if (request.Quantity > medicine.Quantity)
                throw new InvalidOperationException("Sale quantity exceeds stock on hand.");

            medicine.Quantity -= request.Quantity;

            var sale = new Sale
            {
                Id = Guid.NewGuid(),
                MedicineId = medicine.Id,
                MedicineName = medicine.FullName,
                QuantitySold = request.Quantity,
                UnitPrice = medicine.Price,
                Total = decimal.Round(medicine.Price * request.Quantity, 2, MidpointRounding.AwayFromZero),
                SoldAt = DateTime.UtcNow
            };

            state.Sales.Add(sale);
            return sale.ToDto();
        }, ct);
    }
}
