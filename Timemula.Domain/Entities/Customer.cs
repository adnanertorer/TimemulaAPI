using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class Customer : IAuditEntity, IBaseIdentityObject
{
    public long Id { get; set; }
    public bool IsActive { get; set; } = true;
    public string? CitizenIdentityNumber { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string? Phone { get; set; }
    public string Gsm { get; set; }
    public string Email { get; set; }
    public string? Address { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? BirthPlace { get; set; }
    public string? InstagramAddress { get; set; }
    public string? FacebookAddress { get; set; }
    public string? LinkedinAddress { get; set; }
    public int? BloodGroupId { get; set; }
    public string? Disease { get; set; }
    public long? SearchResourceId { get; set; }
    public bool? SmsRequest { get; set; }
    public bool? EmailRequest { get; set; }
    public long? ParentTypeId { get; set; }
    public string? ParentName { get; set; }
    public string? ParentSurname { get; set; }
    public string? ParentEmail { get; set; }
    public string? ParentProf { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenEndDate { get; set; }
    public bool? IsAdult { get; set; }
    public int? Gender { get; set; }

    public string GetFullName()
    {
        return Name + ' ' + Surname;
    }

    public BloodGroup BloodGroup { get; set; }
    public SearchResource SearchResource { get; set; }
    public ParentType ParentType { get; set; }
    public Company Company { get; set; }

    public ICollection<CustomerLesson> CustomerLessons { get; set; } = new HashSet<CustomerLesson>();
    public ICollection<CustomerPackageBasicInfo> CustomerPackageBasicInfos { get; set; } = new HashSet<CustomerPackageBasicInfo>();
    public ICollection<ActualCustomerLesson> ActualCustomerLessons { get; set; } = new HashSet<ActualCustomerLesson>();
    public ICollection<AccountingTransaction> AccountingTransactions { get; set; } = new HashSet<AccountingTransaction>();
    public ICollection<InstallmentMain> InstallmentMains { get; set; } = new HashSet<InstallmentMain>();
    public ICollection<CustomerInstallment> CustomerInstallments { get; set; } = new HashSet<CustomerInstallment>();
    public ICollection<CustomerDay> CustomerDays = new HashSet<CustomerDay>();
    public ICollection<CustomerHealth> CustomerHealths = new HashSet<CustomerHealth>();
    public ICollection<DeptCollection> DeptCollections = new HashSet<DeptCollection>();
}