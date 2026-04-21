namespace Timemula.Domain.BusinessResults;

public class LessonConflictResult
{
    public bool HasConflict { get; set; }
    public bool IsSameLesson { get; set; }
    public string? ConflictingLesson { get; set; }
    public DateTime? ConflictingStart { get; set; }
    public DateTime? ConflictingEnd { get; set; }
}

