namespace Timemula.Application.Dtos;

public class ActualCustomerLessonMainModel
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public long ArtPackageId { get; set; }
    public long ClassroomId { get; set; }
    public long EducatorId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime FinishDate { get; set; }
    public bool IsDone { get; set; }
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? UnicStrId { get; set; }
    public long LessonId { get; set; }
    public bool IsMoved { get; set; }
    public bool IsPayedToEducator { get; set; }
    public bool IsCancel { get; set; }

    // Related entity fields (flattened)
    public required string LessonName { get; set; }
    public string? LessonPhoto { get; set; }

    public required string? ArtPackageName { get; set; }
    public int SeanceCount { get; set; }

    public required string CategoryName { get; set; }
    public required string SubCategoryName { get; set; }

    public required string Name { get; set; }         // Customer.Name
    public required string Surname { get; set; }      // Customer.Surname

    public required string ClassromName { get; set; }
    public int Quta { get; set; }

    public required string EducatorName { get; set; }
}
