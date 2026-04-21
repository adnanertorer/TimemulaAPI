namespace Timemula.Application.Dtos;

public class CustomerLessonsTempModel
{
    public long Id { get; set; }
    public long ArtPackageId { get; set; }
    public long ClassroomId { get; set; }
    public long EducatorId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime FinishDate { get; set; }
    public bool IsDone { get; set; } = false;
    public string? UnicStrId { get; set; }
    public long LessonId { get; set; }
    public bool? IsPayedToEducator { get; set; } = false;
    public string? UnicKey { get; set; }
}
