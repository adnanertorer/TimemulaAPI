using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class Staff : IAuditEntity, IBaseIdentityObject
{
    public long Id { get; set; }
    public bool IsActive { get; set; } = true;
    public string? IdentityNumber { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Gsm { get; set; }
    public string? Address { get; set; }
    public int StaffTypeId { get; set; }
    public int SalaryTypeId { get; set; }
    public decimal? SalaryAmount { get; set;}
    public int? CallenderOrder { get; set; }
    public string Email { get; set; }
    public DateTime? WorkStarDateTime { get; set; }
    public DateTime? WorkFinishDateTime { get; set; }
    public DateTime? BirthDate { get; set; }
    public bool IsTeacher { get; set; }

    public string GetFullName()
    {
        return Name + ' ' + Surname;
    }

    public Company Company { get; set; }
    public SalaryType SalaryType { get; set; }
    public StaffType StaffType { get; set; }

    public ICollection<CustomerLesson> CustomerLessons { get; set; } = new HashSet<CustomerLesson>();
    public ICollection<LessonEducator> LessonEducators { get; set; } = new HashSet<LessonEducator>();
    public ICollection<EducatorClassroom> EducatorClassrooms { get; set; } = new HashSet<EducatorClassroom>();
    public ICollection<CustomerPackageBasicInfo> CustomerPackageBasicInfos { get; set; } = new HashSet<CustomerPackageBasicInfo>();
    public ICollection<ActualCustomerLesson> ActualCustomerLessons { get; set; } = new HashSet<ActualCustomerLesson>();
    public ICollection<EducatorLessonCost> EducatorLessonCosts { get; set; } = new HashSet<EducatorLessonCost>();
    public ICollection<MeetingRequest> MeetingRequests { get; set; } = new HashSet<MeetingRequest>();
    public ICollection<EducatorDaysHour> EducatorDaysHours { get; set; } = new HashSet<EducatorDaysHour>();
    public ICollection<EducatorCost> EducatorCosts { get; set; } = new HashSet<EducatorCost>();
}