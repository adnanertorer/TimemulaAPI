namespace Timemula.Application.Dtos;

public class EducatorCostDto
{
    public long Id { get; set; }
    public long EducatorId { get; set; }
    public long PackageId { get; set; }
    public long LessonId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? FinishDate { get; set; }
    public decimal Cost { get; set; }
    public string? Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public long CreatedBy { get; set; }
    public long TransactionType { get; set; }
    public DateTime? ChangedAt { get; set; }
    public long? ChangedBy { get; set; }
    public long CashBoxId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string ArtPackageName { get; set; } = string.Empty;
    public string LessonName { get; set; } = string.Empty;
    public string CashBoxName { get; set; } = string.Empty;
}
