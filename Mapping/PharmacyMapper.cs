using ABCPharmacy.Contracts;
using ABCPharmacy.Models;

namespace ABCPharmacy.Mapping;

public static class PharmacyMapper
{
    public static MedicineListItemDto ToListItem(this Medicine m) => new()
    {
        Id = m.Id,
        FullName = m.FullName,
        ExpiryDate = m.ExpiryDate,
        Quantity = m.Quantity,
        Price = m.Price,
        Brand = m.Brand
    };

    public static MedicineDetailDto ToDetail(this Medicine m) => new()
    {
        Id = m.Id,
        FullName = m.FullName,
        Notes = m.Notes,
        ExpiryDate = m.ExpiryDate,
        Quantity = m.Quantity,
        Price = m.Price,
        Brand = m.Brand
    };

    public static SaleDto ToDto(this Sale s) => new()
    {
        Id = s.Id,
        MedicineId = s.MedicineId,
        MedicineName = s.MedicineName,
        QuantitySold = s.QuantitySold,
        UnitPrice = s.UnitPrice,
        Total = s.Total,
        SoldAt = s.SoldAt
    };

    public static Medicine ToEntity(this CreateMedicineRequest request) => new()
    {
        Id = Guid.NewGuid(),
        FullName = request.FullName.Trim(),
        Notes = request.Notes?.Trim() ?? string.Empty,
        ExpiryDate = request.ExpiryDate,
        Quantity = request.Quantity,
        Price = decimal.Round(request.Price, 2, MidpointRounding.AwayFromZero),
        Brand = request.Brand.Trim()
    };
}
