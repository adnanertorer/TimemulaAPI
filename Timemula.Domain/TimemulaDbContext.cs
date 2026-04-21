using Microsoft.EntityFrameworkCore;
using Timemula.Domain.Entities;

namespace Timemula.Domain;

public class TimemulaDbContext(DbContextOptions<TimemulaDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TimemulaDbContext).Assembly);

        //foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        //{
        //    if (typeof(IAuditEntity).IsAssignableFrom(entityType.ClrType))
        //    {
        //        var parameter = Expression.Parameter(entityType.ClrType, "e");
        //        var prop = Expression.Property(parameter, nameof(IAuditEntity.IsDeleted));

        //        // e.IsDeleted != true
        //        var compare = Expression.NotEqual(
        //            prop,
        //            Expression.Constant(true, typeof(bool?))
        //        );

        //        var lambda = Expression.Lambda(compare, parameter);

        //        entityType.SetQueryFilter(lambda);
        //    }
        //}
    }

    public  DbSet<AdminUser> AdminUsers { get; set; }
    public  DbSet<SalaryType> SalaryTypes { get; set; }
    public  DbSet<BloodGroup> BloodGroups { get; set; }
    public  DbSet<SearchResource> SearchResources { get; set; }
    public  DbSet<MainService> ArtServices { get; set; }
    public  DbSet<ParentType> ParentTypes { get; set; }
    public  DbSet<Customer> Customers { get; set; }
    public  DbSet<StaffType> StaffTypes { get; set; }
    public  DbSet<Staff> Staffs { get; set; }
    public  DbSet<SubService> SubServices { get; set; }
    public  DbSet<Classroom> Classrooms { get; set; }
    public  DbSet<SubServiceClassroom> SubServiceClassrooms { get; set; }
    public  DbSet<PaymentType> PaymentTypes { get; set; }
    public  DbSet<ErrLog> ErrLogs { get; set; }
    public  DbSet<Category> Categories { get; set; }
    public  DbSet<SubCategory> SubCategories { get; set; }
    public  DbSet<ParticipantType> ParticipantTypes { get; set; }
    public  DbSet<LessonPackage> ArtPackages { get; set; }
    public  DbSet<Participant> Participants { get; set; }
    public  DbSet<CustomerLesson> CustomerLessons { get; set; }
    public  DbSet<PackageClassroom> PackageClassrooms { get; set; }
    public  DbSet<Lesson> Lessons { get; set; }
    public  DbSet<LessonEducator> LessonsEducators { get; set; }
    public  DbSet<AccountingTransactionType> AccountingTransactionTypes { get; set; }
    public  DbSet<AccountingTransaction> AccountingTransactions { get; set; }
    public  DbSet<EducatorClassroom> EducatorClassrooms { get; set; }
    public  DbSet<CustomerPackageBasicInfo> CustomerPackageBasicInfos { get; set; }
    public  DbSet<Product> Products { get; set; }
    public  DbSet<Supplier> Suppliers { get; set; }
    public  DbSet<DeptCollection> DeptCollections { get; set; }
    public  DbSet<Payment> Payments { get; set; }
    public  DbSet<CashBox> CashBoxes { get; set; }
    public  DbSet<CashBoxType> CashBoxTypes { get; set; }
    public  DbSet<CashBoxTransactionType> CashBoxTransactionTypes { get; set; }
    public  DbSet<CashBoxTransaction> CashBoxTransactions { get; set; }
    public  DbSet<ActualCustomerLesson> ActualCustomerLessons { get; set; }
    public  DbSet<EducatorLessonCost> EducatorLessonCosts { get; set; }
    public  DbSet<EducatorCost> EducatorCosts { get; set; }
    public  DbSet<CustomerLessonsTemp> CustomerLessonsTemps { get; set; }
    public  DbSet<CustomerPackageBasicInfoTemp> CustomerPackageBasicInfoTemps { get; set; }
    public  DbSet<AccountingTransactionTemp> AccountingTransactionTemps { get; set; }
    public  DbSet<CustomerDay> CustomerDays { get; set; }
    public  DbSet<EducatorDaysHour> EducatorDaysHours { get; set; }
    public  DbSet<CustomerInstallment> CustomerInstallments { get; set; }
    public  DbSet<InstallmentMain> InstallmentMains { get; set; }
    public  DbSet<InstallmentSub> InstallmentSubs { get; set; }
    public  DbSet<DiseaseMain> DiseaseMains { get; set; }
    public  DbSet<DiseaseSub> DiseaseSubs { get; set; }
    public  DbSet<CustomerHealth> CustomerHealths { get; set; }
    public  DbSet<MeetingRequest> MeetingRequests { get; set; }
    public  DbSet<Gender> Genders { get; set; }
    public  DbSet<Company> Companies { get; set; }
    public  DbSet<CompanySetupStep> CompanySetupSteps { get; set; }
    public  DbSet<City> Cities { get; set; }
    public  DbSet<District> Districts { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }
}
