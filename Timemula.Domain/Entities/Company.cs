using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class Company : IAuditEntity
{
    public long Id { get; set; }
    public required string CompanyName { get; set; }
    public required string CompanyPhone { get; set; }
    public required string CompanyAddress { get; set; }
    public bool IsActive { get; set; }
    public string? CompanyLogo { get; set; }
    public int CityId { get; set; }
    public int DistrictId { get; set; }

    public City City { get; set; }
    public District District { get; set; }

    public ICollection<BloodGroup> BloodGroups { get; set; } = new HashSet<BloodGroup>();
    public ICollection<SearchResource> SearchResources { get; set; } = new HashSet<SearchResource>();
    public ICollection<MainService> ArtServices { get; set; } = new HashSet<MainService>();
    public ICollection<ParentType> ParentTypes { get; set; } = new HashSet<ParentType>();
    public ICollection<SalaryType> SalaryTypes { get; set; } = new HashSet<SalaryType>();
    public ICollection<Customer> Customers { get; set; } = new HashSet<Customer>();
    public ICollection<StaffType> StaffTypes { get; set; } = new HashSet<StaffType>();
    public ICollection<Staff> Staffs { get; set; } = new HashSet<Staff>();
    public ICollection<SubService> SubServices { get; set; } = new HashSet<SubService>();
    public ICollection<Classroom> Classrooms { get; set; } = new HashSet<Classroom>();
    public ICollection<SubServiceClassroom> SubServiceClassrooms { get; set; } = new HashSet<SubServiceClassroom>();
    public ICollection<PaymentType> PaymentTypes { get; set; } = new HashSet<PaymentType>();
    public ICollection<Category> Categories { get; set; } = new HashSet<Category>();
    public ICollection<SubCategory> SubCategories { get; set; } = new HashSet<SubCategory>();
    public ICollection<LessonPackage> LessonPackages { get; set; } = new HashSet<LessonPackage>();
    public ICollection<ParticipantType> ParticipantTypes { get; set; } = new HashSet<ParticipantType>();
    public ICollection<Participant> Participants { get; set; } = new HashSet<Participant>();
    public ICollection<CustomerLesson> CustomerLessons { get; set; } = new HashSet<CustomerLesson>();
    public ICollection<PackageClassroom> PackageClassrooms { get; set; } = new HashSet<PackageClassroom>();
    public ICollection<Lesson> Lessons { get; set; } = new HashSet<Lesson>();
    public ICollection<LessonEducator> LessonEducators { get; set; } = new HashSet<LessonEducator>();
    public ICollection<Supplier> Suppliers { get; set; } = new HashSet<Supplier>();
    public ICollection<DeptCollection> DeptCollections { get; set; } = new HashSet<DeptCollection>();
    public ICollection<Payment> Payments { get; set; } = new HashSet<Payment>();
    public ICollection<CashBox> CashBoxes { get; set; } = new HashSet<CashBox>();
    public ICollection<CashBoxTransaction> CashBoxTransactions { get; set; } = new HashSet<CashBoxTransaction>();
    public ICollection<ActualCustomerLesson> ActualCustomerLessons { get; set; } = new HashSet<ActualCustomerLesson>();
    public ICollection<EducatorLessonCost> EducatorLessonCosts { get; set; } = new HashSet<EducatorLessonCost>();
    public ICollection<CompanySetupStep> CompanySetupSteps { get; set; } = new HashSet<CompanySetupStep>();
    public ICollection<User> Users { get; set; } = new HashSet<User>();
    public ICollection<CashBoxType> CashBoxTypes { get; set; } = new HashSet<CashBoxType>();
    public ICollection<EducatorDaysHour> EducatorDaysHours { get; set; } = new HashSet<EducatorDaysHour>();
    public ICollection<CustomerHealth> CustomerHealths { get; set; } = new HashSet<CustomerHealth>();
    public ICollection<DiseaseMain> DiseaseMains { get; set; } = new HashSet<DiseaseMain>();
    public ICollection<DiseaseSub> DiseaseSubs { get; set; } = new HashSet<DiseaseSub>();
    public ICollection<EducatorClassroom> EducatorClassrooms { get; set; } = new HashSet<EducatorClassroom>();
    public ICollection<EducatorCost> EducatorCosts { get; set; } = new HashSet<EducatorCost>();
    public ICollection<InstallmentMain> InstallmentMains {  get; set; } = new HashSet<InstallmentMain>();
     public ICollection<InstallmentSub> InstallmentSubs { get; set; } = new HashSet<InstallmentSub>();
     public ICollection<CustomerPackageBasicInfo> CustomerPackageBasicInfos { get; set; } = new HashSet<CustomerPackageBasicInfo>();
     public ICollection<CustomerPackageBasicInfoTemp> CustomerPackageBasicInfoTemps { get; set; } = new HashSet<CustomerPackageBasicInfoTemp>();
     public ICollection<AccountingTransactionTemp> AccountingTransactionTemps { get; set; } = new HashSet<AccountingTransactionTemp>();
     public ICollection<CustomerLessonsTemp> CustomerLessonsTemps { get; set; } = new HashSet<CustomerLessonsTemp>();
}
