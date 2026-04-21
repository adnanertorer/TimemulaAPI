using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class SubCategory : IAuditEntity
{
    public long Id { get; set; }
    public long  CategoryId { get; set; }
    public string SubCategoryName { get; set; }


    public Company Company { get; set; }
    public Category Category { get; set; }

    public ICollection<LessonPackage> LessonPackages { get; set; } = new HashSet<LessonPackage>();
    public ICollection<Lesson> Lessons { get; set; } = new HashSet<Lesson>();
}
