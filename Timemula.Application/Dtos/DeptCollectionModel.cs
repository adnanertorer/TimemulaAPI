namespace Timemula.Application.Dtos;

public class DeptCollectionModel
{
    public long Id { get; set; }
    public decimal CollectionAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public long CreatedBy { get; set; }
    public DateTime? ChangedAt { get; set; }
    public long? ChangedBy { get; set; }
    public long? CashBoxId { get; set; }
    public string? Description { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public long CompanyId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string CashBoxName { get; set; } = string.Empty;
}
