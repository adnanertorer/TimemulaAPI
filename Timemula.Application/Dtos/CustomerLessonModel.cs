namespace Timemula.Application.Dtos;

public class CustomerLessonModel
{
    public long CustomerId { get; set; }
    public long? LessonPackageId { get; set; }
    public string LessonName { get; set; }
    public long? LessonId { get; set; }
    public string LessonPackageName { get; set; }
    public string ClassromName { get; set; }
    public long? ClassroomId { get; set; }
    public DateTime MinStartDate { get; set; }
    public DateTime MaxFinishDate { get; set; }
    public string UnicStrId { get; set; }
    public long? CreatedBy { get; set; }
}
