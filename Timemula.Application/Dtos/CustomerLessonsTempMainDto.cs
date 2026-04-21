using System;
namespace Timemula.Application.Dtos;

public class CustomerLessonsTempMainDto
{
    public long LessonPackageId { get; set; }
    public string LessonPackageName { get; set; } = string.Empty;
    public int SeanceCount { get; set; }
    public long LessonId { get; set; }
    public string LessonName { get; set; } = string.Empty;
    public long ClassroomId { get; set; }
    public string ClassromName { get; set; } = string.Empty;
    public string UnicStrId { get; set; } = string.Empty;
    public long CreatedBy { get; set; }
    public DateTime MinStartDate { get; set; }
    public DateTime MaxFinishDate { get; set; }
}
