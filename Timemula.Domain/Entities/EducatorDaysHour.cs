using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class EducatorDaysHour : IAuditEntity
{
    public long Id { get; set; }
    public long EducatorId { get; set; }
    public int Day { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan FinishTime { get; set; }

    public Company Company { get; set; }
    public Staff Staff { get; set; }
}
