using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class LessonPackage : IAuditEntity
{

    public long Id { get; set; }
    public long CategoryId { get; set; }
    public long SubCategoryId { get; set; }
    public long LessonId { get; set; }
    public long? ParticipantTypeId { get; set; }
    public string LessonPackageName { get; set; }
    public int SeanceCount { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SeancePrice { get; set; }
    public decimal Discount { get; set; }
    public string Description { get; set; }
    public bool IsActive { get; set; }
    public long? ParticipantId { get; set; }
    public int? MaxCapacity { get; set; }
    public int? Duration { get; set; }



    public Category Category { get; set; }
    public SubCategory SubCategory { get; set; }
    public Company Company { get; set; }
    public ParticipantType ParticipantType { get; set; }
    public Participant Participant { get; set; }
    public Lesson Lesson { get; set; }

    public ICollection<CustomerLesson> CustomerLessons { get; set; } = new HashSet<CustomerLesson>();
    public ICollection<CustomerPackageBasicInfo> CustomerPackageBasicInfos { get; set; } = new HashSet<CustomerPackageBasicInfo>();
    public ICollection<ActualCustomerLesson> ActualCustomerLessons { get; set; } = new HashSet<ActualCustomerLesson>();
    public ICollection<EducatorCost> EducatorCosts { get; set; } = new HashSet<EducatorCost>();
}
