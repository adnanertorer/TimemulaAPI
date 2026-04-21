namespace Timemula.Application.Dtos;

public class SupplierModel
{
    public long Id { get; set; }
    public required string CompanyName { get; set; }
    public required string Authorized { get; set; }
    public required string Phone { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
}
