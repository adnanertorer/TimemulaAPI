using Timemula.Domain.Entities;

namespace Timemula.Application.Dtos;

public class EducatorLessonCurrentResource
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
    public int TotalCustomer { get; set; }
    public string? LessonPhoto { get; set; }
    public List<CustomerLesson>? CustomerLessons { get; set; }
    public List<Customer>? Customers { get; set; }
    public List<CustomerPackageBasicInfo>? CustomerPackageBasicInfos { get; set; }
}
