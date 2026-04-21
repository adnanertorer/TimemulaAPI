using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class Classroom : IAuditEntity
{
    public long Id { get; set; }
    public bool IsActive { get; set; }
    public string ClassromName { get; set; }
    public int Quta { get; set; }

    public Company Company { get; set; }

    public ICollection<SubServiceClassroom> SubServiceClassrooms { get; set; } = new HashSet<SubServiceClassroom>();
    public ICollection<CustomerLesson> CustomerLessons { get; set; } = new HashSet<CustomerLesson>();
    public ICollection<PackageClassroom> PackageClassrooms { get; set; } = new HashSet<PackageClassroom>();
    public ICollection<EducatorClassroom> EducatorClassrooms { get; set; } = new HashSet<EducatorClassroom>();
    public ICollection<CustomerPackageBasicInfo> CustomerPackageBasicInfos { get; set; } = new HashSet<CustomerPackageBasicInfo>();
    public ICollection<ActualCustomerLesson> ActualCustomerLessons { get; set; } = new HashSet<ActualCustomerLesson>();
}