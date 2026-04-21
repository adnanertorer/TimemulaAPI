namespace Timemula.Application.Dtos;

public class EducatorLessonSessionModel
{
    public long? ArtPackageId { get; set; }
    public long? ClassroomId { get; set; }
    public long? EducatorId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime FinishDate { get; set; }
    public string UnicStrId { get; set; } = string.Empty;

    public string EducatorName { get; set; } = string.Empty;
    public string ArtPackageName { get; set; } = string.Empty;
    public string LessonName { get; set; } = string.Empty;

    public int TotalCustomer { get; set; }

    public string ClassromName { get; set; } = string.Empty;
    public int Quta { get; set; }

    public int MinCapacity { get; set; }
    public int MaxCapacity { get; set; }
    public int Priority { get; set; }

    public long? CreatedBy { get; set; }
    public long CompanyId { get; set; }
}
