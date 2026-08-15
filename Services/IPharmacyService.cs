using ABCPharmacy.Contracts;

namespace ABCPharmacy.Services;

public interface IPharmacyService
{
    Task<IReadOnlyList<MedicineListItemDto>> GetMedicinesAsync(string? name, CancellationToken ct = default);
    Task<MedicineDetailDto?> GetMedicineAsync(Guid id, CancellationToken ct = default);
    Task<MedicineDetailDto> AddMedicineAsync(CreateMedicineRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<SaleDto>> GetSalesAsync(CancellationToken ct = default);
    Task<SaleDto> RecordSaleAsync(CreateSaleRequest request, CancellationToken ct = default);
}
