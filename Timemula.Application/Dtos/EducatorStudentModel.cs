namespace Timemula.Application.Dtos;

public class EducatorStudentModel
{
    public long CustomerId { get; set; }
    public long LessonPackageId { get; set; }
    public long EducatorId { get; set; }
    public required string LessonPackageName { get; set; }
    public long? ParticipantTypeId { get; set; }
    public string? ParticipantName { get; set; }
    public required string CategoryName { get; set; }
    public required string SubCategoryName { get; set; }

    public string? CitizenIdentityNumber { get; set; }
    public required string CustomerName { get; set; }
    public required string CustomerSurname { get; set; }
    public string? Gsm { get; set; }

    public required string UnicStrId { get; set; }
    public required string EducatorName { get; set; }

    public DateTime MinStartDate { get; set; }
    public DateTime MaxFinishDate { get; set; }

    public long CreatedBy { get; set; }
    public long CompanyId { get; set; }
}
