namespace Timemula.Application.Dtos;

public class DoneLessonDto
{
    public long Id { get; set; }

    public long ClassroomId { get; set; }
    public string ClassromName { get; set; } = string.Empty;

    public long EducatorId { get; set; }
    public string EducatorName { get; set; } = string.Empty;

    public bool IsDone { get; set; }

    public long ArtPackageId { get; set; }
    public string ArtPackageName { get; set; } = string.Empty;

    public long LessonId { get; set; }
    public string LessonName { get; set; } = string.Empty;

    public DateTime CurrentDate { get; set; }

    public long CreatedBy { get; set; }

    public bool? IsPayedToEducator { get; set; }
}

