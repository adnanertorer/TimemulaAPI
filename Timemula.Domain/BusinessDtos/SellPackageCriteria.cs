namespace Timemula.Domain.BusinessDtos;

public class SellPackageCriteria
{
    public List<DayAndHours> DayAndHourList { get; set; } = [];
    public long LessonId { get; set; }
    public long PackageId { get; set; }
    public DateTime StartTime { get; set; }
    public long? CustomerId { get; set; }
    public long EducatorId { get; set; }
    public long CompanyId { get; set; }
}
