namespace ABCPharmacy.Models;

public sealed class PharmacyState
{
    public List<Medicine> Medicines { get; set; } = [];
    public List<Sale> Sales { get; set; } = [];
}
