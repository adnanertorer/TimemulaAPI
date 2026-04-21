namespace Timemula.Application.Dtos;

public class InstallmentDeptCollectionResource
{
    public int Id { get; set; }
    public decimal CollectionAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public long CreatedBy { get; set; }
    public DateTime? ChangedAt { get; set; }
    public int? ChangedBy { get; set; }
    public long CashBoxId { get; set; }
    public string Description { get; set; }
    public int CustomerId { get; set; }
    public int InstallmentDetailId { get; set; }
}
