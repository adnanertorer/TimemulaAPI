namespace Timemula.Application.Dtos;

public class EducatorLessonCostResource
{
    public int Id { get; set; }
    public int StaffId { get; set; }
    public int? ActualCustomerLessonId { get; set; }
    public decimal Cost { get; set; }
    public string Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long? CreatedBy { get; set; }
    public DateTime? ChangedAt { get; set; }
    public int? ChangedBy { get; set; }
    public int? CashBoxId { get; set; }
}
