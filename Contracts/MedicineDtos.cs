using System.ComponentModel.DataAnnotations;

namespace ABCPharmacy.Contracts;

public sealed class MedicineListItemDto
{
    public Guid Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public DateOnly ExpiryDate { get; init; }
    public int Quantity { get; init; }
    public decimal Price { get; init; }
    public string Brand { get; init; } = string.Empty;
}

public sealed class MedicineDetailDto
{
    public Guid Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Notes { get; init; } = string.Empty;
    public DateOnly ExpiryDate { get; init; }
    public int Quantity { get; init; }
    public decimal Price { get; init; }
    public string Brand { get; init; } = string.Empty;
}

public sealed class CreateMedicineRequest
{
    [Required, MinLength(1)]
    public string FullName { get; set; } = string.Empty;

    public string? Notes { get; set; }

    [Required]
    public DateOnly ExpiryDate { get; set; }

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(0, 999999.99)]
    public decimal Price { get; set; }

    [Required, MinLength(1)]
    public string Brand { get; set; } = string.Empty;
}

public sealed class CreateSaleRequest
{
    [Required]
    public Guid MedicineId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}

public sealed class SaleDto
{
    public Guid Id { get; init; }
    public Guid MedicineId { get; init; }
    public string MedicineName { get; init; } = string.Empty;
    public int QuantitySold { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal Total { get; init; }
    public DateTime SoldAt { get; init; }
}
