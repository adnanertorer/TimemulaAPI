using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class Category : IAuditEntity
{

    public long Id { get; set; }
    public string CategoryName { get; set; }

    public Company Company { get; set; }
    public ICollection<SubCategory> SubCategories { get; set; } = new HashSet<SubCategory>();
    public ICollection<LessonPackage> LessonPackages { get; set; } = new HashSet<LessonPackage>();
    public ICollection<Lesson> Lessons { get; set; } = new HashSet<Lesson>();
}
