namespace Timemula.Application.Dtos;

public class EducatorCurrentLessonsModel
{
    public long Id { get; set; }
    public bool IsActive { get; set; }
    public required string Name { get; set; }
    public required string Surname { get; set; }
    public bool IsTeacher { get; set; }
    public long? LessonId { get; set; }
    public required string LessonName { get; set; }
    public long? LessonPackageId { get; set; }
    public required string LessonPackageName { get; set; }
    public required string ClassromName { get; set; }
    public long? ClassroomId { get; set; }
    public DateTime FirstLessonDate { get; set; }
    public DateTime LastLessonDate { get; set; }
    public long CreatedBy { get; set; }
    public string? LessonPhoto { get; set; }
    public long CompanyId { get; set; }
}
