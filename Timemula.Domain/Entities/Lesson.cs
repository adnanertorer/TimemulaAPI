using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class Lesson : IAuditEntity
{
    public long Id { get; set; }
    public long CategoryId { get; set; }
    public long SubCategoryId { get; set; }
    public string LessonName { get; set; }
    public string? LessonPhoto { get; set; }


    public Category Category { get; set; }
    public SubCategory SubCategory { get; set; }
    public Company Company { get; set; }

    public ICollection<LessonPackage> LessonPackages { get; set; } = new HashSet<LessonPackage>();
    public ICollection<PackageClassroom> PackageClassrooms { get; set; } = new HashSet<PackageClassroom>();
    public ICollection<LessonEducator> LessonEducators { get; set; } = new HashSet<LessonEducator>();
    public ICollection<CustomerLesson> CustomerLessons { get; set; } = new HashSet<CustomerLesson>();
    public ICollection<ActualCustomerLesson> ActualCustomerLessons { get; set; } = new HashSet<ActualCustomerLesson>();
    public ICollection<EducatorCost> EducatorCosts { get; set; } = new HashSet<EducatorCost>();

}
